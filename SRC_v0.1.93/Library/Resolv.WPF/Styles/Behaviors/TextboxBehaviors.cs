using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;


namespace Resolv.WPF.Styles.Behaviors
{

    /// <summary>
    /// This class provides an attached property SelectTextOnFocus that provides functionality 
    /// to reliably select all text when focus enters a textbox. This is to work around some 
    /// strange behaviour in WPF where handing OnGotFocus or OnGotKeyboardFocus doesn't 
    /// highlight all text when the user clicks into the textbox (but it works when focus 
    /// is achieved with the TAB key). This will work with keyboard, mouse and stylus.
    /// 
    /// Sourced from a solution at http://stackoverflow.com/a/2674291/949129
    /// 
    /// <Code>
    ///     xmlns:behaviors="clr-namespace:Resolv.WPF.Styles.Behaviors;assembly=Resolv.WPF" 
    ///     <TextBox behaviors:TextBoxBehaviors.SelectTextOnFocus="True" />
    /// </Code>
    /// </summary>
    public class TextBoxBehaviors: DependencyObject
    {
        #region SelectTextOnFocus Property

        #region Dependency Property Declarations

        /// <summary>
        /// Specifies that the textbox should automatically select all text 
        /// when it receives focus
        /// </summary>
        public static readonly DependencyProperty SelectTextOnFocusProperty = DependencyProperty.RegisterAttached(
            "SelectTextOnFocus",
            typeof(bool),
            typeof(TextBoxBehaviors),
            new PropertyMetadata(false, SelectTextOnFocusPropertyChanged));

        #endregion // Dependency Property Declarations


        #region Dependency Property Get/Set Implementations

        [AttachedPropertyBrowsableForChildrenAttribute(IncludeDescendants = false)]
        [AttachedPropertyBrowsableForType(typeof(TextBox))]
        public static bool GetSelectTextOnFocus(DependencyObject @object)
        {
            return (bool)@object.GetValue(SelectTextOnFocusProperty);
        }

        public static void SetSelectTextOnFocus(DependencyObject @object, bool value)
        {
            @object.SetValue(SelectTextOnFocusProperty, value);
        }

        #endregion // Dependency Property Get/Set Implementations


        #region Private Members

        private static void SelectTextOnFocusPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var textBox = d as TextBox;
            if (textBox == null) return;

            if ((e.NewValue as bool?).GetValueOrDefault(false))
            {
                textBox.GotKeyboardFocus += OnKeyboardFocusSelectText;
                textBox.PreviewMouseLeftButtonDown += OnMouseLeftButtonDown;
            }
            else
            {
                textBox.GotKeyboardFocus -= OnKeyboardFocusSelectText;
                textBox.PreviewMouseLeftButtonDown -= OnMouseLeftButtonDown;
            }
        }

        private static void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dependencyObject = GetParentFromVisualTree(e.OriginalSource);
            if (dependencyObject == null) return;

            var textBox = dependencyObject as TextBox;
            if (textBox != null && (!textBox.IsKeyboardFocusWithin))
            {
                textBox.Focus();
                e.Handled = true;
            }
        }

        private static DependencyObject GetParentFromVisualTree(object source)
        {
            DependencyObject parent = source as UIElement;
            while (parent != null && !(parent is TextBox))
            {
                parent = VisualTreeHelper.GetParent(parent);
            }

            return parent;
        }

        private static void OnKeyboardFocusSelectText(object sender, KeyboardFocusChangedEventArgs e)
        {
            var textBox = e.OriginalSource as TextBox;
            if (textBox != null)
                textBox.SelectAll();
        }

        #endregion // Private Members

        #endregion // SelectTextOnFocus Property

    }
}