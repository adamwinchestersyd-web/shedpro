using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Shapes;

namespace Resolv.WPF
{
    public class Screen
    {
        #region Public Static Members

        public static IEnumerable<Screen> AllScreens()
        {
            foreach (var winFormsScreen in System.Windows.Forms.Screen.AllScreens)
            {
                yield return new Screen(winFormsScreen);
            }
        }

        public static Screen FromWindow(Window window)
        {
            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(window);
            var winFormsScreen = System.Windows.Forms.Screen.FromHandle(windowInteropHelper.Handle);
            Screen result = new Screen(winFormsScreen);
            return result;
        }

        public static Screen FromPoint(Point point)
        {
            int x = (int)Math.Round(point.X);
            int y = (int)Math.Round(point.Y);

            // are x,y device-independent-pixels ??
            System.Drawing.Point drawingPoint = new System.Drawing.Point(x, y);
            var screen = System.Windows.Forms.Screen.FromPoint(drawingPoint);
            Screen wpfScreen = new Screen(screen);

            return wpfScreen;
        }

        public static Screen PrimaryScreen
        {
            get { return new Screen(System.Windows.Forms.Screen.PrimaryScreen); }
        }

        #endregion // Public Static Members

        #region Instance Members

        #region Fields
        private readonly System.Windows.Forms.Screen _screen;
        #endregion // Fields


        #region Constructors (Private)
        private Screen(System.Windows.Forms.Screen screen)
        {
            this._screen = screen;
        }

        #endregion // Constructors (Private)


        #region Public Properties

        public Rect DeviceBounds
        {
            get { return GetRect(this._screen.Bounds); }
        }

        public Rect WorkingArea
        {
            get { return GetRect(this._screen.WorkingArea); }
        }

        public bool IsPrimary
        {
            get { return this._screen.Primary; }
        }

        public string DeviceName
        {
            get { return this._screen.DeviceName; }
        }

        #endregion // Public Properties

        #endregion // Instance Members


        #region Private Static Helper Methods

        private static Rect GetRect(System.Drawing.Rectangle value)
        {
            // should x, y, width, height be device-independent-pixels ??
            return new Rect
            {
                X = value.X,
                Y = value.Y,
                Width = value.Width,
                Height = value.Height
            };
        }

        #endregion // Private Static Helper Methods


    }
}
