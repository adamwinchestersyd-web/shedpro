using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;
using Window = ForeSite.Designer.BuildingModel.Window;

namespace ForeSite.Designer.Dimensioning
{
    public enum FramingDiagramLinearRunDimensionType : int
    {
        UNKNOWN = 0,
        FirstRun = 1,
        IntermediateRun = 2,
        LastRun = 3
    }


    /// <summary>
    /// Dimensioner that Labels Wall Sheets
    /// </summary>
    public abstract class FramingDiagramDimensioner : Dimensioner
    {
        private DrawingController _drawingController;


        /// <summary>
        /// 
        /// </summary>

        protected FramingDiagramDimensioner(DrawingController drawingController)
            : base()
        {
            this.DrawingController = drawingController;

            this.LinearRunsOffsetsTierWeight = 6010;
            this.LinearRunsCenterOffsetsTierWeight = 6000;

            this.LinearRunLengthsTierWeightBase = 7000;
            this.LinearRunLengthsTierWeightIncrement = 10;

            this.UprightPositionsTierWeight = 6000;

            this.LinearRunsLengthsTierAlignment = DrawingAxisDirection.Top;
            this.UprightPositionsTierAlignment = DrawingAxisDirection.Bottom;
        }




        #region Public Properties

        public DrawingAxisDirection UprightPositionsTierAlignment { get; set; }

        public int UprightPositionsTierWeight { get; set; }



        public DrawingAxisDirection LinearRunsLengthsTierAlignment { get; set; }

        public int LinearRunLengthsTierWeightBase { get; set; }

        public int LinearRunLengthsTierWeightIncrement { get; set; }


        public int LinearRunsOffsetsTierWeight { get; set; }
        public int LinearRunsCenterOffsetsTierWeight { get; set; }


        public DrawingController DrawingController
        {
            get { return this._drawingController; }
            private set
            {
                this.OnDrawingControllerSetting(value);

                this._drawingController = value;

                this.OnDrawingControllerSet(this._drawingController);
            }
        }

        #endregion // Public Properties





        #region Overridable Common Methods

        public virtual string[] LinearRunOffsetDimensionTierNames
        {
            get { return new string[] { this.LinearRunsOffsetsTierName, this.LinearRunsCenterOffsetsTierName }; }
        }

        public virtual string GetLinearRunLengthsDimensionTierName(int runIndex)
        {
            return String.Concat(this.LinearRunsLengthsTierNameBase, runIndex.ToString(CultureInfo.InvariantCulture));
        }

        protected virtual void OnDrawingControllerSetting(DrawingController drawingController)
        {
            if (drawingController == null)
                throw new ArgumentNullException("drawingController", "FramingDiagramDimensioner.DrawingController cannot be null");
        }

        protected virtual void OnDrawingControllerSet(DrawingController drawingController)
        {
            // Default Implementation: Nothing to do
        }

        protected virtual void DoInitializeTiers(DimensionBuildEventArgs e)
        {
            var dimensions = e.DimensionSet;

            dimensions.AddTier(this.LinearRunsOffsetsTierName, this.LinearRunsOffsetsAxis, this.LinearRunsOffsetsTierWeight, DrawingAxisDirection.Left, e.DrawingController.DrawingViewDirection);
            dimensions.AddTier(this.LinearRunsCenterOffsetsTierName, this.LinearRunsOffsetsAxis, this.LinearRunsCenterOffsetsTierWeight, DrawingAxisDirection.Left, e.DrawingController.DrawingViewDirection);

            dimensions.AddTier(this.UprightPositionsTierName, this.LinearRunsLengthsAxis, this.UprightPositionsTierWeight, this.UprightPositionsTierAlignment, e.DrawingController.DrawingViewDirection);


            IList<LinearRunComponent> linearRuns = this.DoGetLinearRuns();
            if (linearRuns != null && linearRuns.Count > 0)
            {
                // TOP Aligned Run Tiers
                for (int i = 0; i < linearRuns.Count; i++)
                {
                    string tierName = this.GetLinearRunLengthsDimensionTierName(i);

                    // Top aligned tiers (in order of top to bottom numbering)
                    int tierWeight = this.LinearRunLengthsTierWeightBase + (i * this.LinearRunLengthsTierWeightIncrement);

                    // Bottom aligned tiers
                    //int tierWeight = C_TIERWEIGHT_LinearRunLengths + ((linearRuns.Count - i - 1) * C_TIERWEIGHTINCREMENT_LinearRunLengths);

                    dimensions.AddTier(tierName, this.LinearRunsLengthsAxis, tierWeight, this.LinearRunsLengthsTierAlignment, e.DrawingController.DrawingViewDirection);
                }
            }
        }

