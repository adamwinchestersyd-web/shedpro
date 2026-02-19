using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Floors;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.Openings;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingModel.CMFSchema;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Conditions;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;
using Resolv.Extensions.System.NumberSystems;

namespace ForeSite.Designer.MaterialList
{
    public sealed class StandardMaterialListGenerator2015 : MaterialListGenerator
    {
        internal const double C_RAD_HEADER_TOLERANCE_MM = 10.0;

        /// <summary>
        /// Specifies how much "shorter" to cut (vertical) support members than the required 
        /// size. This allows room for inacuracies in the constructed slab/footings
        /// </summary>
        internal const double C_SUPPORT_TOLERANCE_MM = 20.0;

        /// <summary>
        /// Specifies how mmuch shorter to cut regular framing members
        /// </summary>
        internal const double C_CUTTING_TOLERANCE_MM = 2.0;

        internal const double C_FLASHING_MIN_LENGTH_MM = 30.0;
        internal const double C_FLASHING_MAX_LENGTH_DEFAULT_MM = 8000.0;        // Use max length from linear metal profile instead of this constant

        internal const double C_HEADFLASHING_MIN_LENGTH = 1000.0;
        internal const double C_FLASHING_TOLERANCE_MM = 100.0;
        internal const double C_FLASHING_OVERLAP_MM = 100.0;

        //internal const double C_SHEETING_SCREWS_PER_SHEET_X_GIRT = 8;
        internal const double C_SHEETING_SCREWS_WASTAGEALLOWANCE = 0.1;


        private const int LATERAL_BRACE_SCREWCOUNT = 6;

        internal const int C_POPRIVET_COUNT_PER_JOIN = 10;



        /// <summary>
        /// Converts millimetre lengths into metre lengths ready for inclusion in a 
        /// parts list. Also subtracts 2mm per member to allow for cutting tolerances.
        /// </summary>
        /// <param name="lengthMillimeters"></param>
        /// <returns></returns>
        protected static double GetMemberLength(double lengthMillimeters, bool allowCuttingTolerance = true)
        {
            return (allowCuttingTolerance) 
                ? lengthMillimeters - C_CUTTING_TOLERANCE_MM
                : lengthMillimeters;
        }

        /// <summary>
        /// Converts millimetre lengths for columns (which attach to base plates) to lengths suitable 
        /// for parts list. Subtracts 20mm to allow for unevenness in slab/footings.
        /// </summary>
        /// <param name="lengthMillimeters"></param>
        /// <returns></returns>
        protected static double GetSupportMemberLength(double lengthMillimeters)
        {
            return (lengthMillimeters - C_SUPPORT_TOLERANCE_MM);
        }

        public StandardMaterialListGenerator2015(WindCode.WindCode windCode) 
            : base(windCode)
        {
        }


        protected override void DoFill(MaterialList result, BuildingModel.Building building)
        {
            // STEP 1: Add main building (overall/base labour + roof and all parts) + Portal Frames
                // 1a) Main Building
                this.DoAppendBuilding(result, building);

                // 1b) Portal Frames
                foreach (var frame in building.Frames.GetValuesAs<PortalFrame>())
                {
                    this.DoAppendPortalFrame(result, frame);
                }

                // 1c) Main Building Roof
                this.DoAppendBuildingRoof(result, building);

            // STEP 3: Add front awnings and awning frames in sequence
                foreach (var awning in building.Awnings.GetValuesAs<Awning>())
                {
                    this.DoAppendAwning(result, awning);
                }

            // STEP 4: Add walls and openings
                // 4a) Process continuous walls (WallSpans) and include all openings associated with each WallSpan
                    Dictionary<Guid, Wall> wallsProcessed = new Dictionary<Guid, Wall>(building.Walls.Count);
                    foreach (var wallSpan in building.WallSpans.GetValuesAs<WallSpan>())
                    {
                        this.DoAppendWallSpan(result, wallSpan);

                        // Add openings in wall span
                        foreach (var wall in wallSpan.Walls.GetValuesAs<Wall>())
                        {
                            DoAppendWallOpenings(result, wall);
                            wallsProcessed[wall.Id] = wall;
                        }
                    }

                // 4b) Add Wall openings for any walls missed in Step 4
                    foreach (var wall in building.Walls.GetValuesAs<Wall>())
                    {
                        if (!wallsProcessed.ContainsKey(wall.Id))
                        {
                            DoAppendWallOpenings(result, wall);
                            wallsProcessed.Add(wall.Id, wall);
                        }
                    }

            // STEP 5: Add wall corners
                foreach (var corner in building.WallCorners.GetValuesAs<WallCorner>())
                {
                    DoAppendWallCorner(result, corner);
                }

            // STEP 5: Add floor sections
                foreach (var floor in building.FloorSections.GetValuesAs<FloorSection>())
                {
                    this.DoAppendFloorSection(result, floor);
                }
        }



        private void DoAppendBuilding(MaterialList result, Building building)
        {
            // STEP 1: Eave Purlins
                // 1a) Front
                LinearRunComponent eavePurlin = building.FrontEavePurlin;
                for (int runIdx = 0; runIdx < eavePurlin.Runs.Count; runIdx++)
                {
                    result.AppendPartUsage(
                        building,
                        building.EavePurlinMaterial,
                        GetMemberLength(eavePurlin.Runs.GetValueAs<NumericRange>(runIdx).GetRange(0.5)),
                        String.Format("Main Building Front Eave Purlin {0}", eavePurlin.GetRunId(runIdx))
                    );
                }

                // 1b) Rear
                eavePurlin = building.RearEavePurlin;
                for (int runIdx = 0; runIdx < eavePurlin.Runs.Count; runIdx++)
                {
                    result.AppendPartUsage(
                        building, 
                        building.EavePurlinMaterial, 
                        GetMemberLength(eavePurlin.Runs.GetValueAs<NumericRange>(runIdx).GetRange(0.5)),
                        String.Format("Main Building Rear Eave Purlin {0}", eavePurlin.GetRunId(runIdx))
                    );
                }


            // STEP 2: Footings
                // Enumerate mullions and columns
                    // TODO: Merge footings where mullions are located near columns?
                    var footingPart = building.Environment.GetEntityAs<FloorPart>(FootingsFloorPart.PartId);

                    foreach (var support in building.FindComponents(maxChildDepth:-1, componentFilter:DoAppendBuilding_FilterComponentsForFootings))
                    {
                        var supportNative = support as IWallSupport;
                        if (supportNative == null)
                            continue;

                        result.AppendPartUsage(
                            building,
                            footingPart,
                            1.0,
                            String.Concat("Footing for ", support.Title)
                        );
                    }

            // STEP 3: Building Base Labour
                result.AppendPartSchedule(
                    building,
                    building.WindCode.Settings.GetSimplePropertyValue<PartSchedule>(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleBuildingComponent, null),
                    "Main Building Parts and Labour Schedule",
                    scheduleIsOptional: true
                );
        }


        private void DoAppendBuildingRoof(MaterialList result, Building building)
        {
            // STEP 0: Initialise shared working vars
                Fixing rivetPart = building.Environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_PopRivetAl32mm);
                if (rivetPart == null)
                {
                    result.AppendError(building, "Unable to append rivets for building ridge caps or barge caps. Ensure that a supplier part is configured for Pop Rivets");
                }


            // STEP 1: Roof Ridge Cap
                // Determine ridge cap type
                    Flashing ridgeCapPart = building.RoofSheetingProfile.RidgeCapFlashingPart;

                // Build part usages
                    if (ridgeCapPart != null)
                    {
                        List<NumericRange> ridgeCapLengths = LinearRunComponent.GetRunsDistributed(
                            overallSpan: new NumericBounds(
                                lowerValue: 0.0,
                                upperValue: building.Length, 
                                precision: ModelPoint.Precision
                            ),
                            maxMemberLength: ridgeCapPart.LengthMax,
                            overlap: C_FLASHING_OVERLAP_MM,
                            spanCuttingTolerance: C_FLASHING_TOLERANCE_MM
                        );

                        IList<PartUsage> ridgeCapPartUsages = PartUsage.NewPartUsages(
                            lengths: ridgeCapLengths, 
                            part: ridgeCapPart, 
                            multiplier: 1,
                            supplierPart: null, 
                            displayComponent: building,
                            noteTemplate: "Main Building Ridge Cap: Length #{0}",

                            formatter: delegate(PartUsage partUsage, int index, string noteTemplate)
                            {
                                FlashingPartUsage usage = partUsage as FlashingPartUsage;
                                if (usage != null)
                                {
                                    usage.Finish = building.RoofSheetingFinish;
                                }
                            }
                        );
                        result.AppendPartUsages(ridgeCapPartUsages);

                        if (rivetPart != null)
                        {
                            int rivetCount = ridgeCapPartUsages.Count * C_POPRIVET_COUNT_PER_JOIN;
                            result.AppendPartUsage(building, rivetPart, rivetCount, "Main Building Ridge Cap: Rivets");
                        }
                    } 
                    else
                    {
                        result.AppendError(building, "Unable to add main building ridge cap. Ensure that roof sheeting profile used is correctly configured and specifies a ridge cap type");
                    }


            // STEP 2: Barge Cap
                Flashing bargeCapPart = building.RoofSheetingProfile.BargeCapFlashingPart;

                if (bargeCapPart != null)
                {
                    double roofSheetMaxLength = Math.Max(
                            building.GetRoofSheetLength(ModelAxisDirection.Front),
                            building.GetRoofSheetLength(ModelAxisDirection.Rear)
                        );

                    List<NumericRange> bargeCapLengths = LinearRunComponent.GetRunsDistributed(
                                        overallSpan: new NumericBounds((double) 0.0, roofSheetMaxLength, ModelPoint.Precision),
                                        maxMemberLength: bargeCapPart.LengthMax,
                                        overlap: C_FLASHING_OVERLAP_MM,
                                        spanCuttingTolerance: C_FLASHING_TOLERANCE_MM * 2
                    );

                    foreach (string bargeCapDescription in new[]
                                                    {
                                                        "Main Building Left/Front Barge Cap",
                                                        "Main Building Left/Rear Barge Cap",
                                                        "Main Building Right/Front Barge Cap",
                                                        "Main Building Right/Rear Barge Cap",
                                                    })
                    {
                        string bargeCapNoteTemplate = String.Concat(bargeCapDescription, ": Length #{0}");

                        // Append Barge cap flashing lengths
                        IList<PartUsage> bargeCapPartUsages = PartUsage.NewPartUsages(
                                                                    lengths: bargeCapLengths, part: bargeCapPart,
                                                                    multiplier: 1, supplierPart: null, displayComponent: building,
                                                                    noteTemplate: bargeCapNoteTemplate,
                                                                    formatter: delegate(PartUsage partUsage, int index, string noteTemplate)
                                                                    {
                                                                        FlashingPartUsage usage = partUsage as FlashingPartUsage;
                                                                        if (usage != null)
                                                                        {
                                                                            usage.Finish = building.BargeCapFinishEffective;
                                                                        }
                                                                    }
                                                                );
                        result.AppendPartUsages(bargeCapPartUsages);

                        // Append rivets for barge cap lengths
                        if (rivetPart != null)
                        {
                            int rivetCount = bargeCapLengths.Count * C_POPRIVET_COUNT_PER_JOIN;
                            result.AppendPartUsage(building, rivetPart, rivetCount, String.Concat(bargeCapDescription, ": Rivets"));
                        }
                    }
                } 
                else
                {
                    result.AppendError(building, "Unable to add main building barge caps. Ensure that roof sheeting profile used is correctly configured and specifies a barge cap type");
                }
                

            // STEP 3: Roof Purlins and Sheeting: Front and Rear
                this.DoAppendBuildingRoofPlane(result, building, ModelAxisDirection.Front);
                this.DoAppendBuildingRoofPlane(result, building, ModelAxisDirection.Rear);

            // STEP 4: Gutters
                this.DoAppendGutter(result, building, "Main Building Front Gutter", building.GetGuttersInfo(ModelAxisDirection.Front));
                this.DoAppendGutter(result, building, "Main Building Rear Gutter", building.GetGuttersInfo(ModelAxisDirection.Rear));
        }


