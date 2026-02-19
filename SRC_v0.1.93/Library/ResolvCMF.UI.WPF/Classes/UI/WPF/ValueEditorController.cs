using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Data;
using System.Windows.Input;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF;
using Resolv.CMF.UI.WPF.EntityEditors;
using Resolv.WPF;

namespace Resolv.CMF.UI.WPF
{
    public class ValueEditorController : FrameworkElement
    {
        #region internal class def for ValueEditorCollection

        private static Func<ValueEditorController, ValueEditorCollection> CollectionFactory;
        public class ValueEditorCollection : Collection<IPropertyValueEditor>
        {
            private ValueEditorController _controller;

            internal static void Initialize()
            {
                ValueEditorController.CollectionFactory = CreateCollection;
            }

            private static ValueEditorCollection CreateCollection(ValueEditorController controller)
            {
                return new ValueEditorCollection(controller);
            }

            private ValueEditorCollection(ValueEditorController controller)
            {
                _controller = controller;
            }

            public new void Add(IPropertyValueEditor item)
            {
                if (this._controller == null)
                    throw new InvalidOperationException("Cannot call Add/Remove on ValueEditorCollection when no Controller reference has been set");

                //TODO: Need to check for if item is already in collection?
                //Add to collection
                base.Add(item);


                //Inspect value of attached BoundPropertyName to fetch Property reference and apply to editor's DataSource
                string boundPropertyName = GetBoundPropertyName(item as DependencyObject);
                _controller.RefreshPropertyBinding(item, boundPropertyName);

                string linkedPropertyName = GetLinkedPropertyName(item as DependencyObject);
                _controller.RefreshLinkedPropertyBinding(item, linkedPropertyName);
            }

            public new void Remove(IPropertyValueEditor item)
            {
                if (item.DataSource != null)
                {
                    this._controller.UnsubscribeToDataSource(item.DataSource);
                }

                //remove from collection
                base.Remove(item);
            }
        }

        #endregion



        #region Field and Constant Declarations

        //protected static ControlTemplate EditorErrorAdornerTemplate;

        private ValueEditorCollection _valueEditors;
        private EntitySelection _source;

        private static ResourceDictionary errorRes = new ResourceDictionary(); //Can we make the ResourceDictionary static so we don't have to initialise it every time?

        public event PVECompletedOperationEventHandler EditorCommitted;
        public event PVECompletedOperationEventHandler EditorCommitFailed;            

        #endregion // Field and Constant Declarations



        #region Constructor

        //static ValueEditorController()
        //{
        //    // Get a reference to the property sheet error adorner template
        //    //EditorErrorAdornerTemplate = Application.Current.TryFindResource(new ComponentResourceKey(typeof(ValueEditorController), "PropertyEditorControlErrorAdornerTemplate")) as ControlTemplate;
        //    EditorErrorAdornerTemplate = Application.Current.TryFindResource(new ComponentResourceKey(typeof(PropertySheet), "PropertySheetErrorAdornerTemplate")) as ControlTemplate;
        //}

        public ValueEditorController()
        {
            //initialise ValueEditorCollection
            ValueEditorCollection.Initialize();
            _valueEditors = CollectionFactory(this);

            errorRes.Source = new Uri("pack://application:,,,/ResolvCMF.UI.WPF;component/Resources/InputErrorTemplates.xaml", UriKind.RelativeOrAbsolute);
        }

        #endregion // Constructor



        #region Properties

        public ValueEditorCollection ValueEditors   //We *could* completely hide this collection by offering wrapper Add/Remove methods
        {
            get { return _valueEditors; }
        }


        public Entity SourceEntity
        {
            set
            {
                if (this.Source != null && this.Source.ContentEquals(value))
                    return;

                this.Source = (value != null) 
                    ? new EntitySelection(value)
                    : null;
            }
            get
            {
                if (this.Source == null)
                    return null;

                if (this.Source.SelectionType != EntitySelectionType.SingleSelection)
                    throw new InvalidOperationException("Cannot return source entity for a Value Editor Controller that is bound to multiple entities. Use SourceEntities property instead.");

                return this.Source[0];
            }
        }

        public IEnumerable<Entity> SourceEntities
        {
            set
            {
                if (this.Source != null && (this.Source.ContentEquals(value)))
                    return;

                this.Source = new EntitySelection(value);
            }
            get
            {
                if (this.Source != null)
                {
                    foreach (var entity in this.Source)
                    {
                        yield return entity;
                    }                    
                }
            }
        }

        public EntitySelection Source
        {
            get { return _source; }
            set
            {
                if (this._source == value)
                    return;

                this._source = value;

                foreach (IPropertyValueEditor editor in ValueEditors)
                {
                    string boundPropertyName = GetBoundPropertyName(editor as DependencyObject);
                    RefreshPropertyBinding(editor, boundPropertyName);

                    string linkedPropertyName = GetLinkedPropertyName(editor as DependencyObject);
                    RefreshLinkedPropertyBinding(editor, linkedPropertyName); 

                    //if (editor.DataSource != null)
                    //{
                        editor.DataSource.IsAutoUpdate = true;
                        editor.DataSource.Entities = _source;
                    //}
                }
            }
        }