        #endregion // Overridable Common Methods






        #region FramingDiagramDimensioner Implementation - Required Overrides

        public abstract bool IsRenderable { get; }

        public abstract string UprightPositionsTierName { get; }

        public abstract string LinearRunsOffsetsTierName { get; }
        public abstract string LinearRunsCenterOffsetsTierName { get; }

        public abstract string LinearRunsLengthsTierNameBase { get; }
        

        public abstract ModelAxis LinearRunsOffsetsAxis { get;}
        public abstract ModelAxis LinearRunsLengthsAxis { get; }

        protected abstract Component DoGetLinearRunLengthDimensionComponent(LinearRunComponent linearRun, int runIdx);

        protected abstract double DoGetDiagramPlaneDepthCoordinate(DimensionBuildEventArgs e);

        protected abstract ModelPoint DoGetLinearRunOffsetLabelOrigin(DimensionBuildEventArgs e, LinearRunComponent run, ModelPoint labelsOrigin);


        protected abstract ModelPoint DoGetLinearRunOffsetLabelsOriginCoordinate(DimensionBuildEventArgs e);

        protected abstract DimensionBase DoGetLinearRunOffsetDimensionInstance(LinearRunComponent run, string dimensionTierName, DimensionBuildEventArgs e, FramingDiagramLinearRunDimensionType dimensionType);


        protected abstract IList<LinearRunComponent> DoGetLinearRuns();

        protected abstract Component[] DoGetUprightComponents();

        /// <summary>
        /// Allows customisation of the type of bounds used for dimensioning the upright components
        /// </summary>
        /// <returns></returns>
        protected virtual ComponentBoundsType DoGetUprightComponentsBoundsType()
        {
            // DEFAULT: Use overall bounds
            return ComponentBoundsType.OverallBounds;
        }

        protected virtual ModelSpan[] DoGetUprightPositionsSpans(Component[] uprightComponents)
        {
            ModelAxisDirection lowerDirection = this.LinearRunsLengthsAxis.GetDirection(ModelAxisIncrement.Down);
            ModelAxisDirection upperDirection = this.LinearRunsLengthsAxis.GetDirection(ModelAxisIncrement.Up);

            ComponentBoundsType boundsType = this.DoGetUprightComponentsBoundsType();


            ModelSpan[] result = new ModelSpan[uprightComponents.Length];
            for (int index = 0; index < uprightComponents.Length; index++)
            {
                Component support = uprightComponents[index];
                result[index] = new ModelSpan(
                    this.LinearRunsLengthsAxis,
                    support.GetBoundingCoordinate(lowerDirection, boundsType),
                    support.GetBoundingCoordinate(upperDirection, boundsType)
                );
            }

            return result;
        }

        protected abstract ModelSpan DoGetUprightPositionsRange();

        #endregion // FramingDiagramDimensioner Implementation - Required Overrides





        #region FramingDiagramDimensioner Implementation - Optional Overrides

        protected string DoGetLinearRunLengthDimensionId(LinearRunComponent linearRun, int runIdx)
        {
            string runId = linearRun.GetRunId(runIdx, includeLineLabel: true, includePrefix: false);
            return String.Concat("Run_", runId);
        }

        protected virtual DrawingLayer DoGetLinearRunLengthDimensionLayer(LinearRunComponent linearRun, int runIdx)
        {
            return this.DrawingController.DrawingLayers.CurrentLayer;
        }

        protected virtual DrawingLayer DoGetLinearRunOffsetDimensionLayer(LinearRunComponent run, string dimensionTierName, DimensionBuildEventArgs e, FramingDiagramLinearRunDimensionType dimensionType)
        {
            return e.DrawingController.DrawingLayers.CurrentLayer;
        }

        protected virtual DrawingLayer DoGetLinearRunOffsetLabelLayer(LinearRunComponent run, DimensionBuildEventArgs e)
        {
            return e.DrawingController.DrawingLayers.CurrentLayer;
        }

        protected virtual DrawingLayer DoGetUprightComponentsDimensionLayer(Component support, DimensionBuildEventArgs e)
        {
            return e.DrawingController.DrawingLayers.CurrentLayer;
        }


        #endregion // FramingDiagramDimensioner Implementation - Optional Overrides




