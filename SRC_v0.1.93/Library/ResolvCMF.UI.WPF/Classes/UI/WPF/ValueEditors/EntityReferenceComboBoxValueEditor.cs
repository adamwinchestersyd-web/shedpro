using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace Resolv.CMF.UI.WPF.ValueEditors
{
    public class EntityReferenceComboBoxValueEditor : ComboBox, IValueEditor
    {
        private ValueEditorAdapter _adapter;
        private bool _notifyAdapterOfChange;
        private bool _ignoreAdapterChange;

        private string _labelPropertyName;
        private Entity _valueWorking;


        public EntityReferenceComboBoxValueEditor()
        {
            //this.LabelPropertyName = TitledEntity.EntityType.PROPNAME_Title;
        }


        #region Implementation of IValueEditor

        public ValueEditorAdapter Adapter
        {
            get { return _adapter; }
            set
            {
                // STEP 1: ABORT if no change
                if (value == _adapter)
                    return;

                // STEP 2: UNSUBSCRIBE from events from previous adapter
                if (_adapter != null)
                {
                    _adapter.Reverted -= new EventHandler(OnAdapterReverted);
                    _adapter.ValueCommittedChanged -= new EventHandler(OnAdapterValueCommittedChanged);
                    _adapter.ValuePolicyChanged -= new EventHandler(OnAdapterValuePolicyChanged);
                }

                // STEP 3: Store reference
                _adapter = value;

                // STEP 4: Subscribe to events from new adapter
                if (_adapter != null)
                {
                    _adapter.Reverted += new EventHandler(OnAdapterReverted);
                    _adapter.ValueCommittedChanged += new EventHandler(OnAdapterValueCommittedChanged);
                    _adapter.ValuePolicyChanged += new EventHandler(OnAdapterValuePolicyChanged);
                }

                this.RefreshItems();
            }
        }

        #endregion


        #region Public Properties

        public string LabelPropertyName
        {
            get { return _labelPropertyName; }
            set
            {
                if (_labelPropertyName == value) 
                    return;

                _labelPropertyName = value;

                this.RefreshItems();
            }
        }

        public Entity ValueWorking
        {
            get { return _valueWorking; }
            protected set
            {
                if (_valueWorking == value)
                    return;

                if (_valueWorking != null)
                    _valueWorking.EntityPropertyChanged -= new Entities.EntityPropertyChangedEventHandler(OnValueWorkingEntityPropertyChanged);

                _valueWorking = value;

                if (_adapter != null)
                {
                    _adapter.ValueWorking = value;
                }

                if (_valueWorking != null)
                    _valueWorking.EntityPropertyChanged += new Entities.EntityPropertyChangedEventHandler(OnValueWorkingEntityPropertyChanged);
            }
        }

        #endregion


        #region Public Methods

        public void RefreshSelectedValue()
        {
            // DEBUG CODE:
            //Debug.Print("EntityReferenceValueEditorComboBox.RefreshSelectedValue(): Updating {0}. Current Content value: \"{1}\"", new object[] { this.Name, this.SelectedValue });

            if (_adapter == null)
            {
                this.SelectedValue = null;
                return;
            }

            var entity = _adapter.ValueIsChanged 
                ? this.ValueWorking 
                : _adapter.ValueCommitted as Entity;

            this.SelectedValue = entity;
        }

        public void RefreshItems()
        {
            this._notifyAdapterOfChange = false;

            if (this.Items != null)
                this.Items.Clear();

            var policy = (this._adapter != null) 
                ? this._adapter.ValuePolicy as EntityValuePolicy 
                : null;

            if (policy == null)
                return;

            if (policy.AllowedEntities.Count > 0)
            {
                AppendItemsByEntity(policy.AllowedEntities, policy.IsNullable, policy.NullLabel);
            }
            else if (policy.AllowedClasses.Count > 0)
            {
                AppendItemsByClass(policy.AllowedClasses, policy.IsNullable, policy.NullLabel);
            }

            this._notifyAdapterOfChange = true;
        }

        private void AppendItemsByClass(IList<Class> classes, bool includeNullOption, string nullLabel)
        {
            List<Entity> entities = new List<Entity>();
            CMFEnvironment environment = null;

            ValueEditorAdapter adapter = this._adapter;
            if (adapter == null)
                return;

            
            IEnumerable<Domain> entityDomains = Domain.GetEntityDomains(adapter.Entities);
            Domain domain = Domain.GetCommonDomain(entityDomains);
            

            foreach (Class targetClass in classes)
            {
                if (environment == null)
                    environment = targetClass.Environment;

                var targetClassInstances = environment.Entities.GetEntities(
                    targetDomain: domain, 
                    targetClass:targetClass,
                    subDomainLevels: 0,  // Do not allow selection of objects in a lower domain than the referencing entity
                    parentDomainLevels: -1, // Pick up objects in all parent domains
                    
                    args: new EntityInitArgs(ObjectInitState.Existing) {Detail = ObjectDetailLevel.ALL}
                );

                entities.AddRange(targetClassInstances);
            }

            AppendItemsByEntity(entities, includeNullOption, nullLabel);
        }

        private void AppendItemsByEntity(IEnumerable<Entity> entities, bool includeNullOption, string nullLabel)
        {
            if (String.IsNullOrEmpty(this.LabelPropertyName))
            {
                // TODO: Add sorting using a new comparer EntityLabelComparer (set to use title or name or id)

                // Entity Option Wrapper will resolve title if possible, or display name of entity
                this.SelectedValuePath = "Value";

                if (includeNullOption)
                {
                    int idx = this.Items.Add(new EntityOptionWrapper<Entity>(null, nullLabel));
                    if (this.ValueWorking == null)
                        this.SelectedIndex = idx;
                }

                foreach (Entity entity in entities)
                {
                    EntityOptionWrapper<Entity> value = new EntityOptionWrapper<Entity>(entity);
                    this.Items.Add(value);

                    if (Entity.EntityReferencesAreEqual(entity, this.ValueWorking))
                    {
                        this.SelectedValue = this.ValueWorking;
                    }
                }
            }
            else
            {
                // TODO: Add sorting using EntityPropertyValueComparer

                // PropertyValue object will be placed into this ItemsControl's ItemsSource 
                // collection. Each property value contains a reference to the entity it came 
                // from in a property named Entity. The selection path ensures that this control's 
                // SelectedValue will reflect the entity associated with the chosen value. The label 
                // will be the string representation of the value (provided by its .ToString() method)
                this.SelectedValuePath = "Entity";

                if (includeNullOption)
                {
                    int idx = this.Items.Add(new IndeterminatePropertyValue(this.Adapter.ValuePolicy.TargetEntities, null, nullLabel));
                    if (this.ValueWorking == null)
                        this.SelectedIndex = idx;
                }

                foreach (Entity entity in entities)
                {
                    PropertyValue value = entity.GetPropertyValue(LabelPropertyName, loadUnloaded: true, resolveInheritedValues: true);
                    this.Items.Add(value);

                    if (Entity.EntityReferencesAreEqual(entity, this.ValueWorking))
                    {
                        this.SelectedValue = this._valueWorking;
                    }
                }
            }

        }


        #endregion




        #region Event Handlers

        void OnAdapterValuePolicyChanged(object sender, EventArgs e)
        {
            this.RefreshItems();
        }

        void OnAdapterValueCommittedChanged(object sender, EventArgs e)
        {
            if ((this.Adapter == null) || this.Adapter.ValueIsChanged || this._ignoreAdapterChange)
            {
                Debug.Print("EntityReferenceComboBoxValueEditor._adapter_ValueCommittedChanged(): ABORTING due to null adapter or User edit in progress");
                return;
            }

            this.RefreshSelectedValue();
        }

        void OnAdapterReverted(object sender, EventArgs e)
        {
            if (this.Adapter == null)
                return;

            this.RefreshSelectedValue();
        }

        void OnValueWorkingEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if ((e == null) || (e.Property == null))
                return;

            if (e.Property.Name == this.LabelPropertyName)
                this.RefreshItems();
        }

        protected override void OnSelectionChanged(SelectionChangedEventArgs e)
        {
            // STEP 1: Call base class functionality
            base.OnSelectionChanged(e);

            // STEP 2: ABORT if we cannot (or should not) continue
            if (!this._notifyAdapterOfChange || (this.Adapter == null))
                return;

            // STEP 3: Update working value and COMMIT immediately if possible
            this._ignoreAdapterChange = true;

            _adapter.ValueWorking = this.SelectedValue;
            if (this._adapter.ValueWorkingIsValid)
            {
                this._adapter.Commit();
            }

            this._ignoreAdapterChange = false;
        }

        #endregion
    }
}
