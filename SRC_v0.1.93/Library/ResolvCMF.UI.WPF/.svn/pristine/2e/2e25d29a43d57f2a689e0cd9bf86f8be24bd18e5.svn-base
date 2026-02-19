using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

namespace Resolv.CMF.UI.WPF
{
    public class AdornedPlaceholder : FrameworkElement
    {
        public Adorner Adorner
        {
            get
            {
                Visual current = this;
                while (current != null && !(current is Adorner))
                {
                    current = (Visual)VisualTreeHelper.GetParent(current);
                }

                return (Adorner)current;
            }
        }

        public FrameworkElement AdornedElement
        {
            get
            {
                return Adorner == null ? null : Adorner.AdornedElement as FrameworkElement;
            }
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            var controlAdorner = Adorner as ControlAdorner;
            if (controlAdorner != null)
            {
                controlAdorner.Placeholder = this;
            }

            FrameworkElement e = AdornedElement;
            return new Size(e.ActualWidth, e.ActualHeight);
        }

    }
    


    public class ControlAdorner : Adorner
    {
        private static int POPUP_WIDTH_OFFSET = 8;
        private Popup _popup;
        private Control _child;
        public AdornedPlaceholder Placeholder { get; set; }

        private Popup Popup
        {
            get
            {
                if (_popup == null && this.Child != null)
                    _popup = Child.Template.FindName("tooltipPopup", Child) as Popup;

                return _popup;
            }
        }

        public ControlAdorner(UIElement adornedElement)
            : base(adornedElement)
        {
        }

        protected override int VisualChildrenCount
        {
            get { return 1; }
        }

        protected override Visual GetVisualChild(int index)
        {
            if (index != 0) throw new ArgumentOutOfRangeException();
            return _child;
        }

        public Control Child
        {
            get { return _child; }
            set
            {
                if (_child != null)
                {
                    RemoveVisualChild(_child);
                }
                _child = value;
                if (_child != null)
                {
                    AddVisualChild(_child);
                }
            }
        }

        protected override Size MeasureOverride(Size constraint)
        {
            _child.Measure(constraint);
            AdjustPopupLocation();
            return _child.DesiredSize;
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            _child.Arrange(new Rect(new Point(0, 0), finalSize));
            UpdateLocation();
            if (Popup != null)
                Popup.Width = finalSize.Width + POPUP_WIDTH_OFFSET;
            return new Size(_child.ActualWidth, _child.ActualHeight);
        }

        private void UpdateLocation()
        {
            if (Placeholder == null) return;
            Transform t = (Transform)TransformToDescendant(Placeholder);
            if (t == Transform.Identity) return;
            var oldTransfor = RenderTransform;
            if (oldTransfor == null || oldTransfor == Transform.Identity)
            {
                RenderTransform = t;
            }
            else
            {
                TransformGroup g = new TransformGroup();
                g.Children.Add(oldTransfor);
                g.Children.Add(t);
                RenderTransform = new MatrixTransform(g.Value);
            }
        }

        public void AdornerSizeOrLocationChanged(object sender, EventArgs e)
        {
            //TODO: By making ControlAdorner class too closely tied to the xaml, eg, using direct name reference
            //the encapsulation is broken. Consider adding extra Depedency Properties to re-encapsulate the class.
            AdjustPopupLocation();
        }

        private void AdjustPopupLocation()
        {
            if (Popup != null)
            {
                var offset = Popup.HorizontalOffset;
                Popup.HorizontalOffset = offset + 1;
                Popup.HorizontalOffset = offset;
            }
        }
    }


    //TODO: The encapsulation is broken by referring directly to xaml (template) element names.
    //Consider adding extra Depedency Properties to re-encapsulate the class.
    public class Adorners
    {
        private class AdornerHelperControl : Control
        {
            public UIElement Adorned { get; set; }

            public override void OnApplyTemplate()
            {
                base.OnApplyTemplate();

                Button tooltipCloseBtn = Template.FindName("tooltipCloseBtn", this) as Button;
                tooltipCloseBtn.Click += tooltipCloseBtnClicked;
            }

            private void tooltipCloseBtnClicked(object sender, EventArgs e)
            {
                if (Adorned != null)
                    Adorners.SetTooltipVisible(Adorned, false);
            }
        }

        #region Template attached property

        public static readonly DependencyProperty TemplateProperty = 
            DependencyProperty.RegisterAttached("Template", typeof(ControlTemplate), typeof(Adorners), new PropertyMetadata(TemplateChanged));

        public static ControlTemplate GetTemplate(UIElement target)
        {
            return (ControlTemplate)target.GetValue(TemplateProperty);
        }
        public static void SetTemplate(UIElement target, ControlTemplate value)
        {
            target.SetValue(TemplateProperty, value);
        }
        private static void TemplateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            UpdateAdorner((FrameworkElement)d, GetIsVisible((UIElement)d), (ControlTemplate)e.NewValue, GetTooltipMessage((UIElement)d), GetTooltipVisible((UIElement)d), true);
        }

        #endregion



        #region TooltipMessage attached property

        public static readonly DependencyProperty TooltipMessageProperty =
            DependencyProperty.RegisterAttached("TooltipMessage", typeof(string), typeof(Adorners), new PropertyMetadata(TooltipMessageChanged));

