using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Input;

namespace ForeSite.Designer.Commanding
{
    public class WPFCommands
    {
        public static readonly RoutedCommand ZoomInCommand = new RoutedUICommand(
            "Zoom In",
            "ZoomInCommand",
            typeof(WPFCommands),
            new InputGestureCollection(
                new KeyGesture[] { new KeyGesture(Key.OemPlus, ModifierKeys.Control) }
            )
        );

        public static readonly RoutedCommand ZoomOutCommand = new RoutedUICommand(
            "Zoom Out",
            "ZoomOutCommand",
            typeof(WPFCommands),
            new InputGestureCollection(
                new KeyGesture[] { new KeyGesture(Key.OemMinus, ModifierKeys.Control) }
            )
        );

        public static readonly RoutedCommand ZoomToFitCommand = new RoutedUICommand(
            "Fit to Window",
            "ZoomToFitCommand",
            typeof(WPFCommands),
            new InputGestureCollection(
                new KeyGesture[] { new KeyGesture(Key.NumPad0, ModifierKeys.Control) }
            )
        );
    }
}
