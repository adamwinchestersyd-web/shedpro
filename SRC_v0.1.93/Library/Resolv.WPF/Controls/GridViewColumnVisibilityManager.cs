using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Itenso.Windows.Controls.ListViewLayout;
using Resolv.Extensions.System;

namespace Resolv.WPF.Controls
{
    public class GridViewColumnVisibilityManager
    {
        // See http://stackoverflow.com/questions/729866/wpf-how-to-hide-gridviewcolumn-using-xaml

        public static readonly DependencyProperty IsVisibleProperty =
            DependencyProperty.RegisterAttached("IsVisible", typeof(bool), typeof(GridViewColumnVisibilityManager), new UIPropertyMetadata(true, OnIsVisibleChanged));

        public static readonly DependencyProperty OriginalColumnWidthProperty =
            DependencyProperty.RegisterAttached("OriginalColumnWidth", typeof(double), typeof(GridViewColumnVisibilityManager), new PropertyMetadata(double.NaN));




        public static bool GetIsVisible(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsVisibleProperty);
        }

        public static void SetIsVisible(DependencyObject obj, bool value)
        {
            obj.SetValue(IsVisibleProperty, value);
        }


        public static double GetOriginalColumnWidth(DependencyObject obj)
        {
            return (double)obj.GetValue(OriginalColumnWidthProperty);
        }
        public static void SetOriginalColumnWidth(DependencyObject obj, double value)
        {
            obj.SetValue(OriginalColumnWidthProperty, value);
        }




        private static void OnIsVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            GridViewColumn gc = d as GridViewColumn;
            if (gc == null)
                return;


            // Ensure that ListViewLayoutManager is active
            bool useLayoutManager = false;
            ListView parent = gc.TryFindLogicalParentByAllRoutes<ListView>();
            if (parent != null)
            {
                if (!Converters.ToBool(parent.GetValue(ListViewLayoutManager.EnabledProperty), false, false))
                {
                    parent.SetValue(ListViewLayoutManager.EnabledProperty, true);
                }
                useLayoutManager = true;
            }


            if (!GetIsVisible(gc))
            {
                // TODO: Use Itenso.ListViewLayoutManager to set fixed width column and prevent user resizing
                SetOriginalColumnWidth(gc, gc.Width);
                gc.Width = 0;

                if (useLayoutManager)
                {
                    gc.SetValue(RangeColumn.MaxWidthProperty, 0.0);
                }
            }
            else if (gc.Width == 0)
            {
                // We are setting Visible to TRUE *and* the column is currently "hidden"                    
                double originalWidth = GetOriginalColumnWidth(gc);
                gc.Width = (double.IsNaN(originalWidth)) ? 100.0 : originalWidth;

                if (useLayoutManager)
                {
                    gc.ClearValue(RangeColumn.MaxWidthProperty);
                }
            }
        }
    }
}