        public void AppendFramingDimensions(DimensionBuildEventArgs e)
        {
            if (e.Pass != DimensionBuildPass.Building)
                return;

            if (!this.IsRenderable)
                return;

            if (e.DrawingController != this.DrawingController)
            {
                throw new InvalidOperationException("Cannot call FramingDiagramDimensioner from a DrawingController other than the one it was instantiated with");
            }

            ModelPoint labelsOrigin = DoGetLinearRunOffsetLabelsOriginCoordinate(e);

            IList<LinearRunComponent> linearRuns = this.DoGetLinearRuns();

            FramingDiagramLinearRunDimensionType dimensionType = FramingDiagramLinearRunDimensionType.FirstRun;
            LinearRunComponent previousLinearRun = null;

            if (linearRuns != null)
            {
                foreach (LinearRunComponent linearRun in linearRuns)
                {
                    var label = new Label
                    {
                        BorderThickness = new Thickness(0, 1, 0, 0),
                        BorderBrush = System.Windows.Media.Brushes.Black,
                        Padding = new Thickness(3),
                        ModelOrigin = this.DoGetLinearRunOffsetLabelOrigin(e, linearRun, labelsOrigin),
                        XOffset = -80.0,
                        Text = linearRun.GetLineLabel(includePrefix: true),
                        DrawingLayer = this.DoGetLinearRunOffsetLabelLayer(linearRun, e),
                        Alignment = DrawingViewAlignment.Top | DrawingViewAlignment.Right
                    };
                    e.DimensionSet.AddAnnotation(label);


                    foreach (string tierName in this.LinearRunOffsetDimensionTierNames)
                    {
                        DimensionBase dimension = this.DoGetLinearRunOffsetDimensionInstance(linearRun, tierName, e, dimensionType);

                        e.DimensionSet.AddDimension(
                            dimension: dimension,
                            dimensionTierName: tierName,
                            layer: this.DoGetLinearRunOffsetDimensionLayer(linearRun, tierName, e, dimensionType),
                            autoCreateAdditionalTiers: false
                        );
                    }

                    dimensionType = FramingDiagramLinearRunDimensionType.IntermediateRun;
                    previousLinearRun = linearRun;
                }
            }


            if (previousLinearRun != null)
            {
                dimensionType = FramingDiagramLinearRunDimensionType.LastRun;
                foreach (string tierName in this.LinearRunOffsetDimensionTierNames)
                {
                    DimensionBase dimension = this.DoGetLinearRunOffsetDimensionInstance(previousLinearRun, tierName, e, dimensionType);

                    e.DimensionSet.AddDimension(
                        dimension: dimension,
                        dimensionTierName: tierName,
                        layer: this.DoGetLinearRunOffsetDimensionLayer(previousLinearRun, tierName, e, dimensionType),
                        autoCreateAdditionalTiers: false
                        );
                }
            }



            // Dimension Vertical Framing
            ModelSpan supportsOverallRange = this.DoGetUprightPositionsRange();
            double end1Coord = supportsOverallRange.Min;

            Component[] supportComponents = this.DoGetUprightComponents();
            ModelSpan[] supportRanges = this.DoGetUprightPositionsSpans(supportComponents);
            

            //ModelAxisDirection lowerDirection = this.LinearRunsLengthsAxis.GetDirection(ModelAxisIncrement.Down);
            //ModelAxisDirection upperDirection = this.LinearRunsLengthsAxis.GetDirection(ModelAxisIncrement.Up);

            if (supportRanges != null && supportRanges.Length > 0 && supportComponents != null && supportComponents.Length > 0)
            {
                for (int index = 0; index <= supportRanges.Length; index++)
                {
                    bool isPastEnd = (index >= supportRanges.Length);
                    Component supportComponent = (!isPastEnd) ? supportComponents[index] : supportComponents[index - 1];
                    ModelSpan supportRange = (!isPastEnd) ? supportRanges[index] : supportRanges[index - 1];
                    if (supportComponent == null)
                        continue;

                    double end2Coord = isPastEnd
                        ? supportsOverallRange.Max
                        : supportRange.Min;

                    if (double.IsNaN(end1Coord) || double.IsNaN(end2Coord))
                        continue;

                    // Support Offset Dimension
                    string dimensionName = (isPastEnd) ? "UpperOffset{0}" : "LowerOffset{0}";
                    dimensionName = String.Format(dimensionName, index);
                    var dimension = new Dimension(end1Coord, end2Coord, this.LinearRunsLengthsAxis, dimensionName, supportComponent)
                    {
                        IsInteractive = true,
                        DrawingRegions = DimensionRegion.DimensionText | DimensionRegion.DimensionBody
                    };

                    if (dimension.Length > 5.0)
                    {
                        e.DimensionSet.AddDimension(
                            dimension: dimension,
                            dimensionTierName: this.UprightPositionsTierName,
                            layer: this.DoGetUprightComponentsDimensionLayer(supportComponent, e),
                            autoCreateAdditionalTiers: false
                        );
                    }


                    end1Coord = supportRange.Max;


                    // Support Size Dimension
                    if (!isPastEnd)
                    {
                        // end2Coord is now current support lower bound, and 
                        // end1coord has already been initialised for next 
                        // iteration with upper bound of current support
                        dimension = new Dimension(end2Coord, end1Coord, this.LinearRunsLengthsAxis, String.Format("SupportSize{0}", index), supportComponent)
                        {
                            IsInteractive = true,
                            DrawingRegions = DimensionRegion.DimensionText | DimensionRegion.DimensionBody
                        };

                        if (dimension.Length > 5.0)
                        {
                            e.DimensionSet.AddDimension(
                                dimension: dimension,
                                dimensionTierName: this.UprightPositionsTierName,
                                layer: this.DoGetUprightComponentsDimensionLayer(supportComponent, e),
                                autoCreateAdditionalTiers: false
                                );
                        }
                    }
                }
            }
            
        
        // STEP 3: Dimension Run Lengths
            if (linearRuns != null)
            {
                // Collapse like linear-runs into single tiers
                List<List<LinearRunComponent>> linearRunGroups = new List<List<LinearRunComponent>>(linearRuns.Count);

                List<LinearRunComponent> currentGroup = null;
                    string previousKey = "";
                    for (int linearRunIdx = 0; linearRunIdx < linearRuns.Count; linearRunIdx++)
                    {
                        LinearRunComponent currentRow = linearRuns[linearRunIdx];
                        string currentKey = currentRow.GetRunsKey();

                        if (currentGroup != null && string.Equals(previousKey, currentKey))
                        {
                            currentGroup.Add(currentRow);
                        } 
                        else
                        {
                            currentGroup = new List<LinearRunComponent>() { currentRow };
                            linearRunGroups.Add(currentGroup);
                            previousKey = currentKey;
                        }
                    }

                // Iterate over groups, creating tiers as we go
                    for (int groupIdx = 0; groupIdx < linearRunGroups.Count; groupIdx++ )
                    {
                        currentGroup = linearRunGroups[groupIdx];
                        LinearRunComponent prototypeRow = currentGroup[0];

                        for (int runIdx = 0; runIdx < prototypeRow.Runs.Count; runIdx++)
                        {
                            ModelSpan runCoordinates = prototypeRow.GetRunCoordinates(runIdx, 1.0);
                            if (runCoordinates.IsEmpty)
                                continue;


                            StringBuilder label = new StringBuilder(prototypeRow.GetRunId(runIdx, includeLineLabel: true, includePrefix: true));
                            for (int i = 1; i < currentGroup.Count; i++)
                            {
                                label.Append(",");
                                // return String.Concat(this.GetRunId(runIdx, includeLineLabel, includePrefix), ": ", this.GetRunLengthFormatted(runIdx, includeUnits));
                                label.Append(currentGroup[i].GetRunId(runIdx, includeLineLabel: true, includePrefix: false));
                            }

                            label.Append(": ");
                            label.Append(prototypeRow.GetRunLengthFormatted(runIdx, includeUnits: false));


                            LabelDimension dimension = new LabelDimension(
                                end1Coord: runCoordinates.Min, 
                                end2Coord: runCoordinates.Max, 
                                direction: prototypeRow.RunsAxis, 
                                name: this.DoGetLinearRunLengthDimensionId(prototypeRow, runIdx), 
                                component: this.DoGetLinearRunLengthDimensionComponent(prototypeRow, runIdx), 
                                text: label.ToString()
                                )
                            {
                                IsInteractive = true,
                                DrawingRegions = DimensionRegion.DimensionText | DimensionRegion.DimensionBody,
                                InteractiveRegions = DimensionRegion.ALL
                            };

                            e.DimensionSet.AddDimension(
                                dimension: dimension,
                                dimensionTierName: GetLinearRunLengthsDimensionTierName(groupIdx),
                                layer: this.DoGetLinearRunLengthDimensionLayer(prototypeRow, runIdx),
                                autoCreateAdditionalTiers: true
                            );

                        }
                    }
            }

        }


