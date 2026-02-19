using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;

namespace Resolv.WPF.Styles.Behaviors
{
    /// <summary>
    /// Provides attached properties for customising WPF Windows
    /// </summary>
    public class WindowBehaviors
    {
        // Sourced from http://stackoverflow.com/a/3247575/949129

        #region Win32 imports

        private const int GWL_STYLE = -16;
        private const int WS_SYSMENU = 0x80000;
        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        #endregion


        #region Hide Close Button

        #region HideCloseButton Attached Property



        /// <summary>
        /// Hides the window Close button (note that ALT+F4 can still close the window). Hiding the close button is not supported in XAML normally.
        /// 
        /// Usage
        /// <Code>
        ///     <Window 
        ///         x:Class="WafClient.Presentation.Views.SampleWindow"
        ///         xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        ///         xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        ///         xmlns:behaviors="clr-namespace:Resolv.WPF.Styles.Behaviors;assembly=Resolv.WPF" 
        ///         ResizeMode="NoResize"
        ///         behaviors:WindowBehaviors.HideCloseButton="True">
        ///         ...
        ///     </Window>
        /// </Code>
        /// </summary>
        public static readonly DependencyProperty HideCloseButtonProperty =
            DependencyProperty.RegisterAttached(
                "HideCloseButton",
                typeof (bool),
                typeof(WindowBehaviors),
                new FrameworkPropertyMetadata(false, new PropertyChangedCallback(HideCloseButtonChangedCallback)));

        [AttachedPropertyBrowsableForType(typeof(Window))]
        public static bool GetHideCloseButton(Window obj) {
            return (bool)obj.GetValue(HideCloseButtonProperty);
        }

        [AttachedPropertyBrowsableForType(typeof(Window))]
        public static void SetHideCloseButton(Window obj, bool value) {
            obj.SetValue(HideCloseButtonProperty, value);
        }

        private static void HideCloseButtonChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var window = d as Window;
            if (window == null) return;

            var hideCloseButton = (bool)e.NewValue;
            if (hideCloseButton && !GetIsHiddenCloseButton(window)) {
                if (!window.IsLoaded) {
                    window.Loaded += HideWhenLoadedDelegate;
                }
                else {
                    HideCloseButton(window);
                }
                SetIsHiddenCloseButton(window, true);
            }
            else if (!hideCloseButton && GetIsHiddenCloseButton(window)) {
                if (!window.IsLoaded) {
                    window.Loaded -= ShowWhenLoadedDelegate;
                }
                else {
                    ShowCloseButton(window);
                }
                SetIsHiddenCloseButton(window, false);
            }
        }



        private static readonly RoutedEventHandler HideWhenLoadedDelegate = (sender, args) => {
            if (sender is Window == false) return;
            var w = (Window)sender;
            HideCloseButton(w);
            w.Loaded -= HideWhenLoadedDelegate;
        };

        private static readonly RoutedEventHandler ShowWhenLoadedDelegate = (sender, args) => {
            if (sender is Window == false) return;
            var w = (Window)sender;
            // HideCloseButton(w);  // This was like this in the code sample. Is this wrong?
            ShowCloseButton(w);
            w.Loaded -= ShowWhenLoadedDelegate;
        };

        private static void HideCloseButton(Window w) {
            var hwnd = new WindowInteropHelper(w).Handle;
            SetWindowLong(hwnd, GWL_STYLE, GetWindowLong(hwnd, GWL_STYLE) & ~WS_SYSMENU);
        }

        private static void ShowCloseButton(Window w) {
            var hwnd = new WindowInteropHelper(w).Handle;
            SetWindowLong(hwnd, GWL_STYLE, GetWindowLong(hwnd, GWL_STYLE) | WS_SYSMENU);
        }

        #endregion

        #region IsHiddenCloseButton (readonly attached property)

        private static readonly DependencyPropertyKey IsHiddenCloseButtonKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "IsHiddenCloseButton",
                typeof (bool),
                typeof(WindowBehaviors),
                new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty IsHiddenCloseButtonProperty =
            IsHiddenCloseButtonKey.DependencyProperty;

        [AttachedPropertyBrowsableForType(typeof(Window))]
        public static bool GetIsHiddenCloseButton(Window obj) {
            return (bool)obj.GetValue(IsHiddenCloseButtonProperty);
        }

        private static void SetIsHiddenCloseButton(Window obj, bool value) {
            obj.SetValue(IsHiddenCloseButtonKey, value);
        }

        #endregion

        #endregion // Hide Close Button

    }
}
