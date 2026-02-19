using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;

namespace ForeSite.Designer.Dimensioning
{
    public abstract class Dimensioner
    {

        public virtual void OnDimensionsBuilding(DimensionedComponent component, DimensionBuildEventArgs e)
        {
            e.Dimensioners.Add(this);
            this.DimensionComponent(component, e);
        }


        public virtual void OnDimensionsBuilt(DimensionedComponent component, DimensionBuildEventArgs e)
        {
            if (e.Pass != DimensionBuildPass.Built)
                throw new InvalidOperationException("OnDimensionsBuilt called before DimensionBuildEventArgs set to Built!");

            this.DimensionComponent(component, e);
        }


        /// <summary>
        /// Performs dimensioning of the specified component and all children. 
        /// 
        /// Usually this is called on the top level Building object. Derived classes may override this 
        /// method to perform their own initialisation of dimension tiers etc.
        /// </summary>
        /// <param name="component"></param>
        /// <param name="dimensions"></param>
        protected virtual void DimensionComponent(DimensionedComponent component, DimensionBuildEventArgs e)
        {
            DimensionComponentAndChildren(component, e, 0);
        }

        protected void DimensionComponentAndChildren(Component component, DimensionBuildEventArgs e, int recurseCount)
        {
            if (component == null)
                return;

            if (component.Building == null)
                return;

            if (recurseCount > 255)
                throw new Exception("Internal Error. Recursed too many times while generating dimensions");

            var dimensionedComponent = component as DimensionedComponent;
            if (dimensionedComponent != null)
                (dimensionedComponent).AppendDimensions(this, e);

            for (int i = 0; i < component.GetChildCount(); i++)
            {
                DimensionComponentAndChildren(component.GetChild(i), e, recurseCount + 1);
            }
        }


        public abstract void DimensionBuilding(Building target, DimensionBuildEventArgs e);

        public abstract void DimensionBarnAwning(BarnAwning target, DimensionBuildEventArgs e);
        public abstract void DimensionStandardAwning(StandardAwning target, DimensionBuildEventArgs e);

        public abstract void DimensionPortalFrame(PortalFrame target, DimensionBuildEventArgs e);
        public abstract void DimensionAwningFrame(AwningFrame target, DimensionBuildEventArgs e);

        public abstract void DimensionColumn(Column target, DimensionBuildEventArgs e);
        public abstract void DimensionRakingBeam(RakingBeam target, DimensionBuildEventArgs e);
        public abstract void DimensionMullion(Mullion target, DimensionBuildEventArgs e);

        public abstract void DimensionEndWall(EndWall target, DimensionBuildEventArgs e);
        public abstract void DimensionSideWall(SideWall target, DimensionBuildEventArgs e);

        public abstract void DimensionOpening(Opening target, DimensionBuildEventArgs e);
        public abstract void DimensionOpeningWindow(Window target, DimensionBuildEventArgs e);
        public abstract void DimensionOpeningRAD(RAD target, DimensionBuildEventArgs e);
        public abstract void DimensionOpeningPADoor(PADoor target, DimensionBuildEventArgs e);
        public abstract void DimensionOpeningClearOpening(ClearOpening target, DimensionBuildEventArgs e);

        public abstract void DimensionFloorSection(FloorSection target, DimensionBuildEventArgs e);

        public abstract void DimensionGrid(Grid target, DimensionBuildEventArgs e);

        public abstract void DimensionGridline(Gridline target, DimensionBuildEventArgs e);

    }
}