        #region Dimensioner Overrides

        public override void DimensionGrid(Grid target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionGridline(Gridline target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionBuilding(Building target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionBarnAwning(BarnAwning target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionStandardAwning(StandardAwning target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionPortalFrame(PortalFrame target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionAwningFrame(AwningFrame target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionColumn(Column target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionRakingBeam(RakingBeam target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionMullion(Mullion target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionEndWall(EndWall target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionSideWall(SideWall target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionOpening(Opening target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionOpeningClearOpening(ClearOpening target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionOpeningPADoor(PADoor target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionOpeningRAD(RAD target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionOpeningWindow(Window Target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionFloorSection(FloorSection Target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        #endregion // Dimensioner Overrides

    }
}


#region DISCARDS (Alternative Run Dimensioning)

            // Dimension Girt Lengths
            // OPTION 1: Single Label Dimension per equivalent Stack
            //List<LinearRunInfo>[] girtRuns = LinearRunComponent.GetParallelRunsByOrder(girtsCollection.GetValuesAs<Girt>());
            //foreach (List<LinearRunInfo> parallelRuns in girtRuns)
            //{
            //    if (parallelRuns.Count < 1)
            //        continue;

            //    ModelSpan coordinates = parallelRuns[0].RunCoordinates;
            //    LinearRunComponent girt = parallelRuns[0].Component;

            //    StringBuilder label = new StringBuilder();
            //    for (int index = parallelRuns.Count - 1; index >= 0; index--)
            //    {
            //        var runInfo = parallelRuns[index];
            //        label.AppendLine(runInfo.RunDetailsFormatted);
            //    }


            //    var dimension = new LabelDimension(coordinates.Min, coordinates.Max, girt.RunsAxis,
            //                                       String.Format("Girts_{0}-{1}_Lengths", coordinates.Min,
            //                                                     coordinates.Max), target, label.ToString());

            //    dimension.IsInteractive = true;
            //    dimension.DrawingRegions = DimensionRegion.DimensionText | DimensionRegion.DimensionBody | DimensionRegion.DimensionDragHandleEnd1 | DimensionRegion.DimensionDragHandleEnd2;
            //    dimension.InteractiveRegions = DimensionRegion.ALL;

            //    e.DimensionSet.AddDimension(
            //        dimension: dimension,
            //        dimensionTierName: C_TIERNAME_GirtLengths,
            //        layer: layer,
            //        autoCreateAdditionalTiers: true
            //    );
            //}

            // OPTION 2: Single Tier per Girt Run
                //if (linearRuns != null)
                //{
                //    for (int linearRunIdx = 0; linearRunIdx < linearRuns.Count; linearRunIdx++)
                //    {
                //        LinearRunComponent linearRun = linearRuns[linearRunIdx];
                //        for (int runIdx = 0; runIdx < linearRun.Runs.Count; runIdx++)
                //        {
                //            ModelSpan runCoordinates = linearRun.GetRunCoordinates(runIdx, 1.0);
                //            if (runCoordinates.IsEmpty)
                //                continue;

                //            LabelDimension dimension = new LabelDimension(
                //                runCoordinates.Min,
                //                runCoordinates.Max,
                //                linearRun.RunsAxis,
                //                this.DoGetLinearRunLengthDimensionId(linearRun, runIdx),
                //                this.DoGetLinearRunLengthDimensionComponent(linearRun, runIdx),
                //                linearRun.GetRunDetailsFormatted(runIdx, includeLineLabel: true, includePrefix: true,
                //                                            includeUnits: false)
                //                )
                //            {
                //                IsInteractive = true,
                //                DrawingRegions =
                //                    DimensionRegion.DimensionText | DimensionRegion.DimensionBody,
                //                InteractiveRegions = DimensionRegion.ALL
                //            };


                //            e.DimensionSet.AddDimension(
                //                dimension: dimension,
                //                dimensionTierName: GetLinearRunLengthsDimensionTierName(linearRunIdx),
                //                layer: this.DoGetLinearRunLengthDimensionLayer(linearRun, runIdx),
                //                autoCreateAdditionalTiers: true
                //            );
                //        }
                //    }
                //}

#endregion // DISCARDS