        private void DoAppendBuildingRoofPlane(MaterialList result, Building building, ModelAxisDirection direction)
        {
            if (direction != ModelAxisDirection.Front && direction != ModelAxisDirection.Rear)
                throw new ArgumentOutOfRangeException("direction");

                double sheetingStep = building.RoofSheetingProfile.SheetWidth - building.RoofSheetingProfile.SheetOverlap;


            // STEP 1: Roof Purlins
                string labelPrefix = String.Format("{0} Roof Purlin ", direction);
                for (int i = 0; i < building.FrontMainRoofPurlins.Count; i++)
                {
                    LinearRunComponent purlin = building.FrontMainRoofPurlins[i];
                    if (purlin.IsFixedFraming)
                        continue;

                    for (int r = 0; r < purlin.Runs.Count; r++)
                    {
                        var run = purlin.Runs.GetValueAs<NumericRange>(r);
                        result.AppendPartUsage(
                            building, 
                            building.PurlinMaterial, 
                            GetMemberLength(run.GetRange(), allowCuttingTolerance:false), 
                            String.Concat(labelPrefix, purlin.GetRunId(r))
                        );
                    }
                }


            // STEP 2: Append Roof Sheeting and Screws
                int screwRowsCount = (building.FrontMainRoofPurlins.Count + 1);
                int sheetCount = (int)Math.Ceiling((building.Length - building.RoofSheetingProfile.SheetOverlap) / sheetingStep);
                double sheetLength = building.GetRoofSheetLength(direction);

                this.DoAppendRoofSheetingAndScrews(
                    result: result, 
                    building: building, 
                    component: building, 
                    
                    roofSheetCount: sheetCount, 
                    roofSheetLength: sheetLength, 
                    roofScrewsRowsCount: screwRowsCount, 
                    
                    roofLabel: string.Format("Main Building {0}", direction)
                );

            // STEP 4: Rafter Lateral Bracing
                this.DoAppendBuildingRoofPlaneLateralBracing(result, building, direction);


        }

        private void DoAppendBuildingRoofPlaneLateralBracing(MaterialList result, Building building, ModelAxisDirection direction)
        {
            // STEP 1: Get Count of "real" purlins (not virtual positions for fixed framing etc)
                int purlinCount = building.FrontMainRoofPurlins.Count(purlin => !purlin.IsFixedFraming);


            // STEP 2: Determine number of lateral braces required per rafter
                // 2a) "Braces Per Rafter" rule (based on building span)
                    BuildingRafterLateralBracingSchedule rafterLateralBraceCondition = Condition.EvaluateFirstMatch(
                        building.WindCode.Settings.MainBuildingRafterLateralBracingSchedule.GetValuesAs<BuildingRafterLateralBracingSchedule>(),
                        building
                        );

                // 2b) "Braces Per Purlin X Rafter" rule, based on Building Span and Bay Size
                    BuildingPurlinAndGirtLateralBracingSchedule purlinsLateralBraceCondition = Condition.EvaluateFirstMatch(
                        building.WindCode.Settings.MainBuildingGirtPurlinLateralBracingSchedule.GetValuesAs<BuildingPurlinAndGirtLateralBracingSchedule>(),
                        building
                        );

                // 2c) Combine Rules with overlap (i.e. take larger number of braces specified by either rule)
                    int lateralBracingCountByRafterRule = (rafterLateralBraceCondition != null) ? rafterLateralBraceCondition.LateralBracingCount : 0;

                    int lateralBracingCountByPurlinsRule = (purlinsLateralBraceCondition != null)
                        ? (int)Math.Ceiling((double)purlinCount / (double)purlinsLateralBraceCondition.LateralBracingRatio)
                        : 0;

                    int lateralBracingPerRafterCount = Math.Max(lateralBracingCountByRafterRule, lateralBracingCountByPurlinsRule);


            // STEP 3: Get Parts
                Part screwPart = building.Environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20);
                Part lateralBracePart = GetLateralBracePart(building.Environment, building.RafterProfileDepth);