        public CMFEnvironment Environment
        {
            get 
            { 
                return (_source == null) ? null : _source.Environment; 
            }
        }

        public CMFSystem System
        {
            get
            {
                CMFEnvironment env = this.Environment;
                return (Environment != null) ? env.System : null;
            }
        }

        public string ErrorAdornerTemplate
        {
            set
            {
                foreach (IPropertyValueEditor editor in ValueEditors)
                {
                    ControlTemplate adornerTemplate = errorRes[value] as ControlTemplate;
                    Adorners.SetTemplate(editor as UIElement, adornerTemplate);
                }
            }
        }
        #endregion



        #region ControllerName Attached Properties

        public static readonly DependencyProperty ControllerNameProperty =
            DependencyProperty.RegisterAttached("ControllerName", typeof(string), typeof(ValueEditorController), new PropertyMetadata(ControllerNameChanged));


        public static string GetControllerName(DependencyObject obj)
        {
            return (string)obj.GetValue(ControllerNameProperty);
        }
        public static void SetControllerName(DependencyObject obj, string value)
        {
            obj.SetValue(ControllerNameProperty, value);
        }


        public static void ControllerNameChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            var element = sender as FrameworkElement;

            // STEP 1: Check sender is actually a PropertyValueEditor
                IPropertyValueEditor editor = sender as IPropertyValueEditor;
                if (editor == null)
                    return;

            // STEP 2: Determine previous and new controller references
                // Previous Controller (named by previous property value)
                ValueEditorController oldController = null;
                if((string)e.OldValue != null)
                    oldController = element.FindDependencyObjectUpLogicalTree((string)e.OldValue) as ValueEditorController;

                // New Controller (named by new property value)
                ValueEditorController newController = element.FindDependencyObjectUpLogicalTree((string)e.NewValue) as ValueEditorController;

            // STEP 3: Register the control with the new controller (and detach from the old one)
                if (oldController != null)
                    oldController.ValueEditors.Remove(editor);

                if (newController != null)
                    newController.ValueEditors.Add(editor);

            // STEP 4: Set up *default* error adorner for the control
                ControlTemplate adornerTemplate = errorRes["DefaultInputErrorAdornerTemplate"] as ControlTemplate;
                Adorners.SetTemplate(element, adornerTemplate);
        }

        #endregion



        #region BoundPropertyName Attached Properties

        public static readonly DependencyProperty BoundPropertyNameProperty =
            DependencyProperty.RegisterAttached("BoundPropertyName", typeof(string), typeof(ValueEditorController), new PropertyMetadata(BoundPropertyNameChanged));


        public static string GetBoundPropertyName(DependencyObject obj)
        {
            return (string)obj.GetValue(BoundPropertyNameProperty);
        }
        public static void SetBoundPropertyName(DependencyObject obj, string value)
        {
            obj.SetValue(BoundPropertyNameProperty, value);
        }


        public static void BoundPropertyNameChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            // STEP 1: Ensure 'sender' of attached property is a PropertyValueEditor
                var element = sender as FrameworkElement;
                var editor = sender as IPropertyValueEditor;
                if (editor == null)
                    return;

            // STEP 2: Attempt to get a reference to the PropertyValueEditor used by sender
                string controllerName = GetControllerName(element);
                if (String.IsNullOrEmpty(controllerName))
                    return;

                ValueEditorController controller = element.FindDependencyObjectUpLogicalTree(controllerName) as ValueEditorController;
                if (controller == null)
                    return;
            
