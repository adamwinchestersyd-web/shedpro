using System.Windows;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.ValueTypes;

namespace Resolv.CMF.UI.WPF.ValueEditors
{
    public sealed class DefaultValueEditorSelector : ValueEditorSelectorBase
    {
        #region Singleton Accessor

        private static DefaultValueEditorSelector _instance;

        public static DefaultValueEditorSelector Instance
        {
            get { return _instance ?? (_instance = new DefaultValueEditorSelector()); }
        }

        #endregion // Singleton Accessor


        #region Implementation

        protected override IValueEditor DoGetValueEditor(PropertyValue propertyValue, object value, ValuePolicy valuePolicy)
        {
            // TODO: Refactor this code / provide means to extend
            IValueEditor editor = null;
            if (propertyValue.Property.ValueType is EntityChildValueType)
            {
                // Handle child entity references with in-place entity creation control
                editor = new EntityChildValueEditor();
            }
            else if (propertyValue.Property.ValueType is EntityValueType)
            {
                // Handle other types of entity reference differently
                editor = new EntityReferenceComboBoxValueEditor();
            }
            else if (propertyValue.Property.ValueType is NumericRangeValueType)
            {
                editor = new NumericRangeValueEditor();
            }
            else if ((valuePolicy is IValueOptionsList) && (((IValueOptionsList)valuePolicy).IsLimitedToList))
            {
                editor = new ComboBoxValueEditor();
            }

            if (editor == null)
            {
                // TEMP CODE: Initialise textbox in all other cases
                editor = new TextValueEditor { TextWrapping = TextWrapping.WrapWithOverflow, AcceptsReturn = (propertyValue.Property.ValueType is StringValueType) };
            }

            return editor;
        }

        #endregion // Implementation
    }
}