            // STEP 4: Append parts for each rafter (apart from first and last rafter)
                foreach (var frame in building.Frames.GetValuesAs<PortalFrame>())
                {
                    // 4a) Skip first and last frames
                        if (frame.IsFirstFrame || frame.IsLastFrame)
                            continue;


                    // 4b) Hard coded rule: Rafters above raking beams always require a lateral brace
                        string lateralBraceNoteTemplate = "{0} Rafter Lateral Bracing";
                        int lateralBraceCount = lateralBracingPerRafterCount;

                        if (lateralBraceCount == 0)
                        {
                            // Check for raking beam lateral bracing requirement
                            var support = frame.GetSupport(direction);
                            if (support.SupportIsSpan)
                            {
                                lateralBraceCount = 1;
                                lateralBraceNoteTemplate = "{0} Rafter Lateral Bracing (Required due to raking beam)";
                            }
                        }

                    // 4c) SKIP rafter if no braces needed
                        if (lateralBraceCount == 0)
                        {
                            continue;
                        }

                    // 4d) Add lateral braces
                        if (lateralBracePart != null)
                        {
                            result.AppendPartUsage(
                                displayComponent: frame,
                                masterPart: lateralBracePart,
                                quantity: lateralBraceCount,
                                note: string.Format(lateralBraceNoteTemplate, direction)
                            );
                        } 
                        else
                        {
                            result.AppendError(
                                frame, 
                                string.Format("Could not determine lateral brace part. Unable to add {0} lateral braces for {1} rafter", lateralBraceCount, direction)
                            );
                        }

                    // 4e) Add screws for lateral braces
                        int screwCount = lateralBraceCount * LATERAL_BRACE_SCREWCOUNT;
                        if (screwPart != null)
                        {
                            result.AppendPartUsage(
                                displayComponent: frame,
                                masterPart: screwPart,
                                quantity: screwCount,
                                note: String.Format("Screws for {0} lateral brace(s) on {1} rafter", lateralBraceCount, direction)
                            );
                        }
                        else
                        {
                            result.AppendError(
                                frame,
                                string.Format("Could get part details for lateral brace fixings (TekScrewM12x20). Unable to add {0} fixings for lateral braces in {1} rafter", screwCount, direction)
                            );
                        }
                }
        }




        private CFlashing GetColumnCapPart(CMFEnvironment environment, double profileDepth)
        {
            if (profileDepth.IsEQ(100.0, 15.0))
            {
                return environment.GetEntityAs<CFlashing>(CFlashing.EntityType.ENTITYID_YLSM_CC10);
            }

            if (profileDepth.IsEQ(150.0, 15.0))
            {
                return environment.GetEntityAs<CFlashing>(CFlashing.EntityType.ENTITYID_YLSM_CC15);
            }

            if (profileDepth.IsEQ(200.0, 15.0))
            {
                return environment.GetEntityAs<CFlashing>(CFlashing.EntityType.ENTITYID_YLSM_CC20);
            }

            if (profileDepth.IsEQ(250.0, 20.0))
            {
                return environment.GetEntityAs<CFlashing>(CFlashing.EntityType.ENTITYID_YLSM_CC25);
            }

            if (profileDepth.IsEQ(300.0, 20.0))
            {
                return environment.GetEntityAs<CFlashing>(CFlashing.EntityType.ENTITYID_YLSM_CC30);
            }

            if (profileDepth.IsEQ(350.0, 20.0))
            {
                return environment.GetEntityAs<CFlashing>(CFlashing.EntityType.ENTITYID_YLSM_CC35);
            }

            if (profileDepth.IsEQ(400.0, 20.0))
            {
                return environment.GetEntityAs<CFlashing>(CFlashing.EntityType.ENTITYID_YLSM_CC40);
            }

            return null;
        }

        private Part GetLateralBracePart(CMFEnvironment environment, double profileDepth)
        {
            if (profileDepth.IsEQ(150.0, 15.0))
            {
                return environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_LB15);
            }

            if (profileDepth.IsEQ(200.0, 15.0))
            {
                return environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_LB20);
            }

            if (profileDepth.IsEQ(250.0, 20.0))
            {
                return environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_LB25);
            }

            if (profileDepth.IsEQ(300.0, 20.0))
            {
                return environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_LB30);
            }

            if (profileDepth.IsEQ(350.0, 20.0))
            {
                return environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_LB35);
            }

            if (profileDepth.IsEQ(400.0, 20.0))
            {
                return environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_LB40);
            }

            return null;
        }


        private void DoAppendGutter(MaterialList result, Component component, string gutterTitle, Gutter[] guttersInfo)
        {
            // STEP 1: Validate arguments and ABORT if nothing to do
                if (component == null)
                    throw new ArgumentNullException("component");

                Guttering gutterPart = component.Building.GutterProfile;
                if (gutterPart == null)
                {
                    // The building does not have gutters
                    return;
                }

                if (guttersInfo == null)
                {
                    // The specified component has no gutters
                    return;
                }

            // STEP 2: Get parts
                Part gutterEndCapPart = gutterPart.EndCapPart;
                Part gutterBracketPart = gutterPart.BracketPart;
                double gutterBracketFrequency = gutterPart.BracketFrequency;

                Downpipe downpipePart = component.Building.DownpipeProfile;
                MetalFinish downpipeFinish = component.Building.DownpipeFinishEffective;

                Part downpipeNozzlePart = downpipePart != null ? downpipePart.NozzlePart : null;

                if (downpipeNozzlePart == null)
                {
                    var defaultDownpipePart = component.Environment.GetEntityAs<Downpipe>(Downpipe.RectangularDownpipe100x75Id);
                    downpipeNozzlePart = (defaultDownpipePart != null) ? defaultDownpipePart.NozzlePart : null;
                }

                Fixing rivetPart = component.Environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_PopRivetAl32mm);

                MetalFinish gutterFinish = component.Building.GutterFinish;
                

            // STEP 3: Append Gutters, Brackets and Downpipes
            int joins = 0;
            int nozzles = 0;
            int sectionNo = 0;
            foreach (var gutterInfo in guttersInfo)
            {
                joins += 2;     // Allow for end cap joins
                sectionNo++;
                string noteBase = String.Concat(gutterTitle, " section #", sectionNo.ToString(CultureInfo.InvariantCulture));

                // 3a) Append Gutter
                    joins += Math.Max(gutterInfo.Runs.Count - 1, 0);
                    for (int i = 0; i < gutterInfo.Runs.Count; i++)
                    {
                        var run = gutterInfo.Runs.GetValueAs<NumericRange>(i);
                        FlashingPartUsage gutterUsage = gutterPart.ToPartUsage<FlashingPartUsage>(
                            multiplier: 1,
                            quantity: GetMemberLength(run.GetRange(0.5), allowCuttingTolerance: false),
                            displayComponent: component,
                            note: String.Concat(noteBase, gutterInfo.GetRunId(i, includeLineLabel:false, includePrefix:false)) 
                        );
                        gutterUsage.Finish = gutterFinish;
                        result.AppendPartUsage(gutterUsage);
                    }


                // 3b) Append End Stops (if specified)
                    if (gutterEndCapPart != null)
                    {
                        FlashingPartUsage endStopUsage = gutterEndCapPart.ToPartUsage<FlashingPartUsage>(
                                            multiplier: 2,
                                            quantity: 1, 
                                            displayComponent: component,
                                            note: String.Concat(noteBase, ": End Stops")
                                        );
                        endStopUsage.Finish = gutterFinish;
                        result.AppendPartUsage(endStopUsage);                   
                    }

                // 3c) Append Gutter Brackets
                    if (gutterBracketPart != null)
                    {
                        int bracketsRequired = (int)Math.Ceiling(gutterInfo.GutterLength / gutterBracketFrequency) + 1;
                        result.AppendPartUsage(
                            component,
                            gutterBracketPart,
                            bracketsRequired,
                            String.Concat(noteBase, ": Brackets")
                        );
                    }

                // 3d) Downpipes and Nozzles (nozzles always included, even if downpipes not supplied)
                    int downPipeNo = 0;
                    foreach (var downpipe in gutterInfo.DownpipesInfo)
                    {
                        downPipeNo++;
                        string downpipeNoteItem = String.Concat("Downpipe #", downPipeNo.ToString(CultureInfo.InvariantCulture));
                        string downpipeNote = String.Concat(noteBase, ": ", downpipeNoteItem);
                    
                        // Downpipe
                        if (downpipePart != null)
                        {
                            FlashingPartUsage downPipeUsage = downpipePart.ToPartUsage<FlashingPartUsage>(
                                multiplier: 1,
                                quantity: GetMemberLength(downpipe.Length, allowCuttingTolerance: false),
                                displayComponent: component,
                                note: downpipeNote
                                );
                            downPipeUsage.Finish = downpipeFinish;
                            result.AppendPartUsage(downPipeUsage);

                            // Determine number of lengths of downpipe
                            int downpipeJoins = (int)(downPipeUsage.MultiplierEffective - 1.0);
                            if (rivetPart != null)
                            {
                                if (downpipeJoins > 0)
                                {
                                    result.AppendPartUsage(
                                        displayComponent: component, 
                                        masterPart: rivetPart, 
                                        quantity: downpipeJoins*C_POPRIVET_COUNT_PER_JOIN,
                                        note: String.Concat(downpipeNote, ": Rivets for joins")
                                    );
                                }
                            }
                            else
                            {
                                result.AppendError(component, String.Format("Unable to append rivets for {0}. Ensure that a supplier part is configured for Pop Rivets", downpipeNote));
                            }
                        }

                        // Nozzle
                        if (downpipeNozzlePart != null)
                        {
                            result.AppendPartUsage(
                                component,
                                downpipeNozzlePart,
                                1,
                                String.Concat(downpipeNote, ": Pop (Nozzle)")
                            );
                            nozzles++;
                        }
                    }

                // 3e) Include rivets for nozzles, joins and end caps
                    int rivetCount = (joins*5) + (nozzles*4);
                    result.AppendPartUsage(component, rivetPart, rivetCount, String.Concat(noteBase, ": Rivets for joins, end caps and nozzles"), component);
                    result.AppendPartUsage(component, rivetPart, Math.Ceiling(rivetCount * C_SHEETING_SCREWS_WASTAGEALLOWANCE), String.Concat(noteBase, ": Extra allowance"), component);
            }
        }


        private void DoAppendRoofSheetingAndScrews(MaterialList result, Building building, Component component, int roofSheetCount, double roofSheetLength, int roofScrewsRowsCount, string roofLabel)
        {
            // STEP 1: Append Roof Sheeting
                string labelPrefix = String.Format("{0} Roof Sheet #", roofLabel);

                if (building.RoofSheetingProfile != null)
                {
                    var part = building.RoofSheetingProfile;
                    for (int i = 0; i < roofSheetCount; i++)
                    {
                        SheetMetalPartUsage partUsage = part.ToPartUsage<SheetMetalPartUsage>(
                            multiplier: 1,
                            quantity: GetMemberLength(roofSheetLength, allowCuttingTolerance: false),
                            supplierPart: null,
                            displayComponent: component,
                            note: String.Concat(labelPrefix, (i + 1).ToString(CultureInfo.InvariantCulture)),
                            initState: ObjectInitState.New
                        );
                        partUsage.Finish = building.RoofSheetingFinish;
                        result.AppendPartUsage(partUsage);
                    }
                } else
                {
                    result.AppendError(
                        component, 
                        "Could not append roof sheeting because it was not possible to determine what type of sheeting has been specified. Ensure that the building has a selected roof sheeting profile"
                    );
                }


            // STEP 2: Get Roof Screw Part
                Fixing roofScrewPart;
                int roofScrewsPerSheet;
                if (!building.Validator.TryGetSheetingScrewInfo(building, SheetMetalEngineeringSource.RoofSheeting, out roofScrewPart, out roofScrewsPerSheet, raiseExceptions: false))
                {
                    result.AppendError(
                        component,
                        "Could not append roof sheeting screws due to an error determing screw part to use"
                    );
                }

            // STEP 3: Append Roof Screws
                if (roofScrewPart != null)
                {
                    // 2a) Roof Screws Required
                        int screwQuantity = (roofScrewsRowsCount) * roofSheetCount * roofScrewsPerSheet;
                        FixingPartUsage roofScrewUsage = roofScrewPart.ToPartUsage<FixingPartUsage>(
                            multiplier: 1,
                            quantity: screwQuantity,
                            supplierPart: null,
                            displayComponent: component,
                            note: String.Format("{0} Roof Screws", roofLabel),
                            initState: ObjectInitState.New
                        );
                        roofScrewUsage.Finish = building.RoofSheetingFinish;
                        result.AppendPartUsage(roofScrewUsage);

                    // 2b) Additional Screws for wasteage
                        roofScrewUsage = roofScrewPart.ToPartUsage<FixingPartUsage>(
                                                multiplier: 1,
                                                quantity: Math.Ceiling(screwQuantity * C_SHEETING_SCREWS_WASTAGEALLOWANCE),
                                                supplierPart: null,
                                                displayComponent: building,
                                                note: String.Format("{0} Roof Screws (extra allowance)", roofLabel),
                                                initState: ObjectInitState.New
                                            );
                        roofScrewUsage.Finish = building.RoofSheetingFinish;
                        result.AppendPartUsage(roofScrewUsage);
                }

        }


        private void DoAppendAwning(MaterialList result, Awning awning)
        {
            const double C_AWNING_PURLIN_TOLERANCE = 5.0;

            Building building = awning.Building;
            if (building == null)
                return;


            // STEP 1: Append parts for awning
                int purlinToIntermediateRafterJoinsCount = 0;
                int purlinToEndRafterJoinsCount = 0;

                // 1a) Purlins
                    IList<LinearRunComponent> purlins = building.GetAwningPurlins(awning.Orientation);
                    double awningEavePurlinOffset = awning.RafterLength + (awning.PurlinMaterial.ProfileBreadth / 2.0);
                    foreach (LinearRunComponent purlin in purlins)
                    {
                        if (purlin.PositionCenterOffset > awningEavePurlinOffset)
                            continue;

                        int purlinRunsCount = 0;
                        LinearRunInfo[] runsInfo = purlin.GetRunsInfo();
                        foreach (LinearRunInfo runInfo in runsInfo)
                        {
                            if (runInfo.IsFixedFraming)
                                continue;

                            ModelSpan runValues = runInfo.RunCoordinates;
                            if (runValues.Max <= awning.RightXCoordinate + ModelPoint.Precision && runValues.Min >= awning.LeftXCoordinate - ModelPoint.Precision)
                            {
                                result.AppendPartUsage(
                                    awning,
                                    awning.PurlinMaterial,
                                    GetMemberLength(Math.Abs(runValues.Max - runValues.Min - C_AWNING_PURLIN_TOLERANCE), allowCuttingTolerance: false),
                                    String.Format("Awning Purlin {0}", runInfo.RunId)
                                );
                                purlinRunsCount++;
                            }
                        }

                        if (purlinRunsCount > 0)
                        {
                            purlinToEndRafterJoinsCount += 2;       // Add two end rafter joins for each purlin
                            purlinToIntermediateRafterJoinsCount += (awning.RightFrameIndex - awning.LeftFrameIndex - 1); // Add one intermediate joint for each intermediate rafter (since the part schedule expects a purlin section on either side of the rafter and will include two angle brackets)
                        }
                    }

                // 1b) Purlin to Rafter joints
                    if (purlinToIntermediateRafterJoinsCount > 0)
                    {
                        result.AppendPartSchedule(
                            awning, 
                            this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleAwningIntermediateRafterToPurlinJoint, null),
                            "Awning Purlin to Intermediate Rafter Joint",
                            scheduleIsOptional:false,
                            multiplier: purlinToIntermediateRafterJoinsCount
                        );
                    }

                    if (purlinToEndRafterJoinsCount > 0)
                    {
                        result.AppendPartSchedule(
                            awning,
                            this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleAwningEndRafterToPurlinJoint, null),
                            "Awning Purlin to End Rafter Joint",
                            scheduleIsOptional: false,
                            multiplier: purlinToEndRafterJoinsCount
                        );
                    }


                // 1d) Eave Purlin
                    // This now added with intermediate purlins in previous step
                    //result.AppendPartUsage(
                    //    awning,
                    //    awning.PurlinMaterial,
                    //    GetMemberLength(Math.Abs(awning.RightXCoordinate - awning.LeftXCoordinate), allowCuttingTolerance: false),
                    //    "Awning Eave Purlin"
                    //);

                // 1c) Roof Sheeting
                    #region TEMP CODE

                    if (building.RoofSheetingProfile != null)
                    {
                        // Issue #1155 Dave recommends 150mm additional to rafter length. We are adding profile breadth (61) already, so this is 150 - 61 = 90 (approx)
                        // Issue #?: Email 1-Aug-2017 "Shed pro needs fixing" from Dave Mason: Need additional 100mm for lap back into shed. This in addition to 90 already allowed. So 190mm additional overall
                        const double C_AWNINGSHEET_ADDITIONAL_LENGTH = 190;  

                        double sheetingStep = building.RoofSheetingProfile.SheetWidth - building.RoofSheetingProfile.SheetOverlap;
                        int sheetCount = (int)Math.Ceiling((awning.Length - building.RoofSheetingProfile.SheetOverlap) / sheetingStep);
                        double sheetLength = awning.RafterLength + awning.PurlinMaterial.ProfileBreadth + C_AWNINGSHEET_ADDITIONAL_LENGTH;
                        int screwRowsCount = purlins.Count;     // Eave purlin is included in Purlins collection, and awning does not need additional screws at connection with main roof (main roof screws will go through both main roof and awning roof sheets)

                        // TODO: Replace this with code that can handle merged awnings accurately without doubling up on roof sheets.
                        this.DoAppendRoofSheetingAndScrews(
                            result: result,
                            building: building,
                            component: awning,

                            roofSheetCount: sheetCount,
                            roofSheetLength: sheetLength,
                            roofScrewsRowsCount: screwRowsCount,

                            roofLabel: awning.Title
                        );
                    } 
                    else
                    {
                        result.AppendError(
                            awning,
                            "Could not add roof sheeting or roof screws because the building does not have a roof profile set."
                        );
                    }

                    #endregion TEMP CODE


                // 1d) Basic parts
                    result.AppendPartSchedule(
                        awning,
                        this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleAwningComponent, null),
                        "Awning Parts",
                        scheduleIsOptional: true
                    );

            // STEP 2: Append parts for awning frames
                var orientation = awning.Orientation;
                for (int i = awning.LeftFrameIndex; i <= awning.RightFrameIndex; i++)
                {
                    var awningFrame = building.Frames.GetValueAs<PortalFrame>(i).GetAwningFrame(orientation);
                    DoAppendAwningFrame(result, awningFrame);
                }

            // STEP 3: Append Gutters and downpipes
                DoAppendGutter(
                    result, 
                    awning, 
                    String.Format("{0} Gutter", awning.Title), 
                    awning.GetGuttersInfo(awning.Orientation, GeometryType.AsSupplied)
                );

            // STEP 4: Append flashings
                // 4a) Get flashing parts
                    Flashing awningSideFlashingPart = null;
                    Flashing awningEaveFlashingPart = null;
                    Flashing bargeCapFlashingPart = awning.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_BC);

                    if (awning.PurlinMaterial.ProfileDepth.IsEQ(100.0, 15.0))
                    {
                        awningSideFlashingPart = awning.Environment.GetEntityAs<Flashing>(CFlashing.EntityType.ENTITYID_YLSM_AS10);
                        awningEaveFlashingPart = awning.Environment.GetEntityAs<Flashing>(CFlashing.EntityType.ENTITYID_YLSM_AE10);
                    }
                    else if (awning.PurlinMaterial.ProfileDepth.IsEQ(150.0, 15.0))
                    {
                        awningSideFlashingPart = awning.Environment.GetEntityAs<Flashing>(CFlashing.EntityType.ENTITYID_YLSM_AS15);
                        awningEaveFlashingPart = awning.Environment.GetEntityAs<Flashing>(CFlashing.EntityType.ENTITYID_YLSM_AE15);
                    }
                    else if (awning.PurlinMaterial.ProfileDepth.IsEQ(200.0, 20.0))
                    {
                        awningSideFlashingPart = awning.Environment.GetEntityAs<Flashing>(CFlashing.EntityType.ENTITYID_YLSM_AS20);
                        awningEaveFlashingPart = awning.Environment.GetEntityAs<Flashing>(CFlashing.EntityType.ENTITYID_YLSM_AE20);
                    }
                    else if (awning.PurlinMaterial.ProfileDepth.IsEQ(250.0, 20.0))
                    {
                        awningSideFlashingPart = awning.Environment.GetEntityAs<Flashing>(CFlashing.EntityType.ENTITYID_YLSM_AS25);
                        awningEaveFlashingPart = awning.Environment.GetEntityAs<Flashing>(CFlashing.EntityType.ENTITYID_YLSM_AE25);
                    }


                    var awningGeometry = new AwningRoofGeometry(awning, elementsOffset: 0.0, geometryType: GeometryType.AsSupplied);


                // 4b) Get Awning Eave Flashings
                    if (awningEaveFlashingPart != null)
                    {
                        NumericBounds[] flashingSpans = awning.GetAwningEaveFlashingLengths();
                        List<NumericRange> flashingLengths = LinearRunComponent.GetRunsDistributed(
                            spansSorted: flashingSpans,
                            maxMemberLength: awningEaveFlashingPart.LengthMax,
                            overlap: C_FLASHING_OVERLAP_MM,
                            spanCuttingTolerance: C_FLASHING_TOLERANCE_MM
                            );

                        IList<PartUsage> flashingPartUsages = PartUsage.NewPartUsages(
                            lengths: flashingLengths,
                            part: awningEaveFlashingPart,
                            multiplier: 1,
                            supplierPart: null,
                            displayComponent: awning,
                            noteTemplate: "Awning Eave Flashing: Length #{0}",

                            formatter: delegate(PartUsage partUsage, int index, string noteTemplate)
                            {
                                FlashingPartUsage usage = partUsage as FlashingPartUsage;
                                if (usage != null)
                                {
                                    usage.Finish = awning.Building.BargeCapFinishEffective;
                                }
                            }
                        );

                        result.AppendPartUsages(flashingPartUsages);
                    }

                // 4c) Awning End (Awning Side) Flashings
                    foreach (ModelAxisDirection direction in new [] { ModelAxisDirection.Left, ModelAxisDirection.Right })
                    {
                        AwningEndGeometry endGeometry = awningGeometry.GetEndGeometry(direction);
                        if (!endGeometry.HasBargeCap)
                        {
                            // this end of the awning abuts a wider awning. there is no exposed barge cap or rafter requiring flashing.
                            continue;
                        }


                        if (bargeCapFlashingPart != null)
                        {
                            var usage = bargeCapFlashingPart.ToPartUsage<FlashingPartUsage>(
                                multiplier: 1,
                                quantity: GetMemberLength(endGeometry.BargeCapLength + (2 * C_FLASHING_TOLERANCE_MM), allowCuttingTolerance: false),
                                displayComponent:awning,
                                note: String.Format("{0} End Barge Cap", direction)
                            );
                            usage.Finish = awning.Building.BargeCapFinishEffective;
                            result.AppendPartUsage(usage);
                        }

                        if (awningSideFlashingPart != null)
                        {
                            NumericBounds[] flashingSpans = awning.GetAwningEndFlashingLengths(direction);
                            List<NumericRange> flashingLengths = LinearRunComponent.GetRunsDistributed(
                                spansSorted: flashingSpans,
                                maxMemberLength: awningSideFlashingPart.LengthMax,
                                overlap: C_FLASHING_OVERLAP_MM,
                                spanCuttingTolerance: C_FLASHING_TOLERANCE_MM
                                );

                            IList<PartUsage> flashingPartUsages = PartUsage.NewPartUsages(
                                lengths: flashingLengths,
                                part: awningSideFlashingPart,
                                multiplier: 1,
                                supplierPart: null,
                                displayComponent: awning,
                                noteTemplate: String.Format("{0} Gable End (Awning Side) Flashing: Length #{{0}}", direction),

                                formatter: delegate(PartUsage partUsage, int index, string noteTemplate)
                                {
                                    FlashingPartUsage usage = partUsage as FlashingPartUsage;
                                    if (usage != null)
                                    {
                                        usage.Finish = awning.Building.BargeCapFinishEffective;
                                    }
                                }
                            );

                            result.AppendPartUsages(flashingPartUsages);
                        }
                    }

                // 4d) Apron Flashing for Barn Awning
                    if (!awning.ObfuscatesShedGutter)
                    {
                        SheetMetal roofSheeting = awning.Building.RoofSheetingProfile;
                        Flashing apronFlashingPart = roofSheeting != null ? roofSheeting.ApronFlashingPart : null;
                        if (apronFlashingPart != null)
                        {
                            List<NumericRange> apronFlashingLengths = LinearRunComponent.GetRunsDistributed(
                                overallSpan: new NumericBounds(
                                    lowerValue: awningGeometry.LeftEndGeometry.GutterInnerTopPoint.X,
                                    upperValue: awningGeometry.RightEndGeometry.GutterInnerTopPoint.X, 
                                    precision: ModelPoint.Precision
                                ),
                                maxMemberLength: apronFlashingPart.LengthMax,
                                overlap: C_FLASHING_OVERLAP_MM,
                                spanCuttingTolerance: C_FLASHING_TOLERANCE_MM
                            );


                            result.AppendPartUsages(
                                PartUsage.NewPartUsages(
                                    lengths: apronFlashingLengths, 
                                    part: apronFlashingPart, 
                                    multiplier: 1,
                                    supplierPart: null, 
                                    displayComponent: awning,
                                    noteTemplate: "Apron Flashing: Length #{0}",
                                    formatter: delegate(PartUsage partUsage, int index, string noteTemplate)
                                    {
                                        FlashingPartUsage usage = partUsage as FlashingPartUsage;
                                        if (usage != null)
                                        {
                                            usage.Finish = building.RoofSheetingFinish;
                                        }
                                    }
                                )
                            );
                        } 
                        else
                        {
                            result.AppendError(awning, "Unable to add Apron Flashing. Parts not configured correctly. Ensure that every roof profile defined in the system has an apron flashing type specified.");
                        }
                    }
        }


        private void DoAppendWallOpenings(MaterialList result, Wall wall)
        {
            foreach (var opening in wall.Openings.GetValuesAs<Opening>())
            {
                this.DoAppendOpening(result, opening);

                if (opening is RAD)
                {
                    this.DoAppendRAD(result, (RAD)opening);
                }
                else if (opening is Window)
                {
                    this.DoAppendWindow(result, (Window)opening);
                }
                else if (opening is SlidingGlassDoor)
                {
                    this.DoAppendSlidingGlassDoor(result, (SlidingGlassDoor)opening);
                }
                else if (opening is PADoor)
                {
                    this.DoAppendPADoor(result, (PADoor)opening);
                }
                else if (opening is ClearOpening)
                {
                    this.DoAppendClearOpening(result, (ClearOpening)opening);
                }
            }
        }

        private void DoAppendWallCorner(MaterialList result, WallCorner corner)
        {
            // STEP 1: Append flashings
                foreach (var direction in new ModelAxisDirection[] { ModelAxisDirection.Left, ModelAxisDirection.Right, ModelAxisDirection.Front, ModelAxisDirection.Rear })
                {
                    this.DoAppendWallCornerFlashings(result, corner, direction);
                }
        }

        private void DoAppendWallCornerFlashings(MaterialList result, WallCorner corner, ModelAxisDirection direction)
        {
            WallFlashingInfoCollection flashingsSource = corner.GetFlashingInfo(direction);

            List<WallFlashingInfo> flashings = new List<WallFlashingInfo>(flashingsSource.Count);
            foreach (var flashing in flashingsSource)
            {
                if ((flashing.Type != WallFlashingType.NoFlashing) && (Math.Abs(flashing.TopHeight - flashing.BottomHeight) > C_FLASHING_MIN_LENGTH_MM))
                {
                    flashings.Add(flashing);
                }
            }

            // NOTE: This does not always work correctly. In some cases, such as with ER flashings, flashings that should 
            //       be considered part of the same "run" are in fact in different flashing collections (one may be on 
            //       rear collection while its partner is on the right collection).
                //double flashingExtra = (flashings.Count > 1)
                //    ? C_FLASHING_TOLERANCE_MM // allow overlap where multiple flashings are used on the corner
                //    : 0.0;
                // Consider re-instating this if it is necesarry to supply single-length flashings as exact length

                double flashingExtra = C_FLASHING_TOLERANCE_MM;


            foreach (var flashing in flashings)
            {
                FlashingPartUsage flashingUsage = (flashing.Part != null) 
                    ? flashing.Part.ToPartUsage<FlashingPartUsage>()
                    : null;

                if (flashingUsage == null)
                {
                    result.AppendError(corner, String.Format("Could not get flashing part for flashing section ({0}mm - {1}mm | {2})", flashing.BottomHeight, flashing.TopHeight, flashing.Type.ToString()));
                    continue;
                }

                flashingUsage.Multiplier = 1;
                flashingUsage.Quantity = GetMemberLength(flashing.LengthSupplied + flashingExtra, allowCuttingTolerance: false);
                flashingUsage.Note = String.Format("{0} Flashing", corner.Title);
                flashingUsage.DisplayComponent = corner;
                flashingUsage.Finish = flashing.Finish;

                result.AppendPartUsage(flashingUsage);
            }
        }


        private void DoAppendFloorSection(MaterialList result, FloorSection floor)
        {
            if (floor.DefinitionMasterPart == null)
                return;

            if (floor.DefinitionMasterPart.Id != FootingsFloorPart.PartId)
            {
                var rightPortalFrame = floor.RightAnchorComponent as PortalFrame;

                string note = (rightPortalFrame != null)
                    ? String.Concat("Slab Section in Bay ", rightPortalFrame.Index.ToString(CultureInfo.InvariantCulture))
                    : "Slab Section in Unknown Bay";

                result.AppendPartUsage(
                    floor.Building,
                    floor.Definition,
                    floor.AreaSquareMeters,
                    floor.DefinitionMasterPart,
                    note
                );
            }
        }


        


        private bool DoAppendBuilding_FilterComponentsForFootings(Component component)
        {
            IWallSupport support = component as IWallSupport;
            if (support == null || !support.SupportRequiresFooting) 
                return false;

            return
                (support.BottomFloorSection != null) 
                && (support.BottomFloorSection.DefinitionMasterPart.Id == FootingsFloorPart.PartId);
        }


        private void DoAppendMullion(MaterialList result, Mullion mullion)
        {
            // STEP 1: Append mullion C-Section
                result.AppendPartUsage(mullion, mullion.Building.MullionMaterial, GetMemberLength(mullion.Length, allowCuttingTolerance:true), mullion.Title);

            // STEP 2: Append mullion joints
                // 2a) Mullion Common Joints
                    result.AppendPartSchedule(
                        mullion,
                        this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleEndWallMullionToRafterJoint, null),
                        "Mullion to Rafter Joint",
                        scheduleIsOptional: true
                    );

                // 2b) Stub Mullion or Full Mullion Specific Joints
                    if (mullion.IsStubMullion)
                    {
                        // OPTION 1: Append Stub Mullion Brace and joining parts
                        result.AppendPartUsage(mullion, mullion.Building.PurlinMaterial, GetMemberLength(mullion.Length * 1.5, allowCuttingTolerance: true), String.Format("{0} Diagonal Brace", mullion.Title));    

                        result.AppendPartSchedule(
                            mullion,
                            this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleStubBraceToMullionJoint, null),
                            "Stub Mullion Brace to Mullion Joint",
                            scheduleIsOptional: true
                        );
                        result.AppendPartSchedule(
                            mullion,
                            this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleStubBraceToPurlinJoint, null),
                            "Stub Mullion Brace to Purlin Joint",
                            scheduleIsOptional: true
                        );
                    }
                    else
                    {
                        // OPTION 2: Append Regular Mullion base joint and parts
                        // TODO: Allow configuration of prefered bottom joint method
                        result.AppendPartSchedule(
                            mullion,
                            this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleMullionBaseJointStandard, null),
                            "Mullion Base Joint",
                            scheduleIsOptional: true
                        );
                    }

            // STEP 3: Add Lateral Bracing
                DoAppendSupportLateralBracing(result, mullion, "Mullion", mullion);
        }


        private void DoAppendWallSpan(MaterialList result, WallSpan wallSpan)
        {
            // STEP 1: Get Sheeting Sheetmetal Profile
                SheetMetal sheetMaterial = wallSpan.SheetProfile;
                if (sheetMaterial == null)
                {
                    result.AppendError(wallSpan, "Cannot generate material list for wall without a sheetmetal type specified for building walls");
                    return;
                }

            // STEP 2: Append sheeting
                int idx = 0;
                foreach (var sheet in wallSpan.Sheeting.GetValuesAs<WallSheet>())
                {
                    int sectionIdx = 0;
                    foreach (var sheetRun in sheet.Runs.GetValuesAs<NumericRange>())
                    {
                        SheetMetalPartUsage partUsage = sheetMaterial.ToPartUsage<SheetMetalPartUsage>(
                            multiplier: 1,
                            quantity: GetMemberLength(sheetRun.GetRange()),
                            supplierPart: null,
                            displayComponent: wallSpan,
                            note: String.Concat("Sheet ", sheet.GetRunId(sectionIdx, includeLineLabel:true, includePrefix:true)),
                            initState: ObjectInitState.New
                        );
                        partUsage.Finish = wallSpan.SheetFinish;
                        result.AppendPartUsage(partUsage);

                        sectionIdx++;
                    }

                    idx++;
                }

            // STEP 3: Append Girts
                var girtMaterial = wallSpan.Building.GirtMaterial;
                idx = 0;
                foreach (var girt in wallSpan.GirtsAsSupplied.GetValuesAs<Girt>())
                {
                    if (girt.IsFixedFraming)
                        continue;

                    idx++;
                    int sectionIdx = 0;
                    foreach (var girtRun in girt.Runs.GetValuesAs<NumericRange>())
                    {
                        result.AppendPartUsage(wallSpan, girtMaterial, GetMemberLength(girtRun.GetRange()), String.Format("Girt {0}", girt.GetRunId(sectionIdx, includeLineLabel: true, includePrefix: true)));
                        sectionIdx++;
                    }
                }

            // STEP 4: Append Sheeting Screws
                SheetMetalEngineeringProfile sheetMetalEngineering;
                if (!wallSpan.Building.Validator.TryGetSheetingEngineeringProfile(wallSpan.Building, SheetMetalEngineeringSource.WallSheeting, out sheetMetalEngineering))
                {
                    throw new Exception("Invalid Building. Could not get current wall sheeting engineering profile");
                }

                var screwPart = sheetMetalEngineering.ScrewType;
                if (screwPart == null)
                {
                    throw new Exception(String.Format("Invalid Configuration: Current Wind Code does not specify a screw type for walls sheeted with {0}", NamedCMFObject.GetTitleOrName(sheetMaterial)));
                }


                int additionalScrewRows = (wallSpan.Girts.Count > 0 && wallSpan.Girts.GetValueAs<Girt>(wallSpan.Girts.Count - 1).IsFixedFraming)
                                            ? 0     // Topmost girt is "fixed framing" so the upper sheeting support is represented in girts collection
                                            : 1;    // Topmost girt is *not* fixed framing, meaning we should allow one extra row of screws for (peaked) top of wall

                int screwQuantity = (wallSpan.Girts.Count + additionalScrewRows)              // Allows additional row(s) of fixed framing in some cases
                                    * wallSpan.Sheeting.Count
                                    * sheetMetalEngineering.ScrewsPerRow;

                FixingPartUsage screwUsage = screwPart.ToPartUsage<FixingPartUsage>(
                    multiplier: 1,
                    quantity: screwQuantity,
                    supplierPart: null,
                    displayComponent: wallSpan,
                    note: "Wall sheeting screws",
                    initState: ObjectInitState.New
                );
                screwUsage.Finish = wallSpan.SheetFinish;
                result.AppendPartUsage(screwUsage);

                screwUsage = screwPart.ToPartUsage<FixingPartUsage>(
                                    multiplier: 1,
                                    quantity: Math.Ceiling(screwQuantity * C_SHEETING_SCREWS_WASTAGEALLOWANCE),
                                    supplierPart: null,
                                    displayComponent: wallSpan,
                                    note: "Wall sheeting screws, extra allowance",
                                    initState: ObjectInitState.New
                                );
                screwUsage.Finish = wallSpan.SheetFinish;
                result.AppendPartUsage(screwUsage);

            // STEP 5: Append parts for girt to upright joins
                var girtJoinCounts = new Dictionary<string, int>()
                {
                    {Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleColumnToGirtJoint, 0 },
                    {Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleAwningColumnToGirtJoint, 0 },

                    {Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleMullionToGirtJoint, 0 },

                    {Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleRADMullionToGirtJoint, 0 },
                    {Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartSchedulePADoorMullionToGirtJoint, 0 },
                    {Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleWindowUprightToGirtJoint, 0 },
                };

                foreach (var support in wallSpan.AllSupportsSorted)
                {
                    // TODO: Determine number of girts at support location
                    int girtCount = wallSpan.Girts.Count;

                    if (support is Column)
                    {
                        girtJoinCounts[Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleColumnToGirtJoint] += girtCount;
                    }
                    else if (support is AwningColumn)
                    {
                        girtJoinCounts[Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleAwningColumnToGirtJoint] += girtCount;
                    }
                    else if (support is Mullion)
                    {
                        girtJoinCounts[Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleMullionToGirtJoint] += girtCount;
                    }
                    else if (support is OpeningMullion)
                    {
                        var supportNative = (OpeningMullion)support;
                        var supportNativeOpening = supportNative.OwnerComponent as Opening;

                        if (supportNativeOpening is RAD)
                        {
                            girtJoinCounts[Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleRADMullionToGirtJoint] += girtCount;
                        }
                        else if (supportNativeOpening is Window)
                        {
                            girtJoinCounts[Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleWindowUprightToGirtJoint] += girtCount;
                        }
                        else if (supportNativeOpening is PADoor)
                        {
                            girtJoinCounts[Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartSchedulePADoorMullionToGirtJoint] += girtCount;
                        }
                    }

                }

                foreach (var item in girtJoinCounts)
                {
                    // TODO: Add multiplier property to PartUsage
                    for (int i = 0; i < item.Value; i++)
                    {
                        result.AppendPartSchedule(
                            displayComponent: wallSpan,
                            schedule: this.WindCodeSettings.GetSimplePropertyValue(item.Key, (PartSchedule)null),
                            scheduleTitle: item.Key,
                            scheduleIsOptional: false
                        );                        
                    }
                }

            // STEP 6: Append labour
                result.AppendPartSchedule(
                    wallSpan,
                    this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleWallSpanComponent, null),
                    "WallSpan Component Parts Schedule",
                    scheduleIsOptional: true
                );
        }

        #region Discarded Code for combining PartSchedules
        /*
var girtJoinCounts = new Dictionary<string, int>()
                {
                    {Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleColumnToGirtJoint, 0 },
                    {Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleAwningColumnToGirtJoint, 0 },

                    {Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleMullionToGirtJoint, 0 },

                    {Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleRADMullionToGirtJoint, 0 },
                    {Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartSchedulePADoorMullionToGirtJoint, 0 },
                    {Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleWindowUprightToGirtJoint, 0 },
                };


                
                
                foreach (var support in wallSpan.VerticalFraming)
                {
                    // TODO: Determine number of girts at support location
                    int girtCount = wallSpan.Girts.Count;

                    if (support is Column)
                    {
                        girtJoinCounts[Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleColumnToGirtJoint] += girtCount;
                    }
                    else if (support is AwningColumn)
                    {
                        girtJoinCounts[Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleAwningColumnToGirtJoint] += girtCount;
                    }
                    else if (support is Mullion)
                    {
                        girtJoinCounts[Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleMullionToGirtJoint] += girtCount;
                    }
                    else if (support is OpeningMullion)
                    {
                        var supportNative = (OpeningMullion) support;
                        var supportNativeOpening = supportNative.OwnerComponent as Opening;

                        if (supportNativeOpening is RAD)
                        {
                            girtJoinCounts[Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleRADMullionToGirtJoint] += girtCount;
                        } 
                        else if (supportNativeOpening is Window)
                        {
                            girtJoinCounts[Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleWindowUprightToGirtJoint] += girtCount;
                        }
                        else if (supportNativeOpening is PADoor)
                        {
                            girtJoinCounts[Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartSchedulePADoorMullionToGirtJoint] += girtCount;
                        }
                    } 

                }

                foreach (var item in girtJoinCounts)
                {
                    if (item.Value > 0)
                    {
                        result.AppendPartSchedule(
                            component:wallSpan, 
                            schedule:this.WindCodeSettings.GetSimplePropertyValue(item.Key, (PartSchedule)null), 
                            scheduleTitle:item.Key, 
                            scheduleIsOptional:false, 
                            multiplier:item.Value
                        );
                    }
                }
         */
        #endregion // Discarded code for combining PartSchedules


        private void DoAppendOpening(MaterialList result, Opening opening)
        {
            // Initialise shared working variables
                Fixing rivetPart = opening.Environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_PopRivetAl32mm);
                if (rivetPart == null)
                {
                    result.AppendError(opening, String.Format("Unable to append rivets for \"{0}\" Head or Side flashings. Ensure that a supplier part is configured for Pop Rivets", opening.GetTitleOrNameOrIdentity()));
                }

            // STEP 1: Get opening sheeting bounds (for flashing lengths)
                ModelVerticalRect openingBounds = opening.GetBounds(WallBoundsType.Sheeting);

            // STEP 2: Add head flashing
                if (opening.HeadFlashingIsFitted)
                {
                    double headFlashingLength = openingBounds.Width + C_FLASHING_TOLERANCE_MM;
                    if (opening is PADoor)
                    {
                        headFlashingLength = Math.Max(headFlashingLength, C_HEADFLASHING_MIN_LENGTH);
                    }

                    var headFlashingUsage = opening.HeadFlashingType.ToPartUsage<FlashingPartUsage>(
                        multiplier: 1,
                        quantity: GetMemberLength(headFlashingLength, allowCuttingTolerance: false),
                        supplierPart: null,
                        displayComponent: opening,
                        note: "Head Flashing"
                    );
                    headFlashingUsage.Finish = opening.FlashingFinishEffective;
                    result.AppendPartUsage(headFlashingUsage);

                    if (rivetPart != null)
                    {
                        result.AppendPartUsage(opening, rivetPart, C_POPRIVET_COUNT_PER_JOIN, string.Format("{0} Head Flashing: Rivets", opening.GetTitleOrNameOrIdentity()));
                    }
                }


            // STEP 2: Add side flashings
                foreach (WallEnd end in new WallEnd[] {WallEnd.End1, WallEnd.End2})
                {
                    if (!opening.GetEndSideFlashingIsFitted(end))
                        continue;

                    OpeningSide side = end.GetOpeningSide(opening.FaceDirection);

                    // Side Flashing
                        FlashingPartUsage sideFlashingUsage = opening.SideFlashingType.ToPartUsage<FlashingPartUsage>(
                            multiplier: 1,
                            quantity: GetMemberLength(openingBounds.Height + C_FLASHING_TOLERANCE_MM, allowCuttingTolerance: false),
                            supplierPart: null,
                            displayComponent: opening,
                            note: String.Format("{0} Side Flashing", side.ToString() )
                        );
                        sideFlashingUsage.Finish = opening.FlashingFinishEffective;
                        result.AppendPartUsage(sideFlashingUsage);

                    // Rivets for Side Flashing
                        if (rivetPart != null)
                        {
                            result.AppendPartUsage(opening, rivetPart, C_POPRIVET_COUNT_PER_JOIN, string.Format("{0} {1} Side Flashing: Rivets", opening.GetTitleOrNameOrIdentity(), side.ToString()));
                        }
                }
    
        }

        private void DoAppendRAD(MaterialList result, RAD rad)
        {
            string radMullionBaseJointPropertyName = (rad.ParentWall.Axis == ModelAxis.Z) 
                ? Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleEndWallRADMullionBaseJointStandard
                : Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleSideWallRADMullionBaseJointStandard;
            string radMullionTopJointPropertyName = (rad.ParentWall.Axis == ModelAxis.Z) 
                ? Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleEndWallRADMullionToRafterJoint
                : Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleSideWallRADMullionTopJoint;

            // STEP 1: Append door itself
                var radDefinition = rad.RadDefinitionEffective;
                if (radDefinition != null)
                {
                    RadPartUsage partUsage = rad.RadDefinitionEffective.Part.ToPartUsage<RadPartUsage>(1, 1.0, rad.RadDefinitionEffective, rad, String.Concat(rad.Title, " door"), ObjectInitState.New);
                    partUsage.Width = (int)rad.RadDefinitionEffective.OpeningWidthToDoorWidth(rad.Width);
                    partUsage.Height = (int)rad.RadDefinitionEffective.OpeningHeightToDoorHeight(rad.Height);
                    partUsage.Finish = rad.OpeningFinishEffective;

                    if (!rad.IncludeOpeningInPartsList)
                    {
                        partUsage.IsCustomerSuppliedPart = true;
                    }
                    result.AppendPartUsage(partUsage);
                } 
                else
                {
                    result.AppendError(rad, "Cannot determine correct RAD variation for specified door size and finish");
                }


                // Add separate, optional extra drive
                if (
                    rad.DriveSupplierPart != null 
                    && (rad.RadVariationEffective != null && rad.DriveSupplierPart != rad.RadVariationEffective.DrivePartSupplied)
                    && rad.DrivePart.Id != RadDrivePart.NoDriveId)
                {
                    PartUsage driveResult = rad.DrivePart.ToPartUsage(1, 1, rad.DriveSupplierPart, rad);
                    if (!rad.IncludeOpeningInPartsList)
                    {
                        driveResult.IsCustomerSuppliedPart = true;
                    }
                    result.AppendPartUsage(driveResult);
                }

            // STEP 2: Append door jambs
                if (rad.End1OpeningMullion != null)
                {
                    double length = rad.End1OpeningMullion.SupportTopYCoordinate - rad.End1OpeningMullion.SupportBottomYCoordinate;
                    result.AppendPartUsage(rad, rad.End1OpeningMullion.Profile, GetMemberLength(length, allowCuttingTolerance:true), "End 1 RAD Jamb", rad.End1OpeningMullion);

                    result.AppendPartSchedule(rad, this.WindCodeSettings.GetSimplePropertyValue(radMullionBaseJointPropertyName, (PartSchedule)null), "End 1 RAD Jamb Base Joint", contextComponent: rad.End1OpeningMullion);
                    result.AppendPartSchedule(rad, this.WindCodeSettings.GetSimplePropertyValue(radMullionTopJointPropertyName, (PartSchedule)null), "End 1 RAD Jamb Top Joint", contextComponent: rad.End1OpeningMullion);

                }
                if (rad.End2OpeningMullion != null)
                {
                    double length = rad.End2OpeningMullion.SupportTopYCoordinate - rad.End2OpeningMullion.SupportBottomYCoordinate;
                    result.AppendPartUsage(rad, rad.End2OpeningMullion.Profile, GetMemberLength(length, allowCuttingTolerance: true), "End 2 RAD Jamb", rad.End2OpeningMullion);

                    result.AppendPartSchedule(rad, this.WindCodeSettings.GetSimplePropertyValue(radMullionBaseJointPropertyName, (PartSchedule)null), "End 2 RAD Jamb Base Joint", contextComponent: rad.End2OpeningMullion);
                    result.AppendPartSchedule(rad, this.WindCodeSettings.GetSimplePropertyValue(radMullionTopJointPropertyName, (PartSchedule)null), "End 2 RAD Jamb Top Joint", contextComponent: rad.End2OpeningMullion);
                }

            // STEP 3: Add RAD header
                result.AppendPartUsage(rad, rad.Building.GirtMaterial, GetMemberLength(rad.Width - C_RAD_HEADER_TOLERANCE_MM, allowCuttingTolerance: false), String.Format("{0} RAD Header", rad.Title));
                result.AppendPartSchedule(
                    displayComponent:rad,
                    schedule: this.WindCodeSettings.GetSimplePropertyValue(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleRADMullionToGirtJoint, (PartSchedule)null),
                    scheduleTitle: String.Format("{0} RAD Header to RAD Jamb Joints", rad.Title),
                    scheduleIsOptional:true,
                    multiplier:2
                    );

            // STEP 4: Add Misc Parts/Labour
                //result.AppendPartUsage(rad, rad.Environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_RADErectTier1), 1, "Per-Door Installation Charge");
                result.AppendPartSchedule(
                    displayComponent:rad,
                    schedule: this.WindCodeSettings.GetSimplePropertyValue(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleRADComponent, (PartSchedule)null),
                    scheduleTitle:"Parts and Labour from RAD Component part schedule",
                    scheduleIsOptional:true
                    );
            
        }

        private void DoAppendClearOpening(MaterialList result, ClearOpening opening)
        {
            string radMullionBaseJointPropertyName = (opening.ParentWall.Axis == ModelAxis.Z)
                ? Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleEndWallRADMullionBaseJointStandard
                : Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleSideWallRADMullionBaseJointStandard;
            string radMullionTopJointPropertyName = (opening.ParentWall.Axis == ModelAxis.Z)
                ? Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleEndWallRADMullionToRafterJoint
                : Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleSideWallRADMullionTopJoint;

            // STEP 2: Append jambs
                if (opening.End1OpeningMullion != null)
                {
                    double length = opening.End1OpeningMullion.SupportTopYCoordinate - opening.End1OpeningMullion.SupportBottomYCoordinate;
                    result.AppendPartUsage(opening, opening.End1OpeningMullion.Profile, GetMemberLength(length, allowCuttingTolerance: true), "End 1 Opening Jamb");

                    result.AppendPartSchedule(opening, this.WindCodeSettings.GetSimplePropertyValue(radMullionBaseJointPropertyName, (PartSchedule)null), "Opening End 1 Jamb Base Joint");
                    result.AppendPartSchedule(opening, this.WindCodeSettings.GetSimplePropertyValue(radMullionTopJointPropertyName, (PartSchedule)null), "Opening End 1 Jamb Top Joint");

                }
                if (opening.End2OpeningMullion != null)
                {
                    double length = opening.End2OpeningMullion.SupportTopYCoordinate - opening.End2OpeningMullion.SupportBottomYCoordinate;
                    result.AppendPartUsage(opening, opening.End2OpeningMullion.Profile, GetMemberLength(length, allowCuttingTolerance: true), "End 2 Opening Jamb");

                    result.AppendPartSchedule(opening, this.WindCodeSettings.GetSimplePropertyValue(radMullionBaseJointPropertyName, (PartSchedule)null), "Opening End 2 Jamb Base Joint");
                    result.AppendPartSchedule(opening, this.WindCodeSettings.GetSimplePropertyValue(radMullionTopJointPropertyName, (PartSchedule)null), "Opening End 2 Jamb Top Joint");
                }
        }

        private void DoAppendPADoor(MaterialList result, PADoor paDoor)
        {
            // STEP 1: Append PA Door
                var partUsage = paDoor.Definition.Part.ToPartUsage<OpeningPartUsage>(1, 1.0, paDoor.Definition, paDoor, String.Concat(paDoor.Title, " door"), ObjectInitState.New);
                partUsage.Finish = paDoor.OpeningFinishEffective;
                if (!paDoor.IncludeOpeningInPartsList)
                {
                    partUsage.IsCustomerSuppliedPart = true;
                }
                result.AppendPartUsage(partUsage);

            // STEP 2: Append Door Jambs
                //double jambBottom = paDoor.JambBottomCoordinate;
                //double jambTop = paDoor.JambTopCoordinate;
                //if (!double.IsNaN(jambTop) && !double.IsNaN(jambBottom))
                //{
                    double jambLength = Math.Min(paDoor.Building.Height, 3100.0);
                    result.AppendPartUsage(paDoor, paDoor.JambMaterial, GetMemberLength(jambLength, allowCuttingTolerance: false), String.Format("{0} End1 Jamb", paDoor.Title));
                    result.AppendPartUsage(paDoor, paDoor.JambMaterial, GetMemberLength(jambLength, allowCuttingTolerance: false), String.Format("{0} End2 Jamb", paDoor.Title));
                //}

                // TODO: Allow configuration of prefered bottom joint method
                // TODO: Do not include these parts if door doesn't reach floor
                result.AppendPartSchedule(
                    paDoor,
                    this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(
                        (paDoor.ParentWall.Axis == ModelAxis.X) 
                            ? Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleSideWallPADoorMullionBaseJointStandard
                            : Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleEndWallPADoorMullionBaseJointStandard
                        , null
                    ),
                    "PA Door Jamb Base Joint",
                    scheduleIsOptional: true,
                    multiplier: 2
                );

            // STEP 4: Add Misc Parts/Labour
                //result.AppendPartUsage(paDoor, paDoor.Environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_PADoorErect), 1, "Per-Door Installation Charge");
                result.AppendPartSchedule(
                    displayComponent: paDoor,
                    schedule: this.WindCodeSettings.GetSimplePropertyValue(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartSchedulePADoorComponent, (PartSchedule)null),
                    scheduleTitle: "Parts and Labour from PA Door Component part schedule",
                    scheduleIsOptional: true
                    );

        }

        private void DoAppendSlidingGlassDoor(MaterialList result, SlidingGlassDoor door)
        {
            // STEP 1: Append Door
                var partUsage = door.Definition.Part.ToPartUsage<OpeningPartUsage>(1, 1.0, door.Definition, door, String.Concat(door.Title, " door"), ObjectInitState.New);
                partUsage.Finish = door.OpeningFinishEffective;
                if (!door.IncludeOpeningInPartsList)
                {
                    partUsage.IsCustomerSuppliedPart = true;
                }
                result.AppendPartUsage(partUsage);
            
            // STEP 2: Append Jambs
                foreach (OpeningSide side in new[] {OpeningSide.Left, OpeningSide.Right})
                {
                    WallEnd openingEnd = side.GetOpeningEnd(door.FaceDirection);
                    double jambBottom = door.GetJambBottomCoordinate(side, GeometryType.AsConstructed);
                    double jambTop = door.GetJambTopCoordinate(side, GeometryType.AsConstructed);

                    if (!double.IsNaN(jambTop) && !double.IsNaN(jambBottom))
                    {
                        result.AppendPartUsage(door, door.JambMaterial, GetMemberLength(Math.Abs(jambTop - jambBottom)), String.Format("{0} {1} Jamb", door.Title, openingEnd));
                    }
                    else
                    {
                        result.AppendError(door, String.Format("Could not get jamb length for {0} jamb", openingEnd));
                    }
                }

                


            // STEP 3: Append girt to window jamb joints
                // TODO: Calculate window to girt joins

            // STEP 4: Add Sliding Glass Door header
                //result.AppendPartUsage(window, window.Building.GirtMaterial, 0, String.Format("{0} PA Door Header", paDoor.Title));

                // DS: Removed, based on feedback in Items to be reviewed - 2016-04-15 / row 18 ("TA also going in for GSD headers not required)
                result.AppendPartSchedule(
                    displayComponent: door,
                    schedule: this.WindCodeSettings.GetSimplePropertyValue(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartSchedulePADoorMullionToGirtJoint, (PartSchedule)null),
                    scheduleTitle: String.Format("{0} Sliding Glass Door Header to Jamb Joints. Header to be cut from waste girts removed from door opening.", door.Title),
                    scheduleIsOptional: true,
                    multiplier: 2
                    );                

            // STEP 4: Append Labour
                // TODO: Change this to part schedule
                //result.AppendPartUsage(window, window.Environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_WindowErect), 1, "Per-Window Installation Charge");
                result.AppendPartSchedule(
                    displayComponent: door,
                    schedule: this.WindCodeSettings.GetSimplePropertyValue(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleWindowComponent, (PartSchedule)null),
                    scheduleTitle: "Parts and Labour from Window/Sliding Glass Door Component part schedule",
                    scheduleIsOptional: true
                    );
        }

        private void DoAppendWindow(MaterialList result, Window window)
        {
            // STEP 1: Get working references
                Building building = window.Building;
                if (building == null)
                    return;

                Validator validator = building.Validator;

            // STEP 1: Append Window
                var partUsage = window.Definition.Part.ToPartUsage<OpeningPartUsage>(1, 1.0, window.Definition, window, String.Concat(window.Title, " window"), ObjectInitState.New);
                partUsage.Finish = window.OpeningFinishEffective;
                if (!window.IncludeOpeningInPartsList)
                {
                    partUsage.IsCustomerSuppliedPart = true;
                }
                result.AppendPartUsage(partUsage);
            
            // STEP 2: Append Trim Angle for support
                // 2a) Determine length of jambs
                    double jambLength = 1800;

                    SheetMetalEngineeringProfile engineering;
                    if (validator != null && validator.TryGetSheetingEngineeringProfile(building, SheetMetalEngineeringSource.WallSheeting, out engineering))
                    {
                        jambLength = Math.Max(engineering.IntermediateSpanSpacingMax, engineering.EndSpanSpacingMax);
                    }

                // 2b) Append jambs
                result.AppendPartUsage(window, window.JambMaterial, GetMemberLength(jambLength, allowCuttingTolerance: false), String.Format("{0} 'Left' Side Jamb (cut to size on-site)", window.Title));
                result.AppendPartUsage(window, window.JambMaterial, GetMemberLength(jambLength, allowCuttingTolerance: false), String.Format("{0} 'Right' Side Jamb (cut to size on-site)", window.Title));

            // STEP 3: Append girt to window jamb joints
                // TODO: Calculate window to girt joins

            // STEP 4: Add Sliding Glass Door header
                if (window.Definition.Class.Id == SlidingGlassDoorSupplierPart.EntityType.CMF_CLASSID)
                {
                    //result.AppendPartUsage(window, window.Building.GirtMaterial, 0, String.Format("{0} PA Door Header", paDoor.Title));
                    result.AppendPartSchedule(
                        displayComponent: window,
                        schedule: this.WindCodeSettings.GetSimplePropertyValue(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartSchedulePADoorMullionToGirtJoint, (PartSchedule)null),
                        scheduleTitle: String.Format("{0} Sliding Glass Door Header to Jamb Joints. Header to be cut from waste girts removed from door opening.", window.Title),
                        scheduleIsOptional: true,
                        multiplier: 2
                        );                
                }

            // STEP 4: Append Labour
                // TODO: Change this to part schedule
                //result.AppendPartUsage(window, window.Environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_WindowErect), 1, "Per-Window Installation Charge");
                result.AppendPartSchedule(
                    displayComponent: window,
                    schedule: this.WindCodeSettings.GetSimplePropertyValue(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleWindowComponent, (PartSchedule)null),
                    scheduleTitle: "Parts and Labour from Window Component part schedule",
                    scheduleIsOptional: true
                    );
        }




        private void DoAppendPortalFrame(MaterialList result, PortalFrame frame)
        {
            Building bld = frame.Building;
            CSectionSteel rafterMaterial = bld.RafterMaterial;

            // Add C-Section steel for rafters
                result.AppendPartUsage(frame, rafterMaterial, GetMemberLength(bld.RafterLength), String.Format("{0} Front Rafter", frame.Title));
                result.AppendPartUsage(frame, rafterMaterial, GetMemberLength(bld.RafterLength), String.Format("{0} Rear Rafter", frame.Title));

            // Add Apex Joint
                result.AppendPartSchedule(frame, bld.WindCode.Settings.GetSimplePropertyValue<PartSchedule>(ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleApexJoint, null), "Apex Joint");

            // Add Apex Tie
                if (frame.IsApexTieFitted)
                {
                    result.AppendPartSchedule(frame, bld.WindCode.Settings.GetSimplePropertyValue<PartSchedule>(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleApexTieToRafterJoint, null), "Apex Tie to Rafter Joint (x2)");
                    result.AppendPartSchedule(frame, bld.WindCode.Settings.GetSimplePropertyValue<PartSchedule>(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleApexTieToRafterJoint, null), "Apex Tie to Rafter Joint (x2)");

                    result.AppendPartUsage(frame, frame.Building.ApexTieMaterial, GetMemberLength(frame.ApexTieLength), String.Format("{0} Apex Tie", frame.Title));
                }

            // Add Cross Bracing
                var building = frame.Building;
                if (frame.Index > 0 && frame.IsKBraceFitted)
                {
                    var purlinPositions = building.FrontMainRoofPurlins;
                    double zDistance = Math.Abs(purlinPositions[purlinPositions.Count - 1].PositionMaxOffset - purlinPositions[0].PositionMinOffset);
                    double xDistance = frame.LeftXCoordinate - frame.LeftNeighbourFrame.RightXCoordinate;
                    double length = Math.Sqrt(Math.Pow(zDistance, 2) + Math.Pow(xDistance, 2));

                    result.AppendPartUsage(building, building.GirtMaterial, GetMemberLength(length, allowCuttingTolerance:false), String.Concat("Bay ", frame.Index, " Front Cross Brace"));
                    result.AppendPartUsage(building, building.GirtMaterial, GetMemberLength(length, allowCuttingTolerance: false), String.Concat("Bay ", frame.Index, " Rear Cross Brace"));

                    result.AppendPartUsage(
                        building,
                        building.Environment.GetEntityAs<Fixing>(
                        Fixing.EntityType.ENTITYID_TekScrewM12x20),
                        purlinPositions.Count * 4 * 2,
                        String.Concat("Bay ", frame.Index, " Cross Brace Fixing")
                    );
                }

            // Add trim angle for fixing wall sheets on outside mounted walls
                if (frame.WallAlignment == WallAlignment.Outside && building.GirtPositions.Count > 0)
                {
                    // Get girt positions and only append trim angle if topmost girt is over 1000mm from apex
                    var topGirtPosition = building.GirtPositions.GetValueAs<GirtPosition>(building.GirtPositions.Count - 1);
                    if ((building.RoofApexHeight - topGirtPosition.CenterYCoordinate) > 1000.0)
                    {
                        // Test to see if any walls pass under the portal frame
                        List<Wall> endwalls = Wall.GetWallsAlongAxis(building, frame.GridlineX, building.GridlineRear, building.GridlineFront, ComponentInterferenceTestType.IntersectsComponent);
                        bool hasFullHeightEndWall = endwalls.Any(wall => (wall.TopHeight == null && wall.ActualTopHeight.IsEQ(building.RoofApexHeight, 100.0)));

                        if (hasFullHeightEndWall)
                        {
                            result.AppendPartUsage(
                                displayComponent: frame, 
                                masterPart: frame.Environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle), 
                                quantity: GetMemberLength(building.Width / 4.0, allowCuttingTolerance:false), 
                                note: "Trim angle for end wall to roof sheet fixing",
                                multiplier: 2
                            );
                        }
                    }
                }


            // Add Column(s) or Raking Beam(s)
                this.DoAppendPortalFrameSupport(result, frame.FrontSupport);
                this.DoAppendPortalFrameSupport(result, frame.RearSupport);

            // Add Mullion(s)
                foreach (var mullion in frame.Mullions.GetValuesAs<Mullion>())
                {
                    this.DoAppendMullion(result, mullion);    
                }

        }


        private void DoAppendPortalFrameSupport(MaterialList result, PortalFrameSupport support)
        {
            CMFEnvironment environment = support.Environment;
            Building bld = support.Building;
            PortalFrame frame = support.SupportPortalFrame;

            bool isLeftRafterToColumnJoin = ((frame.OpenFaceDirection == ModelAxisDirection.Left) &&
                           (support.SupportPosition == ModelAxisDirection.Front))
                          ||
                          ((frame.OpenFaceDirection == ModelAxisDirection.Right) &&
                           (support.SupportPosition == ModelAxisDirection.Rear));

            var columnSupport = support as Column;
            if (columnSupport != null)
            {
                string columnSupportTitle = String.Format("{0} {1}", frame.Title, support.SupportPosition.ToString());

                double height = support.SupportTopYCoordinate - support.SupportBottomYCoordinate;
                result.AppendPartUsage(support, bld.ColumnMaterial, GetSupportMemberLength(height), string.Format("{0} Column", columnSupportTitle));

                // Base Joint
                    result.AppendPartSchedule(support, bld.WindCode.Settings.GetSimplePropertyValue<PartSchedule>(ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleColumnBaseJointStandard, null), "Column to Standard Base Joint");

                // Column to Rafter Joint (Left or Right orientation)
                    if (isLeftRafterToColumnJoin)
                        result.AppendPartSchedule(support, bld.WindCode.Settings.GetSimplePropertyValue<PartSchedule>(ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleKneeJointLeft, null), "Column to Rafter Joint (Red)");
                    else
                        result.AppendPartSchedule(support, bld.WindCode.Settings.GetSimplePropertyValue<PartSchedule>(ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleKneeJointRight, null), "Column to Rafter Joint (Green)");

                // Knee Brace
                    if (columnSupport.IsKneeBraceFitted)
                    {
                        var kneeBraceGeometry = columnSupport.KneeBraceGeometry;
                        result.AppendPartUsage(
                            columnSupport, 
                            kneeBraceGeometry.Profile,
                            GetMemberLength(kneeBraceGeometry.Length, allowCuttingTolerance: false), 
                            string.Format("{0} Knee Brace", columnSupportTitle)
                        );

                        result.AppendPartSchedule(support, this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleKneeBraceToColumnJoint, null), String.Format("{0} Knee Brace to Column Joint", columnSupportTitle));
                        result.AppendPartSchedule(support, this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleKneeBraceToRafterJoint, null), String.Format("{0} Knee Brace to Rafter Joint", columnSupportTitle));
                    }

                // Eave Purlin Joint
                    string eavePurlinJointScheduleName = (frame.IsLastFrame || frame.IsFirstFrame)
                        ? ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleEavePurlinToColumnJointNoJoin
                        : ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleEavePurlinToColumnJointWithJoin;

                    result.AppendPartSchedule(support, this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(eavePurlinJointScheduleName, null), String.Format("{0} Eave Purlin Bracket and Fixings", support.Title));

                // Lateral Bracing
                    DoAppendSupportLateralBracing(result, support, "Column", support);

                // Column Cap/Encasement
                    var columnCapPartUsage = GetColumnCapPartUsages(columnSupport, columnSupport);
                    if (columnCapPartUsage != null)
                    {
                        result.AppendPartUsage(columnCapPartUsage);

                        var rivetPart = support.Environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_PopRivetAl32mm);
                        int rivetRows = (int)Math.Ceiling(Math.Abs(support.SupportTopYCoordinate - support.SupportBottomYCoordinate) / 1500.0) + 1;
                        result.AppendPartUsage(columnSupport, rivetPart, rivetRows * 2, "Column Cap Rivets");
                        result.AppendPartUsage(columnSupport, rivetPart, Math.Ceiling(rivetRows * 2 * C_SHEETING_SCREWS_WASTAGEALLOWANCE), "Additional Rivets");
                    }



            }
            else if (support is RakingBeam)
            {
                double length = support.SupportRightXCoordinate - support.SupportLeftXCoordinate;
                result.AppendPartUsage(support, bld.RakingBeamMaterial, GetMemberLength(length), String.Format("{0} {1} Raking Beam", frame.Title, support.SupportPosition.ToString()));

                // Raking Beam to Rafter Plates Red/Green is the opposite of knee plates
                if (isLeftRafterToColumnJoin)
                    result.AppendPartSchedule(support, bld.WindCode.Settings.GetSimplePropertyValue<PartSchedule>(ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleRakingBeamToRafterJointRight, null), "Raking Beam to Rafter Joint (Green)");
                else
                    result.AppendPartSchedule(support, bld.WindCode.Settings.GetSimplePropertyValue<PartSchedule>(ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleRakingBeamToRafterJointLeft, null), "Raking Beam to Rafter Joint (Red)");

                result.AppendPartSchedule(support, bld.WindCode.Settings.GetSimplePropertyValue<PartSchedule>(ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleRakingBeamToColumnJointLeft, null), "Column to Rafter Joint (Red)");
                result.AppendPartSchedule(support, bld.WindCode.Settings.GetSimplePropertyValue<PartSchedule>(ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleRakingBeamToColumnJointRight, null), "Column to Rafter Joint (Green)");

                result.AppendPartSchedule(
                    displayComponent: support,
                    schedule: this.WindCodeSettings.GetSimplePropertyValue(Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartSchedulePortalFrameRakingBeamComponent, (PartSchedule)null),
                    scheduleTitle: "Parts and Labour from raking beam component part schedule",
                    scheduleIsOptional: true
                    );
            }

        }

        private PartUsage GetColumnCapPartUsages(IEnclosableWallSupport support, Component displayComponent, Component contextComponent = null, String note = null)
        {
            if (support == null)
                return null;

            if (support.CapType != WallSupportCapType.Capped && support.CapType != WallSupportCapType.Encased)
                return null;

            if (support.WallSupportProfile == null || support.WallSupportProfile.ProfileOverallDepth == null)
                throw new Exception("Support passed to GetColumnCapPartUsages had no WallSupportProfile or ProfileDepth set. Cannot determine correct size column cap flashing");

            var building = support.Building;
            var environment = building.Environment;

            CFlashing columnCapPart = GetColumnCapPart(environment, support.WallSupportProfile.ProfileOverallDepth.Value);
            if (columnCapPart == null)
                throw new Exception(String.Format("Could not get Column Cap part for {0}", support));

            int multiplier = (support.CapType == WallSupportCapType.Encased) ? 2 : 1;
            if (string.IsNullOrEmpty(note))
            {
                note = (support.CapType == WallSupportCapType.Capped) ? "{0} column cap (for open side of column)" : "{0} column caps (encasement) for both sides of column";
                note = String.Format(note, (displayComponent != null) ? displayComponent.Title : "(Unknown Component)");
            }

            FlashingPartUsage result = columnCapPart.ToPartUsage<FlashingPartUsage>(
                multiplier: multiplier, 
                quantity:GetMemberLength(support.SupportTopYCoordinate - support.SupportBottomYCoordinate), 
                displayComponent: displayComponent, 
                note:note,
                contextComponent: contextComponent
            );
            result.Finish = support.CapFinish;

            return result;
        }


        private void DoAppendSupportLateralBracing(MaterialList result, ISupport support, string supportBaseTitle, Component displayComponent = null)
        {
            // STEP 1: Validate arguments
                if (displayComponent == null)
                {
                    displayComponent = support as Component;
                }

                var building = support.Building;
                if (building == null)
                {
                    result.AppendError(displayComponent, string.Format("Could not append lateral bracing for {0}. Unable to get building reference for support", supportBaseTitle));
                    return;
                }


            // STEP 2: No need for lateral bracing if support is at wall corner (it will either 
            //         be at the end of a single wall, in which case lateral bracing cannot be 
            //         fitted), or at an intersection of two perpendicular walls, in which case 
            //         lateral bracing is not required.
                var wallCorner = WallCorner.GetWallCornerAt(building, support.SupportOriginXGridline, support.SupportOriginZGridline);
                if (wallCorner != null && wallCorner.Support == support)
                {
                    return;
                }


            // STEP 3: Determine whether any walls run past support
                List<Wall> walls = Wall.GetWallsAt(building, support.SupportOriginZGridline, support.SupportOriginXGridline);
                if (walls.Count <= 0)
                {
                    // ABORT: Nothing to do
                    return;
                }
                    

            // STEP 4: Get Girt Count
                int girtCount = 0;
                HashSet<WallSpan> wallSpansProcessed = new HashSet<WallSpan>();
                
                // TODO: Consider check for walls on different axes? (shouldn't happen however, since previous check for wall corner should find such situations)
                foreach (Wall wall in walls)
                {
                    WallSpan wallSpan = wall.WallSpan;
                    if (wallSpan == null || wallSpansProcessed.Contains(wallSpan))
                        continue;

                    // Add count of real girts from wallSpan
                    girtCount += wallSpan.Girts.GetValuesAs<Girt>().Count(girt => !girt.IsFixedFraming);

                    wallSpansProcessed.Add(wallSpan);
                }
                

            // STEP 4: Determine whether any lateral bracing needs to be added
                // 4a) "Braces Per Column" rule (based on building  height)
                    BuildingColumnLateralBracingSchedule columnLateralBraceCondition = Condition.EvaluateFirstMatch(
                        building.WindCode.Settings.MainBuildingColumnLateralBracingSchedule.GetValuesAs<BuildingColumnLateralBracingSchedule>(),
                        building
                        );

                // 4b) "Braces Per Girt X Upright" rule, based on Building Span and Bay Size
                    BuildingPurlinAndGirtLateralBracingSchedule girtsLateralBraceCondition = Condition.EvaluateFirstMatch(
                        building.WindCode.Settings.MainBuildingGirtPurlinLateralBracingSchedule.GetValuesAs<BuildingPurlinAndGirtLateralBracingSchedule>(),
                        building
                        );

                // 4c) Combine Rules with overlap (i.e. take larger number of braces specified by either rule)
                    int lateralBraceCountByRafterRule = (columnLateralBraceCondition != null) ? columnLateralBraceCondition.LateralBracingCount : 0;

                    int lateralBraceCountByPurlinsRule = (girtsLateralBraceCondition != null)
                        ? (int)Math.Ceiling((double)girtCount / (double)girtsLateralBraceCondition.LateralBracingRatio)
                        : 0;

                    int lateralBraceCount = Math.Max(lateralBraceCountByRafterRule, lateralBraceCountByPurlinsRule);

                // 4d) ABORT if no need to continue
                    if (lateralBraceCount == 0)
                    {
                        // NOTHING TO DO
                        return;
                    }

            // STEP 5: Determine type of lateral brace to add
                double profileDepth = double.NaN;
                IWallSupport wallSupport = support as IWallSupport;
                if (wallSupport != null && wallSupport.WallSupportProfile != null && wallSupport.WallSupportProfile.ProfileOverallDepth != null)
                {
                    profileDepth = wallSupport.WallSupportProfile.ProfileOverallDepth.Value;
                }
                if (double.IsNaN(profileDepth) || profileDepth.IsEqualToModelDimension(0.0))
                {
                    profileDepth = building.ColumnMaterial.ProfileDepth;
                }
                Part lateralBracePart = GetLateralBracePart(building.Environment, profileDepth);

            // STEP 6: Append lateral bracing
                if (lateralBracePart != null)
                {
                    result.AppendPartUsage(
                        displayComponent: displayComponent,
                        masterPart: lateralBracePart,
                        quantity: lateralBraceCount,
                        note: String.Format("{0} Lateral Bracing", supportBaseTitle)
                        );
                }
                else if ((double.IsNaN(profileDepth) || profileDepth.IsEqualToModelDimension(0.0)))
                {
                    result.AppendError(
                        (support as Component ?? building),
                        string.Format(
                            "Could not add {0} lateral brace parts. Unable to determine correct lateral brace part because it was not possible to determine the correct profile size for the upright (are all column and mullion sizing rules correctly configured in the wind code?)", 
                            lateralBraceCount
                        )
                    );                    
                }
                else
                {
                    result.AppendError(
                        (support as Component ?? building), 
                        string.Format(
                            "Could not add {0} lateral brace parts. Unable to determine correct lateral brace part. (Are lateral brace parts configured in the parts inventory?", 
                            lateralBraceCount
                        )
                    );
                }

            // STEP 5: Add screws for lateral brace
                Part screwPart = building.Environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20);
                int screwCount = lateralBraceCount*LATERAL_BRACE_SCREWCOUNT;
                if (screwPart != null)
                {
                    result.AppendPartUsage(
                        displayComponent: displayComponent,
                        masterPart: screwPart,
                        quantity: screwCount,
                        note: String.Format("Screws for {0} lateral brace(s)", lateralBraceCount)
                        );
                } 
                else
                {
                    result.AppendError(
                        (support as Component ?? building),
                        string.Format("Could get part details for lateral brace fixings (TekScrewM12x20). Unable to add {0} fixings for lateral braces in this upright.", screwCount)
                    );               
                }
        }


        private void DoAppendAwningFrame(MaterialList result, AwningFrame frame)
        {
            var building = frame.Building;
            var awning = frame.ParentAwning;
            var portalFrame = frame.ParentFrame;

            // STEP 1: Append Rafter
                result.AppendPartUsage(
                    frame, 
                    building.AwningRafterMaterial,
                    GetMemberLength(awning.RafterLength), 
                    String.Format("{0}, Frame #{1} Rafter", awning.Title, portalFrame.Index + 1)
                );

            // STEP 2: Append Support and Support to Rafter Joint
                if (frame.Support is AwningColumn)
                {
                    // Awning Column
                    var supportNative = (AwningColumn) frame.Support;
                    result.AppendPartUsage(
                        frame, 
                        building.AwningColumnMaterial,
                        GetMemberLength(Math.Abs(supportNative.SupportTopYCoordinate - supportNative.SupportBottomYCoordinate), allowCuttingTolerance:false), 
                        String.Format("{0}, Frame #{1} Column", awning.Title, portalFrame.Index + 1)
                    );

                    // Awning Column to Rafter Joint
                    result.AppendPartSchedule(
                        displayComponent:frame, 
                        schedule:this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleAwningColumnToRafterJoint, null), 
                        scheduleTitle:"Awning Column to Rafter Joint"
                    );

                    // Awning Column Base Joint
                    result.AppendPartSchedule(
                        displayComponent: frame,
                        schedule: this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleAwningColumnBaseJointStandard, null),
                        scheduleTitle: "Awning Column Base Joint"
                    );

                    // Awning Column Cap
                    var columnCapPartUsage = GetColumnCapPartUsages(supportNative, frame);
                    if (columnCapPartUsage != null)
                    {
                        result.AppendPartUsage(columnCapPartUsage);

                        var rivetPart = supportNative.Environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_PopRivetAl32mm);
                        int rivetRows = (int)Math.Ceiling(Math.Abs(supportNative.SupportTopYCoordinate - supportNative.SupportBottomYCoordinate) / 1500.0) + 1;
                        result.AppendPartUsage(frame, rivetPart, rivetRows * 2, "Column Cap Rivets");
                        result.AppendPartUsage(frame, rivetPart, Math.Ceiling(rivetRows * 2 * C_SHEETING_SCREWS_WASTAGEALLOWANCE), "Additional Rivets");
                    }
                } 
                else if (frame.Support is AwningRakingBeam)
                {
                    // Awning Raking Beam
                    var supportNative = (AwningRakingBeam)frame.Support;
                    result.AppendPartUsage(
                        frame,
                        building.AwningRakingBeamMaterial,
                        GetMemberLength(Math.Abs(supportNative.SupportRightXCoordinate - supportNative.SupportLeftXCoordinate)),
                        String.Format("{0}, Frame #{1} Raking Beam", awning.Title, portalFrame.Index + 1)
                    );

                // Awning Raking Beam to Rafter Joint
                    // TODO: Add parts for raking beam to rafter joint
                    
                }

            // STEP 4: Append Rafter to main building joint
                if (frame is BarnAwningFrame)
                {
                    result.AppendPartSchedule(frame, this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleBarnAwningRafterToMainBuildingJoint, null), "Barn Awning to Main Building Joint");
                }
                else
                {
                    result.AppendPartSchedule(frame, this.WindCodeSettings.GetSimplePropertyValue<PartSchedule>(ForeSite.Designer.WindCode.WindCodeSettings.EntityType.PROPNAME_PartScheduleStandardAwningRafterToMainBuildingJoint, null), "Standard Awning to Main Building Joint");
                }


            // STEP 5: Append Awning Frame Mullions
                foreach (Mullion mullion in frame.Mullions.GetValuesAs<Mullion>())
                {
                    this.DoAppendMullion(result, mullion);
                }
        }
    }
}