        public static string GetTooltipMessage(UIElement target)
        {
            return (string)target.GetValue(TooltipMessageProperty);
        }
        public static void SetTooltipMessage(UIElement target, string value)
        {
            target.SetValue(TooltipMessageProperty, value);
        }
        private static void TooltipMessageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            UpdateAdorner((FrameworkElement)d, GetIsVisible((UIElement)d), GetTemplate((UIElement)d), (string)e.NewValue, GetTooltipVisible((UIElement)d), true);
        }



        private static void RefreshTooltipMessage(Control control, string tooltipMessage)
        {
            if (tooltipMessage != null)
            {
                TextBlock textBlock = control.Template.FindName("tooltipTextBlock", control) as TextBlock;
                if (textBlock.Text != tooltipMessage)
                    textBlock.Text = tooltipMessage;
            }
        }


        #endregion



        #region TooltipVisible attached property

        public static readonly DependencyProperty TooltipVisibleProperty =
            DependencyProperty.RegisterAttached("TooltipVisible", typeof(bool), typeof(Adorners), new PropertyMetadata(TooltipVisibleChanged));

        public static bool GetTooltipVisible(UIElement target)
        {
            return (bool)target.GetValue(TooltipVisibleProperty);
        }
        public static void SetTooltipVisible(UIElement target, bool value)
        {
            target.SetValue(TooltipVisibleProperty, value);
        }
        private static void TooltipVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            UpdateAdorner((FrameworkElement)d, GetIsVisible((UIElement)d), GetTemplate((UIElement)d), GetTooltipMessage((UIElement)d), (bool)e.NewValue, true);
        }

        #endregion



        #region IsVisible attached property

        public static readonly DependencyProperty IsVisibleProperty =
            DependencyProperty.RegisterAttached("IsVisible", typeof(bool), typeof(Adorners), new PropertyMetadata(IsVisibleChanged));

        public static bool GetIsVisible(UIElement target)
        {
            return (bool)target.GetValue(IsVisibleProperty);
        }
        public static void SetIsVisible(UIElement target, bool value)
        {
            target.SetValue(IsVisibleProperty, value);
        }
        private static void IsVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            UpdateAdorner((FrameworkElement)d, (bool)e.NewValue, GetTemplate((UIElement)d), GetTooltipMessage((UIElement)d), GetTooltipVisible((UIElement)d), true);
        }

        #endregion

        
        
        #region InternalAdorner attached property

        public static readonly DependencyProperty InternalAdornerProperty =
            DependencyProperty.RegisterAttached("InternalAdorner", typeof(ControlAdorner), typeof(Adorners));

        public static ControlAdorner GetInternalAdorner(DependencyObject target)
        {
            return (ControlAdorner)target.GetValue(InternalAdornerProperty);
        }
        public static void SetInternalAdorner(DependencyObject target, ControlAdorner value)
        {
            target.SetValue(InternalAdornerProperty, value);
        }

        #endregion



        public delegate void UpdateAdornerDelegate(FrameworkElement adorned);

        private static void UpdateAdorner(FrameworkElement adorned)
        {
            UpdateAdorner(adorned, GetIsVisible(adorned), GetTemplate(adorned), GetTooltipMessage(adorned), GetTooltipVisible(adorned), false);
        }

        //TODO: Consider spliting this method into individual methods for the changed attached property for efficiency?
        private static void UpdateAdorner(FrameworkElement adorned, bool isVisible, ControlTemplate controlTemplate, string tooltipMessage, bool tooltipVisible, bool retry)
        {
            var layer = AdornerLayer.GetAdornerLayer(adorned);

            if (layer == null)
            {
                // if we don't have an adorner layer it's probably
                // because it's too early in the window's construction
                // Let's re-run at a slightly later time         
                //object[] prams = {adorned};
                if (retry)
                {
                    Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Loaded, new UpdateAdornerDelegate(UpdateAdorner), adorned);    
                }
                return;
            }

            var existingAdorner = GetInternalAdorner(adorned);
            if (existingAdorner == null)
            {
                if (controlTemplate != null && isVisible)
                {
                    // show                    
                    var control = new AdornerHelperControl() { Template = controlTemplate, Focusable = false, };

                    control.Adorned = adorned;
                    control.ApplyTemplate();

                    RefreshTooltipMessage(control, tooltipMessage);

                    var newAdorner = new ControlAdorner(adorned);
                    newAdorner.Child = control;
                    layer.Add(newAdorner);                    
                    SetInternalAdorner(adorned, newAdorner);

                    Popup popup = controlTemplate.FindName("tooltipPopup", control) as Popup; //Set visibility of tooltip
                    popup.PlacementTarget = newAdorner;
                    //popup.Width = adorned.ActualWidth;
                    popup.IsOpen = true;

                    //Damn this feels like a hack? Don't WPF provide an event for position change of UIElements?
                    //Test the situation when we are embedded in a sub-level window.
                    //Also this doesn;t quite seem to account for *ALL* situations such as the windows's layout change
                    //causing the adorned element shit position WITHIN the window? But those maybe moot points as
                    //such drastic changes probably calls for the control to be re-freshed.
                    Window parentWindow = Window.GetWindow(adorned);
                    parentWindow.LocationChanged += newAdorner.AdornerSizeOrLocationChanged;
                }
            }
            else
            {
                if (controlTemplate != null && isVisible)
                {
                    Control control = existingAdorner.Child;

                    if (control.Template != controlTemplate) //Switch Template
                    {
                        control.Template = controlTemplate;
                        control.ApplyTemplate();
                    }

                    RefreshTooltipMessage(control, tooltipMessage); //Refresh tooltip text (if necessary)

                    Popup popup = controlTemplate.FindName("tooltipPopup", control) as Popup; //Set visibility of tooltip
                    popup.IsOpen = tooltipVisible ? true : false;
                    //popup.Width = adorned.ActualWidth;
                }
                else
                {
                    // hide
                    existingAdorner.Child = null;
                    layer.Remove(existingAdorner);
                    SetInternalAdorner(adorned, null);
                }
            }
        }
    }


}
