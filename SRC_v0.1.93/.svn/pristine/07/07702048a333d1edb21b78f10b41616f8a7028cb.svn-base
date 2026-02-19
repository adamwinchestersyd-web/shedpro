using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using ForeSite.Designer;
using ForeSite.Designer.Drawing;


namespace ForeSite.Presentation.DocumentControls
{
    public class ElevationViewControlCenterButton : Button
    {
        //YingZ: Button with customised mouse handling to accomondate both the click/release and click/drag style
        //navigation for Elevation view direction pop up.
        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            this.Focus();
            base.OnClick();
        }
    }

    //YingZ: consider re-naming these
    public delegate void ElevationViewDirectionButtonEventHandler(Object sender, RoutedEventArgs e);

    public partial class ElevationViewDirectionControl : UserControl
    {
        #region Events

        public event ElevationViewDirectionButtonEventHandler ElevationViewDirectionButtonEvent;

        protected void OnDirectionButtonEvent(RoutedEventArgs e)
        {
            if (ElevationViewDirectionButtonEvent != null)
                ElevationViewDirectionButtonEvent(this, e);
        }

        #endregion

        #region Constructors

        public ElevationViewDirectionControl()
        {
            InitializeComponent();
        }

        #endregion Constructors

        private void OnCenterButtonPreviewMouseLeftDown(object sender, MouseButtonEventArgs e)
        {
            popup.IsOpen = true;
            e.Handled = true;
        }

        private void OnCenterButtonClick(object sender, RoutedEventArgs e)
        {
            popup.IsOpen = true;
            e.Handled = true;
        }

        private void OnDummyHelperButtonClick(object sender, RoutedEventArgs e)
        {
            popup.IsOpen = false;
            e.Handled = true;
        }

        private void OnDirectionButtonClick(object sender, RoutedEventArgs e)
        {
            OnDirectionButtonEvent(e);
            popup.IsOpen = false;
            e.Handled = true;
        }

        private void OnDirectionButtonMouseLeftUp(object sender, MouseButtonEventArgs e)
        {
            RoutedEventArgs args = new RoutedEventArgs(Button.MouseLeftButtonUpEvent, sender);
            OnDirectionButtonEvent(args);
            popup.IsOpen = false;
            e.Handled = true;
        }

        public void UpdateElevationViewDirection(object sender, ViewDirectionChangedArgs e)
        {
            RotateTransform centerBtnRt = null;
            Image centerBtnImg = btElevationViewCenter.Content as Image;
            if (centerBtnImg != null) centerBtnRt = centerBtnImg.RenderTransform as RotateTransform;

            RotateTransform dummyBtnRt = null;
            Image dummyBtnImg = btDummyHelperButton.Content as Image;
            if (dummyBtnImg != null) dummyBtnRt = dummyBtnImg.RenderTransform as RotateTransform;

            switch (e.Direction)
            {
                case ModelAxisDirection.Front:
                    if (centerBtnRt != null) centerBtnRt.Angle = 0;
                    if (dummyBtnRt != null) dummyBtnRt.Angle = 0;
                    lblElevationViewDirection.Text = "Front";
                    break;

                case ModelAxisDirection.Rear:
                    if (centerBtnRt != null) centerBtnRt.Angle = 180;
                    if (dummyBtnRt != null) dummyBtnRt.Angle = 180;
                    lblElevationViewDirection.Text = "Rear";
                    break;

                case ModelAxisDirection.Left:
                    if (centerBtnRt != null) centerBtnRt.Angle = 90;
                    if (dummyBtnRt != null) dummyBtnRt.Angle = 90;
                    lblElevationViewDirection.Text = "Left";
                    break;

                case ModelAxisDirection.Right:
                    if (centerBtnRt != null) centerBtnRt.Angle = 270;
                    if (dummyBtnRt != null) dummyBtnRt.Angle = 270;
                    lblElevationViewDirection.Text = "Right";
                    break;

                default:
                    throw new NotImplementedException();
            }
            e.Handled = true;
        }
        
    }
}
       