            // STEP 3: Establish CMF property binding
                controller.RefreshPropertyBinding(editor, (string)e.NewValue);            
        }

        #endregion



        #region LinkedPropertyName Attached Properties

        // TODO: Remove all of this once LinkedSimplePropertyType is implemented and the need to specify LinkedPropertyName in XAML is unnecessary

        public static readonly DependencyProperty LinkedPropertyNameProperty =
            DependencyProperty.RegisterAttached(
                "LinkedPropertyName", 
                typeof(string), 
                typeof(ValueEditorController), 
                new PropertyMetadata(LinkedPropertyNameChanged)
            );

        public static string GetLinkedPropertyName(DependencyObject obj)
        {
            return (string)obj.GetValue(LinkedPropertyNameProperty);
        }


        public static void SetLinkedPropertyName(DependencyObject obj, string value)
        {
            obj.SetValue(LinkedPropertyNameProperty, value);
        }


        public static void LinkedPropertyNameChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            // STEP 1: Ensure 'sender' of attached property is a PropertyValueEditor            
            var editor = sender as IPropertyValueEditor;
            if (editor == null)
                return;

            // STEP 2: Check the editor implements ILinkedPropertyValueDisplay interface
            if (!(sender is ILinkedPropertyValueDisplay))
                return;

            // STEP 3: Attempt to get a reference to the PropertyValueEditor used by sender
            var element = sender as FrameworkElement;
            string controllerName = GetControllerName(element);
            if (String.IsNullOrEmpty(controllerName))
                return;

            ValueEditorController controller = element.FindDependencyObjectUpLogicalTree(controllerName) as ValueEditorController;
            if (controller == null)
                return;

            // STEP 3: Establish CMF property binding
            controller.RefreshLinkedPropertyBinding(editor, (string)e.NewValue);
        }

        #endregion



        #region Event handlers

        private static void show_ErrorDisplay(object sender, CompletedOperationArgs args)
        {
            var errorDisp = (sender as PropertyValueEditorEntityBinding).EditorControl as IValueEditorErrorDisplay;
            if (errorDisp != null)
                errorDisp.ShowErrorDisplay(args);
        }

        private static void clear_ErrorDisplay(object sender, CompletedOperationArgs args)
        {
            var errorDisp = (sender as PropertyValueEditorEntityBinding).EditorControl as IValueEditorErrorDisplay;
            if(errorDisp != null)
                errorDisp.ClearErrorDisplay();
        }

        //Bubble the event (so we could simply hook uo whatever listener to the contorller, rather than all the 
        //individual editors
        private void OnEditorCommitted(object sender, CompletedOperationArgs args)
        {
            if (this.EditorCommitted != null)
                this.EditorCommitted(this, args);
        }

        private void OnEditorCommitFailed(object sender, CompletedOperationArgs args)
        {
            if (this.EditorCommitFailed != null)
                this.EditorCommitFailed(this, args);
        }

        #endregion



        #region Helpers


        public void RefreshPropertyBinding(IPropertyValueEditor editor, string boundPropertyName)
        {
            if (this.Environment == null)
                return;

            if (String.IsNullOrEmpty(boundPropertyName))
                return;

            EntitySelection entities = this.Source;
            if (entities != null)
            {
                Property property = this.Environment.Properties.GetItem(this.Environment.Root.Id, boundPropertyName);

                if (editor.DataSource == null)
                {
                    editor.DataSource = property.System.NewPropertyValueEditorEntityBinding(entities, property);
                }
                else
                {
                    editor.DataSource.Property = property;
                    editor.DataSource.Entities = entities;
                }
                editor.DataSource.PropertyValuePolicy = entities.GetPropertyValuePolicy(property);

                UnsubscribeToDataSource(editor.DataSource);
                SubscribeToDataSource(editor.DataSource);
            }
            else
            {
                editor.DataSource = null;
            }
        }

        public void RefreshLinkedPropertyBinding(IPropertyValueEditor editor, string linkedPropertyName)
        {
            if (this.Environment == null)
                return;

            if (String.IsNullOrEmpty(linkedPropertyName))
                return;

            // TODO: Figure out a scheme for determining which domain to use for loading properties. Perhaps the Environment should contain a default domain?
            Property linkedProp = this.Environment.Properties.GetItem(this.Environment.Root.Id, linkedPropertyName);
            //PropertyValuePolicy policy = this.Source.GetPropertyValuePolicy(property);

            var datasource = editor.DataSource as LinkedSimplePropertyValueEditorEntityBinding;
            if (datasource != null)
                datasource.LinkedProperty = linkedProp;
            // editor.DataSource.PropertySettings = property.Settings;       // TODO: Implement method in EntitySelection for "merging" property settings
            //editor.DataSource.PropertyValuePolicy = policy;

            UnsubscribeToDataSource(editor.DataSource);
            SubscribeToDataSource(editor.DataSource);
        }


        public bool SubscribeToDataSource(PropertyValueEditorEntityBinding binding)
        {
            if (binding == null)
                return false;

            //Hook up events
            binding.CommitFailed += new PVECompletedOperationEventHandler(show_ErrorDisplay);
            binding.Committed += new PVECompletedOperationEventHandler(clear_ErrorDisplay);

            binding.CommitFailed += new PVECompletedOperationEventHandler(this.OnEditorCommitFailed);
            binding.Committed += new PVECompletedOperationEventHandler(this.OnEditorCommitted);

            return true;
        }


        public bool UnsubscribeToDataSource(PropertyValueEditorEntityBinding binding)
        {
            if (binding == null)
                return false;

            // Ensure we are not subscribed multiple times
            binding.CommitFailed -= new PVECompletedOperationEventHandler(show_ErrorDisplay);
            binding.Committed -= new PVECompletedOperationEventHandler(clear_ErrorDisplay);

            binding.CommitFailed -= new PVECompletedOperationEventHandler(this.OnEditorCommitFailed);
            binding.Committed -= new PVECompletedOperationEventHandler(this.OnEditorCommitted);

            return true;
        }



        #endregion



        #region Public methods

        public void Commit()
        {
            foreach (IPropertyValueEditor editor in ValueEditors)
            {
                editor.DataSource.Commit();
            }
        }

        public void Revert()
        {
            foreach (IPropertyValueEditor editor in ValueEditors)
            {
                editor.DataSource.Revert();
            }
        }

        #endregion

    }
}

