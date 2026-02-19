using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;

using System.Windows.Input;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using ForeSite.Designer.Dimensioning;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using ForeSite.Presentation.Controls.AssistantOptions;
using ForeSite.Designer.BuildingValidation;


namespace ForeSite.Designer.Tools
{
    public class EqualiseBayTool : Tool
    {
        #region constructors

        public EqualiseBayTool()
            : base()
        {
            _icon = App.Current.Resources["icon_toolbox_building_equalizebaystool"] as DrawingImage;
        }

        #endregion



        #region Properties


        public override string Label
        {
            get { return "Equalise unlocked bays"; }
        }

        public override string Description
        {
            get { return "Equalise all of the unlocked bays in the building to the same length."; }
        }

        #endregion



        #region Event handling

        public override void OnDimensionsBuilding(BuildingModel.Component component, DimensionBuildEventArgs e)
        {
            //Do nothing
        }

        public override void OnDrawingBuild(DrawingController controller, DrawingCanvas canvas)
        {
            //Do nothing    
        }

        public override void OnDrawingElementAdd(DrawingElement element, DrawingCanvas canvas, DrawingController controller, ref bool cancelAdd)
        {
            //Do nothing  
        }

        public override void OnOperationCancelled(DrawingCanvas canvas, DrawingController controller)
        {
            // Do Nothing
        }

        public override void OnGotFocus(RoutedEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            // Do Nothing
        }

        public override void OnKeyDown(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            // Do Nothing
        }

        public override void OnKeyUp(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            // Do nothing
        }

        public override void OnLostFocus(RoutedEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            // Do Nothing
        }

        public override void OnMouseEnter(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            // Do Nothing
        }

        public override void OnMouseLeave(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            // Do Nothing
        }

        public override void OnMouseMove(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            // Do Nothing
        }

        public override void OnMouseDown(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            
        }

        public override void OnMouseUp(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            
        }

        public override void OnToolActivated()
        {     
            //PlanDrawingController planDrawingController = null;
            //foreach (DrawingController dc in DrawingControllers)
            //{
            //    if (dc is PlanDrawingController)
            //    {
            //        planDrawingController = dc as PlanDrawingController;
            //        break;
            //    }
            //}

            Building bld = this.Environment.Building;
            if (bld == null)
                throw new Exception("Equalise Bay Tool: can not get valid refefence to Building!");

            var formatter = bld.Formatter;
            if (formatter == null)
                throw new Exception("Equalise Bay Tool: can not get valid refefence to Building's Formatter!");

            formatter.EqualizeBays(bld);

            OnToolFinished();          
        }


        public override void OnToolDeactivated()
        {
            RaiseAssistantContentSet(null);
            RaiseToolFinished(new ToolFinishedArgs(null, null, ToolTerminatingMode.Deactivated));
        }

        public override void OnToolFinished()
        {
            RaiseToolFinished(new ToolFinishedArgs(null, null, ToolTerminatingMode.Finished));
        }

        #endregion

    }
}
