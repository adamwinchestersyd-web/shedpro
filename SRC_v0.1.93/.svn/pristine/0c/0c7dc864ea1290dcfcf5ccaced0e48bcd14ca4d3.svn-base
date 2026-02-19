using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;

using ForeSite.Designer.Tools;

namespace ForeSite.Designer.Drawing
{
    /// <summary>
    /// Interface for handling mouse / keyboard interaction. This interface is designed to be implemented by a DrawingElement
    /// </summary>
    public interface IInterativeElement
    {
        Cursor GetCursor(Point mousePosition, Tool tool);

        void OnMouseDown(MouseButtonEventArgs e, Tool tool, ref bool handled);
        void OnMouseMove(MouseEventArgs e, Tool tool, ref bool handled);
        void OnMouseUp(MouseButtonEventArgs e, Tool tool, ref bool handled);


        void OnMouseLeave(MouseEventArgs e, Tool tool, ref bool handled);
        void OnMouseEnter(MouseEventArgs e, Tool tool, ref bool handled);

        void OnKeyDown(KeyEventArgs e, Tool tool, ref bool handled);
        void OnKeyUp(KeyEventArgs e, Tool tool, ref bool handled);

        void OnGotFocus(Tool tool);
        void OnLostFocus(Tool tool);
    }
}
