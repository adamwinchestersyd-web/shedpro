using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingModel.CMFSchema;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingFormatting
{
    public sealed class StandardFormatter2010 : Formatter
    {
        public StandardFormatter2010(WindCode.WindCode windCode) 
            : base(windCode)
        {
            
        }



        public override void FormatBuilding(Building target)
        {
            // STEP 1: Apply wind code dependent properties
                target.RefreshPropertiesFromWindCode();
            
            // STEP 2: Format Awning Roof Pitch
                target.AwningRoofPitchDegrees = (target.ContainsEnclosedAwning)
                    ? (int)target.WindCode.Settings.AwningEnclosedRoofPitch
                    : (int)target.WindCode.Settings.AwningOpenRoofPitch;

            // STEP 3: Format and Equalise Bays
                // 3a) Format Portal Frames (ensure first and last frames at correct offsets)
                    foreach (var portalFrame in target.Frames.GetValuesAs<PortalFrame>())
                    {
                        FormatPortalFrame(portalFrame);
                    }

                // 3b) Equalise unlocked bays
                    this.EqualizeBays(target);

            // STEP 4: Format Building Engineering Class
                bool isMinimumSheeted = this.IsPercentageOfSidePerimeterWallSheeted(target, 0.25, includeAwningPerimeter:true);

                target.SetSimplePropertyValue(
                    Building.EntityType.PROPNAME_EngineeringClass,
                    (isMinimumSheeted)
                        ? BuildingEngineeringClass.EnclosedBuilding
                        : BuildingEngineeringClass.OpenBuilding
                    );


            // STEP 4b: Format Building Default RAD height
                if (target.RadDefaultHeightMode == BuildingRadDefaultHeightMode.AutomaticSize)
                {
                    double headClearanceRequiredForFullHeightDoor = RadSupplierPart.GetTopClearanceDefault(
                        target.Domain, 
                        new ModelSpan(ModelAxis.Y, 0.0, target.Height)
                    );
                    target.RadDefaultHeight = (target.Height - headClearanceRequiredForFullHeightDoor);
                }

            // STEP 5: Format Floor Sections / Set lowest ground plane height based on thickest floor section
                this.FormatFloorSections(target);
  
            // STEP 6: Format SideWalls
                foreach (var sideWall in target.Walls.GetValuesAs<SideWall>())
                {
                    FormatSideWall(sideWall);
                }

            // STEP 7: Format End Walls
                foreach (var endWall in target.Walls.GetValuesAs<EndWall>())
                {
                    FormatEndWall(endWall);
                }

            // STEP 8: Format Wall Corners
                // 8a) Pass 1: Clean up unsued corners and ensure wall supports are created 
                //             where needed at corners
                    var wallCorners = target.WallCorners.ToArray<WallCorner>();
                    foreach (var wallCorner in wallCorners)
                    {
                        // 8a) Clean up unused wall corners
                            if (WallCorner.TryRemoveUnusedWallCorner(wallCorner))
                            {
                                continue;
                            }

                        // 8b) Create and position support
                        wallCorner.FormatSupport();
                    }

                // 8b) Pass 2: Set sheeting and position offsets for walls joined to wall corners
                    foreach (var wallCorner in target.WallCorners.GetValuesAs<WallCorner>())
                    {
                        wallCorner.FormatWallOffsets();
                    }

            // STEP 9: Format Wall Supports
                // 9a) Ensure that bottom floor section reference is up to date for each support. This 
                //     will in turn ensure that calls to any FloorSection.FindSupportsAbove() method 
                //     will return up-to-date results
                foreach (var wallSupport in WallSupportSchema.GetBuildingWallSupports(target))
                {
                    WallSupportSchema.EnsureBottomFloorSection(wallSupport);
                }

            // STEP 10: Format Openings and Wall Spans
            // 10a) Remove empty wall spans
                    // NOTE: This is included as there is currently (3 Jan 2017) a bug where WallSpans are 
                    //       not being removed when empty after certain building modifications (due to walls count 
                    //       returning more than zero, but containing "deleted" walls)
                    WallSpan.RemoveEmptyWallSpans(target);

                // 10b) Side Wall Spans
                    // TODO: Replace this with local copy of WallSpans (wall spans may be added or removed during formatting and this can cause enumeration errors when enumerating the live collection)
                    foreach (var sideWallSpan in target.WallSpans.GetValuesAs<SideWallSpan>())
                    {
                        // Ensure that openings have opening mullions created and are in the correct positions
                        //this.FormatWallSpanOpenings(sideWallSpan, openingsProcessed);
                        this.FormatOpenings(sideWallSpan.Openings.GetValuesAs<Opening>());

                        // Create intermediate mullions as needed
                        this.FormatSideWallSpan(sideWallSpan);

                        // Refresh girt position offset
                        sideWallSpan.RefreshGirtPositionOffset();
                    }

                // 10c) End Wall Spans
                    // TODO: Replace this with local copy of WallSpans (wall spans may be added or removed during formatting and this can cause enumeration errors when enumerating the live collection)
                    foreach (var endWallSpan in target.WallSpans.GetValuesAs<EndWallSpan>())
                    {
                        // Ensure that openings have opening mullions created and are in the correct positions
                        //this.FormatWallSpanOpenings(endWallSpan, openingsProcessed);
                        this.FormatOpenings(endWallSpan.Openings.GetValuesAs<Opening>());

                        // Create intermediate mullions as needed
                        this.FormatEndWallSpan(endWallSpan);

                        // Refresh girt position offset
                        endWallSpan.RefreshGirtPositionOffset();
                    }


            // STEP 11: Clean up unused mullions (mullions may have been un-linked in Step 10)
            var mullions = Mullion.GetAllMullions(target);
                foreach (var mullion in mullions)
                {
                    this.FormatMullion(mullion);
                }

            // STEP 9: Format Openings
                //foreach (var sideWallSpan in target.WallSpans.GetValuesAs<SideWallSpan>())
                //{
                //    this.FormatWallSpanOpenings(sideWallSpan, openingsProcessed);
                //}
                //foreach (var endWallSpan in target.WallSpans.GetValuesAs<EndWallSpan>())
                //{
                //    this.FormatWallSpanOpenings(endWallSpan, openingsProcessed);
                //}


                //foreach (var opening in target.EndWallOpenings.GetValuesAs<Opening>())
                //{
                //    var openingRAD = opening as RAD;
                //    if (openingRAD != null)
                //    {
                //        FormatRAD(openingRAD);
                //    }

                //}

                //foreach (var opening in target.SideWallOpenings.GetValuesAs<Opening>())
                //{
                //    var openingRAD = opening as RAD;
                //    if (openingRAD != null)
                //    {
                //        FormatRAD(openingRAD);
                //    }

                //}

            // STEP 10: apply Cross Bracing
                this.ApplyKBracing(target);


            // STEP 11: Ensure that all on-demand model-data is re-generated for all parts of the building
                // 11a) Building On-Demand Model Data
                    

                // 11b) WallSpan On-Demand Model Data (Ensures that girts collections are up-to date 
                //      after all openings and mullions are positioned)
                    foreach (var wallSpan in target.WallSpans.GetValuesAs<WallSpan>())
                    {
                        this.EnsureWallSpanModel(wallSpan);
                    }

                // 11c) Ensure that bottom floor section reference is up to date for each support. This 
                //     will in turn ensure that calls to any FloorSection.FindSupportsAbove() method 
                //     will return up-to-date results. This is the second time this method is called 
                //     on wall supports. This will ensure that any intermediate mullions created after 
                //     the first call are updated.
                    // TODO: Consider whether to call EnsureBottomFloorSection on demand from WallSupports (i.e. on get of BottomFloorSection property)
                    foreach (var wallSupport in WallSupportSchema.GetBuildingWallSupports(target))
                    {
                        WallSupportSchema.EnsureBottomFloorSection(wallSupport);
                    }

                
        }


        public void EnsureWallSpanModel(WallSpan target)
        {
            // STEP 1: Ensure that dependent parts of the wallspan model have been 
            //         regenerated. This is not cached in-memory data, but any entity-based 
            //         data that will cause change events.

                // Ensuring these are up to date now will prevent change events being raised 
                // during rendering later (causing additional format passes and potential 
                // infinite recursion / endless loops)
                target.RefreshGirtPositionOffset();
                target.RefreshGirts(forceRefresh:false);

                foreach (var opening in target.Openings.GetValuesAs<Opening>())
                {
                    if (opening.AutomaticYTriesToAvoidGirts && (opening.YMode == OpeningPositionMode.Automatic))
                    {
                        opening.FormatY();
                    }
                }

                // Refresh girts again if openings have moved
                target.RefreshGirts(forceRefresh: false);


                var dummy1 = target.GirtsAsSupplied;

                // TODO: Add a mechanism to prevent refreshes to these collections from triggering additional formatting or validation. 
                // However, for now the performance impact should be minimal
                var dummy3 = target.Sheeting;
                var dummy4 = target.SheetingAsSupplied;
        }




        /// <summary>
        /// Applies opening size and position updates to all specified openings.
        /// </summary>
        /// <param name="openings"></param>
        public void FormatOpenings(IEnumerable<Opening> openings)
        {
            // STEP 1: Format automatic vertical positions of openings, prior to calling automatic size etc
                //// TODO: Refactor FormatY method so that it can be called on OpeningCreateArgs. Then move to FormatOpeningGroup() method
                var openingsList = new List<Opening>(openings);
                foreach (var opening in openingsList)
                {
                    opening.FormatY();
                }

            // STEP 2: Group all openings into their parent "OpeningGroups" 
            //         and process each group as a unit.
                OpeningGroupCollection groups = OpeningGroup.GetOpeningGroups(openingsList);

                foreach (OpeningGroup group in groups)
                {
                    this.FormatOpeningGroup(group);
                }

            // STEP 3: Format Y *again* as the opening may now have been moved to a 
            //         new (horizontal) position
                foreach (var opening in openingsList)
                {
                    opening.FormatY();
                }
        }



        /// <summary>
        /// Applies opening size and position updates to all openings within 
        /// the specified opening group. Openings in their default positions 
        /// will be repositioned automatically according to the positions of 
        /// openings and anchors either side of them
        /// </summary>
        /// <param name="group"></param>
        public void FormatOpeningGroup(OpeningGroup group)
        {
            // STEP 1: Ensure openings are all at their finished dimensions and have opening mullions in place
                group.RefreshPositions();

            // STEP 2: Apply calculated position and dimensions to each opening
                foreach (OpeningArgs openingArgs in group.OpeningsByOrder)
                {
                    var openingComponent = openingArgs.ResultOpening;
                    if (openingComponent == null)
                        continue;

                    // 2a) Apply position and size to opening
                        openingArgs.FillOpening(openingComponent);

                    // 2b) Ensure opening mullions (jambs) are up to date
                        openingComponent.FormatOpeningMullions();

                    // 2c) Ensure flashings are up to date
                        openingComponent.FormatFlashings();

                    // 2d) FLAG: Position up to date
                        openingComponent.PositionIsCurrent = true;
                }
        }


        public void FormatMullion(Mullion target, IMullionParent parent = null)
        {
            // STEP 1: Validate arguments / populate working values
                if (target == null)
                    throw new ArgumentNullException("target");

                if (!target.IsRenderable)
                    return;

                if (parent == null)
                    parent = target.Parent as IMullionParent;

                var building = target.Building;
                if (building == null)
                    return;

                var ownerWallSpan = target.OwnerComponent as WallSpan;

            // STEP 2: Determine whether mullion should be removed
                // RULE 1: Clean up all mullions without owners
                    bool cleanupMullion = (target.OwnerComponent == null);

                // RULE 2: Clean up mullions belonging to wall spans that
                //         have been moved away from the mullion's location 
                //         (onto another gridline)
                    if (!cleanupMullion && (ownerWallSpan != null))
                    {
                        cleanupMullion = (ownerWallSpan.AxisGridline != target.SupportOriginXGridline && ownerWallSpan.AxisGridline != target.SupportOriginZGridline);
                    }

                // RULE 3: Clean up mullions belonging to components that 
                //         have been deleted.
                    if (!cleanupMullion)        // Implies target.OwnerComponent != null due to Rule 1 test
                    {
                        cleanupMullion = target.OwnerComponent.State.HasFlag(ObjectState.Deleted);
                    }

            // STEP 3: Set mullion base height
                if (!cleanupMullion && (ownerWallSpan != null))
                {
                    // Get height at mullion location
                    var wallBounds = ownerWallSpan.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);
                    var mullionBounds = target.GetVerticalFaceBounds(wallBounds.HAxis);

                    ModelSpan[] ySpanWall = new ModelSpan[2];
                    double[] hCoordinates = new double[] { mullionBounds.HMin, mullionBounds.HMax };

                    ySpanWall[0] = wallBounds.GetYSpanAt(hCoordinates[0]);
                    ySpanWall[1] = wallBounds.GetYSpanAt(hCoordinates[1]);

                    bool isStubMullion = true;
                    double stubMullionY = double.MaxValue;
                    double stubMullionMaxHeight = double.MinValue;
                    foreach (var wall in ownerWallSpan.Walls.GetValuesAs<Wall>())
                    {
                        var boundsAvailable = wall.GetWallBoundsAvailable(WallBoundsType.Sheeting, GeometryType.AsConstructed);

                        for (int i = 0; i < 2; i++)
                        {
                            if (ySpanWall[i].IsEmpty)
                                continue;

                            var ySpanAvailableBounds = boundsAvailable.GetYSpanAt(hCoordinates[i]);
                            if (ySpanAvailableBounds.IsEmpty) 
                                continue;

                            double stubMullionHeight = (ySpanAvailableBounds.Max - ySpanWall[i].Min);

                            //if ((stubMullionHeight / ySpanAvailableBounds.Length) > Mullion.StubMullionMaximumHeightFraction)
                            if (((building.Height - ySpanWall[i].Min) / building.Height) > Mullion.StubMullionMaximumHeightFraction)
                            {
                                // Mullion would be too tall to be a stub mullion and must continue all the way to the floor
                                isStubMullion = false;
                                break;
                            }

                            stubMullionY = Math.Min(ySpanWall[i].Min, stubMullionY);
                            stubMullionMaxHeight = Math.Max(stubMullionHeight, stubMullionMaxHeight);
                        }

                        if (!isStubMullion)
                            break;
                    }

                    if (isStubMullion && stubMullionMaxHeight < Mullion.StubMullionMinimumHeight)
                    {
                        // Remove stub mullions that are too short
                        cleanupMullion = true;
                    }
                    else if (isStubMullion && stubMullionY < double.MaxValue)
                    {
                        // Apply bottom height value to create a stub mullion
                        target.BottomHeight = stubMullionY;
                        target.BottomHeightMode = ComponentPositionMode.Specified;
                    }
                    else
                    {
                        // Clear bottom height value to create a regular (full height) mullion
                        target.BottomHeight = null;
                        target.BottomHeightMode = ComponentPositionMode.Automatic;
                    }
                }

            // STEP 4: Remove mullion if appropriate
                // D.S. UNSURE as to why this was included? Code below was iterating over mullionParent.Mullions
                //var mullionParent = mullion.Parent as IMullionParent;
                //if (mullionParent == null)
                //{
                //    Debug.Print(String.Format("WARNING: Could not clean up mullion {0}. Could not get a reference to its parent.", NamedCMFObject.GetTitleAndIdentity(mullion)));
                //    continue;
                //}
                if (cleanupMullion)
                {
                    if (parent != null)
                    {
                        int idx;
                        while ((idx = parent.Mullions.IndexOf(target)) > -1)
                        {
                            parent.Mullions.RemoveValue(idx, PropertySetArgs.SystemSpecifiedValue);
                        }                        
                    }

                    target.Delete(commitImmediately: false);

                    return;
                }

            // STEP 5: Align mullion as required
                UpdateIntermediateMullionOffset(target);
        }




        public void UpdateIntermediateMullionOffset(Mullion mullion)
        {
            // TODO: Refactor out the Ying-ness here! (DUPLICATE CODE)

            //This is a simplified version of Support offset adjustment from WallCorner class because we
            //can make some assumptions - styudy the possibility of change this to a static method and
            //wrap the WallCorner version with additional tests around it.

            var ownerWallSpan = mullion.OwnerComponent as WallSpan;
            if (ownerWallSpan == null)
                return;

            var building = ownerWallSpan.Building;
            if (building == null)
                return;


            // STEP 1: Calculate / Update X Offset
                double xOffset;
                switch (mullion.OpenFaceDirection)
                {
                    case ModelAxisDirection.Right:
                    case ModelAxisDirection.Left:
                        // OPTION 1a: Mullion is oriented long-side "parallel" to rafter/portalframe.
                            xOffset = 0.0;
                            break;

                    case ModelAxisDirection.Rear:
                    case ModelAxisDirection.Front:
                        // OPTION 1b: Mullion is oriented "perpendicular" to rafter/portal frame
                            double wallAlignmentOffset = (ownerWallSpan.WallAlignment == WallAlignment.Flush) 
                                ? -(building.RafterProfileBreadth / 2.0)
                                : (building.RafterProfileBreadth / 2.0);

                            switch (ownerWallSpan.WallFaceDirection.ToInverse())
                            {
                                case ModelAxisDirection.Left:
                                    xOffset = wallAlignmentOffset - (mullion.SupportXSize / 2.0);
                                    break;

                                case ModelAxisDirection.Right:
                                    xOffset = -wallAlignmentOffset + (mullion.SupportXSize / 2.0);
                                    break;

                                default:
                                    throw new Exception("Error calculating mullion alignment direction");
                            }
                            break;

                    default:
                        throw new Exception("Invalid mullion facing direction.");
                }
                mullion.SetSimplePropertyValue(Mullion.EntityType.PROPNAME_XOffset, xOffset, PropertySetArgs.SystemSpecifiedValue);

            // STEP 2: Calculate / Update Z Offset
                double zOffset;
                switch (ownerWallSpan.Axis)
                {
                    case ModelAxis.X:
                        switch (ownerWallSpan.AxisGridline.PrimaryWallDirectionEffective)
                        {
                            case ModelAxisDirection.Rear:
                                zOffset = ownerWallSpan.InnerCoordinate - mullion.SupportOriginZGridline.Coordinate + (mullion.SupportZSize / 2.0);
                                //zOffset = initialZOffset + building.GirtDepth;
                                break;

                            case ModelAxisDirection.Front:
                                //zOffset = initialZOffset - (mullion.SupportZSize + building.GirtDepth);
                                zOffset = (ownerWallSpan.InnerCoordinate - (mullion.SupportZSize / 2.0)) - mullion.SupportOriginZGridline.Coordinate;
                                break;

                            default:
                                throw new Exception("Invalid GridlineZ PrimaryWallDirection.");
                        }
                        mullion.SetSimplePropertyValue(Mullion.EntityType.PROPNAME_ZOffset, zOffset, PropertySetArgs.SystemSpecifiedValue);
                        break;

                    case ModelAxis.Z:
                        // Nothing to do
                        //zOffset = initialZOffset - mullion.SupportZSize / 2;
                        break;

                    default:
                        throw new Exception("Invalid Axis.");
                }

        }




        public void ApplyKBracing(Building building)
        {
            bool[] kBracingCandidates = new bool[building.Frames.Count];

            // STEP 1: Process K-Bracing rules to determine which bays should be braced
                // RULE 1: Apply K-Bracing wherever there is a raking beam
                    foreach (var frame in building.Frames.GetValuesAs<PortalFrame>())
                    {
                        if (frame.Index == 0)
                            continue;

                        if (!frame.FrontColumnIsRemoved && !frame.RearColumnIsRemoved) 
                            continue;

                        // Bays either side of frame must be K-Braced
                        kBracingCandidates[frame.Index] = true;
                        if (frame.Index < kBracingCandidates.GetUpperBound(0))
                        {
                            kBracingCandidates[frame.Index + 1] = true;
                        }
                    }

                // RULE 2: Apply K-Bracing to end bays with no end walls
                    // Left End: K-Bracing if neither "side" of the bay is fully sheeted
                    if (GetCoveringWallCount(building, building.LeftBoundingPortalFrame.GridlineX, building.GridlineRear, building.GridlineFront) == 0)
                    {
                        if (
                            building.Frames.Count <= 3      // If a two bay shed had a partition wall down the centre frame, then we would still add k-bracing
                            || (GetCoveringWallCount(building, building.Frames.GetValueAs<PortalFrame>(1).GridlineX, building.GridlineRear, building.GridlineFront) == 0)
                        )
                        {
                            kBracingCandidates[1] = true;
                        }
                    }

                    // Right End: K-Bracing if neither "side" of the bay is fully sheeted
                    if (GetCoveringWallCount(building, building.RightBoundingPortalFrame.GridlineX, building.GridlineRear, building.GridlineFront) == 0)
                    {
                        if (
                            building.Frames.Count <= 3      // If a two bay shed had a partition wall down the centre frame, then we would still add k-bracing
                            || (GetCoveringWallCount(building, building.Frames.GetValueAs<PortalFrame>(building.Frames.Count - 2).GridlineX, building.GridlineRear, building.GridlineFront) == 0)
                        )
                        {
                            kBracingCandidates[building.RightBoundingPortalFrame.Index] = true;
                        }
                    }


                // RULE 3: If less than 50% of both sides are sheeted then apply K-Bracing to 1 in 4 bays
                    if (
                        !IsPercentageOfSidePerimeterWallSheeted(building, 0.50, ModelAxisDirection.Rear, includeAwningPerimeter:true)
                        || !IsPercentageOfSidePerimeterWallSheeted(building, 0.50, ModelAxisDirection.Front, includeAwningPerimeter: true)
                        )
                    {
                        int ratio = 4;
                        int offset = ratio - 1; // Begin at frame 1/bay 0

                        int targetCount = (int)Math.Ceiling(((double)building.Frames.Count - 1.0) / (double)ratio);
                        int currentCount = kBracingCandidates.Count(item => item);      // Determine number of bays already k-braced through other rules

                        // Attempt to evenly distribute remaining k-bracing. Keep running passes over 
                        // all bays (shifting left by one bay) until we have met our quota (targetCount)
                        while (currentCount < targetCount && offset >= 0)
                        {
                            for (int i = ratio - offset; i < kBracingCandidates.Length; i += ratio)
                            {
                                if (kBracingCandidates[i])
                                    continue;

                                currentCount++;
                                kBracingCandidates[i] = true;

                                if (currentCount >= targetCount)
                                    break;
                            }

                            offset--;
                        }
                    }

            // STEP 4: Apply k_Bracing settings to portal frames
                for (int i = 1; i < kBracingCandidates.Length; i++)
                {
                    building.Frames.GetValueAs<PortalFrame>(i).SetSimplePropertyValue(
                        PortalFrame.EntityType.PROPNAME_IsKBraceFitted, 
                        kBracingCandidates[i], 
                        PropertySetArgs.SystemSpecifiedValue
                    );
                }
        }


        public int GetCoveringWallCount(Building building, Gridline axisGridline, Gridline gridline1, Gridline gridline2)
        {
            // STEP 1: Get walls that cover the entire distance
                List<Wall> walls = Wall.GetWallsAlongAxis(building, axisGridline, gridline1, gridline2, ComponentInterferenceTestType.EnclosedByComponent);
                if (walls.Count == 0)
                    return 0;

            // STEP 2: Determine how many walls full height
                return walls.Count(wall => wall.BottomHeight == null && wall.TopHeight == null);
        }



        private bool IsPercentageOfSidePerimeterWallSheeted(Building building, double percentage, ModelAxisDirection sideFilter = ModelAxisDirection.Front | ModelAxisDirection.Rear, bool includeAwningPerimeter = true)
        {
            // Validate Arguments
                ModelAxisDirection[] directions;
                switch (sideFilter)
                {
                    case ModelAxisDirection.Front | ModelAxisDirection.Rear:
                        directions = new[] {ModelAxisDirection.Front, ModelAxisDirection.Rear};
                        break;

                    case ModelAxisDirection.Front:
                        directions = new[] { ModelAxisDirection.Front };
                        break;

                    case ModelAxisDirection.Rear:
                        directions = new[] { ModelAxisDirection.Rear };
                        break;

                    default:
                        throw new ArgumentOutOfRangeException("sideFilter", "At least one side (front or back) must be specified for IsPercentageOfSidePerimetreWallSheeted() method");
                }

            // STEP 1: Determine total count of side perimeter wall panels
                int perimeterPanelsCount = (building.Frames.Count - 1) * directions.Length;

            // STEP 2: Count sheeted "panels" and quit when we have enough to RETURN true
                int sheetedCount = 0;
                for (int i = 0; i < building.Frames.Count - 1; i++)
                {
                    var leftPortalFrame = building.Frames.GetValueAs<PortalFrame>(i);
                    var rightPortalFrame = building.Frames.GetValueAs<PortalFrame>(i + 1);
                    var leftGridline = leftPortalFrame.GridlineX;
                    var rightGridline = rightPortalFrame.GridlineX;

                    if (leftGridline == null || rightGridline == null)
                        continue;


                    foreach (var direction in directions)
                    {
                        // Check sheeted bays count in main building
                        List<Wall> mainWalls = Wall.GetWallsAlongAxis(building, building.GetBoundingGridline(direction), leftGridline, rightGridline, ComponentInterferenceTestType.EnclosedByComponent);
                        if (IsOneFullySheeted(mainWalls))
                        {
                            sheetedCount++;
                            // Awnings on this side on this bay will not count towards limit
                        }
                        else if (includeAwningPerimeter)
                        {
                            // Check sheeted bays count in awning
                            var leftAwning = leftPortalFrame.GetAwning(direction);
                            var rightAwning = rightPortalFrame.GetAwning(direction);

                            // Determine which awning passes between the two frames
                            Awning awning;
                            if (leftAwning != null && rightAwning != null)
                            {
                                // We need to determine which awning passes between the bays
                                if (leftAwning.RightFrameIndex > leftPortalFrame.Index)
                                    awning = leftAwning;        // stepped awning and left awning extends to wider awning beginning at right frame
                                else if (rightAwning.LeftFrameIndex < rightPortalFrame.Index)
                                    awning = rightAwning;       // stepped awning and right awning extends to wider awning ending at left frame
                                else
                                    awning = null;      // We are at a one-bay gap between two awnings                                
                            }
                            else if (leftAwning != null)
                            {
                                awning = leftAwning;
                            }
                            else if (rightAwning != null)
                            {
                                awning = rightAwning;
                            }
                            else
                            {
                                awning = null;
                            }

                            // Test awning perimeter in this bay for sheeting
                            if (awning != null)
                            {
                                List<Wall> awningWalls = Wall.GetWallsAlongAxis(building, awning.GridlineOuter, leftGridline, rightGridline, ComponentInterferenceTestType.EnclosedByComponent);
                                if (IsOneFullySheeted(awningWalls))
                                {
                                    sheetedCount++;
                                }
                            }                            
                        }
                    }

                    if ((sheetedCount * 100 / perimeterPanelsCount)  >= (percentage * 100))
                    {
                        return true;
                    }
                }

            // RETURN: Minimum percentage not matched
            return false;
        }

        private bool IsOneFullySheeted(IList<Wall> walls)
        {
            for (int index = 0; index < walls.Count; index++)
            {
                if (IsFullySheeted(walls[index]))
                {
                    return true;
                }
            }
            return false;
        }

        private bool IsFullySheeted(Wall wall)
        {
            return (wall.TopHeight == null) && (wall.BottomHeight == null);
        }



        //private void FormatWallOpenings(Wall wall)
        //{
        //    foreach (var opening in wall.Openings.GetValuesAs<Opening>())
        //    {
        //        FormatOpening(opening);
        //    }
        //}


        //private void FormatOpening(Opening opening)
        //{
            
        //}





        public void FormatEndWall(EndWall target)
        {
            // ABORT: If not possible to continue
            if (!target.IsRenderable)
                return;

            #region Formatting
            //// PROCEDURE 1: Force wall alignment to Flush upon addition of RAD
            //    foreach (var opening in target.Openings.GetValuesAs<RAD>())
            //    {
            //        // We have found at least one RAD. Set the wall to flush alignment
            //        target.WallAlignment = WallAlignment.Flush;

            //        // NOTE: Without access to the environment to flag a batch edit, this seems to throw the program into an endless loop. Have placed this code in the OpeningAddCommand for now.
            //        break;
            //    }

            // Force all gable infills to be flush aligned
            if (target is GableInfill)
            {
                target.WallAlignment = WallAlignment.Flush;
            }

            #endregion
        }


        /// <summary>
        /// Format portal frame, based on state of properties. This method primarily sets 
        /// offsets for first and last frames in a building. This method will be moved to 
        /// the Building Formatter when available.
        /// </summary>
        public void FormatPortalFrame(PortalFrame target)
        {
            // STEP 1: ABORT if nothing to do
                if (!target.IsRenderable)
                    return;

                var building = target.Building;
                //if (building == null || target.IsReading) 
                //    return;

            // STEP 2: Determine whether this portal frame is the first/last frame and calculate appropriate 
            //         offset based on wall alignment
                GridDimension frameToEdgeDimension = null;
                double offset = 0.0;

                if (target.Index == 0)
                {
                    frameToEdgeDimension = building.Grid.GetDimensionInstance(building.GridlineLeft, target.GridlineX, DimensionEndType.Fixed, DimensionEndType.Movable, null);
                    offset = (target.WallAlignment == WallAlignment.Outside) 
                        ? building.GirtDepth 
                        : 0;
                }

                if(target.Index == building.Frames.Count - 1) 
                {
                    frameToEdgeDimension = building.Grid.GetDimensionInstance(target.GridlineX, building.GridlineRight, DimensionEndType.Movable, DimensionEndType.Fixed, null);
                    offset = (target.WallAlignment == WallAlignment.Outside) 
                        ? building.Length - building.GirtDepth - building.FramingProfileBreadth 
                        : building.Length - building.FramingProfileBreadth;
                }

            // STEP 3: Apply offset, but ensure that edge of shed is not moved by temporarily 
            //         unlocking the small "offset" dimension between the portal frame's 
            //         gridline and the edge of the building.
                if (frameToEdgeDimension != null && !target.Offset.IsEQ(offset, ModelPoint.EqualityTolerance))
                {
                    building.Grid.SetDimensionLocked(frameToEdgeDimension, false, PropertySetArgs.SystemSpecifiedValue);
                    target.Offset = offset;
                    building.Grid.SetDimensionLocked(frameToEdgeDimension, true, PropertySetArgs.SystemSpecifiedValue);
                }

            // STEP 4: If there is an awning frame at either end of the portal frame *and* 
            //         there is an end wall then we will set the wall alignment to flush aligned
                if (target != building.LeftBoundingPortalFrame && target != building.RightBoundingPortalFrame)
                {
                    if (HasEndWallIntoAwning(target, ModelAxisDirection.Front) || HasEndWallIntoAwning(target, ModelAxisDirection.Rear))
                    {
                        target.WallAlignment = WallAlignment.Flush;
                    }
                }


            // STEP 5: Set Apex Tie
                bool frameHasApexTie = building.ApexTieMaterial != null;
                if (frameHasApexTie)
                {
                    // Building requires apex ties - check to see whether this frame requires one
                    List<Wall> walls = Wall.GetWallsAlongAxis(building, target.GridlineX, building.GridlineRear, building.GridlineFront, ComponentInterferenceTestType.EnclosedByComponent);
                    int fullHeightWallCount = walls.Count(wall => wall.BottomHeight == null);

                    frameHasApexTie = (fullHeightWallCount == 0);   // If a wall runs the full length of the frame then there is no need for an apex tie
                }
                target.SetSimplePropertyValue(PortalFrame.EntityType.PROPNAME_IsApexTieFitted, frameHasApexTie, PropertySetArgs.SystemSpecifiedValue);


            // Due to current issues with GridDimension code (specifically IsLockedImplicitly) the following approach did not work! (it should work!)
            /*
            if (portalFrame.Building == null)
                return;

            GridDimension offsetDimension = null;
            double offset = portalFrame.WallAlignment == WallAlignment.Outside ? Building.GirtHeight + ((portalFrame.RightXCoordinate - portalFrame.LeftXCoordinate) / 2) : 0;

            if (portalFrame.Index == 0)
                offsetDimension = portalFrame.Building.Grid.GetDimensionInstance(portalFrame.Building.GridlineLeft, portalFrame.GridlineX, DimensionEndType.Fixed, DimensionEndType.Movable, null);
            else if (portalFrame.Index == Building.Frames.Count - 1)
                offsetDimension = portalFrame.Building.Grid.GetDimensionInstance(portalFrame.GridlineX, portalFrame.Building.GridlineRight, DimensionEndType.Movable, DimensionEndType.Fixed, null);

            if (offsetDimension == null) return;


            var cmd = new GridDimensionLengthSetCommand("Change Distance from End Portal Frame to Edge of Shed", "", offsetDimension, offset, true, PropertySetArgs.UserSpecifiedValue);
            cmd.Execute();
             */

            var frontColumn = target.FrontSupport as Column;
            if (frontColumn != null)
                this.FormatColumn(frontColumn);

            var rearColumn = target.RearSupport as Column;
            if (rearColumn != null)
                this.FormatColumn(rearColumn);
        }


        private void FormatColumn(Column target)
        {
            // ABORT: If not possible to continue
            if (!target.IsRenderable)
                return;

            var building = target.Building;
            bool columnHasKneeBrace = building.KneeBraceMaterial != null;

            if (columnHasKneeBrace)
            {
                int direction = (int)target.SupportPosition.ToInverse().GetAxisIncrement();

                // Get the next gridline *inside* the shed from the support position
                Gridline gridline1;
                Gridline gridline2;
                if (direction > 0)
                {
                    gridline1 = target.SupportOriginZGridline;
                    gridline2 = target.Building.Grid.GridlinesZ.GetValueAs<Gridline>(target.SupportOriginZGridline.Index + direction);
                }
                else
                {
                    gridline1 = target.Building.Grid.GridlinesZ.GetValueAs<Gridline>(target.SupportOriginZGridline.Index + direction);
                    gridline2 = target.SupportOriginZGridline;
                }

                // Find any walls running past the support
                var walls = Wall.GetWallsAlongAxis(building, target.SupportOriginXGridline, gridline1, gridline2, ComponentInterferenceTestType.EnclosedByComponent);
                int fullHeightWallCount = walls.Count(wall => wall.BottomHeight == null);

                columnHasKneeBrace = (fullHeightWallCount == 0);
            }

            target.SetSimplePropertyValue(Column.EntityType.PROPNAME_IsKneeBraceFitted, columnHasKneeBrace, PropertySetArgs.SystemSpecifiedValue);
        }


        private bool HasEndWallIntoAwning(PortalFrame targetFrame, ModelAxisDirection awningOrientation)
        {
            Awning awning = targetFrame.GetAwning(awningOrientation);
            if (awning == null)
                return false;

            Gridline awningFrontGridline = (awningOrientation == ModelAxisDirection.Front) ? awning.GridlineOuter : awning.GridlineInner;
            Gridline awningRearGridline = (awningOrientation == ModelAxisDirection.Front) ? awning.GridlineInner : awning.GridlineOuter;

            List<Wall> walls = Wall.GetWallsAlongAxis(targetFrame.Building, targetFrame.GridlineX, awningRearGridline, awningFrontGridline, ComponentInterferenceTestType.IntersectsComponent);

            return walls != null && walls.Count > 0;
        }


        public bool FormatSideWall(SideWall target)
        {
            //DEBUG
            //return true;

            // Abort validation if wall is not yet fully initialised (valid building reference, both 
            // ends initialised etc)
            if (!target.IsRenderable)
                return true;

            var environment = target.Environment;

            Command command = null;
            SequenceCommand seqCommand = new SequenceCommand("SideWallFormattingSequence", "Sequence for formatting SideWall", environment, true);
            PropertySetArgs propSetArgs = PropertySetArgs.SystemSpecifiedValue;// | PropertySetArgs.BypassValidation;

            //Check to see if the side wall is the only wall referenceing the GridlineZ, and if it is, change
            //the Gridline's Primary wall direction to match the sidewall's facing direction
            Building bld = target.Parent as Building;
            bool gridlineZRefencedByOtherWalls = false;

            IList<EntityReferenceInfo> wallCornerRefs = target.AxisGridline.References.GetReferencesByType(
                target.Environment.Classes[WallCorner.EntityType.CMF_CLASSID]
            );
            foreach (var reference in wallCornerRefs)
            {
                if (reference.SourceEntity != target.End1WallCorner && reference.SourceEntity != target.End2WallCorner)
                {
                    gridlineZRefencedByOtherWalls = true;
                    break;
                }
            }

            if (
                    !gridlineZRefencedByOtherWalls &&
                    (target.AxisGridline.PrimaryWallDirection != target.WallFaceDirection) &&
                    target.AxisGridline.PrimaryWallDirectionModifiable
                )
            {
                command = new CMFSimplePropertySetCommand("SetProperty",
                                                          "Change Gridline Primary Wall Direction",
                                                          target.AxisGridline as Entity,
                                                          Gridline.EntityType.PROPNAME_PrimaryWallDirection,
                                                          target.WallFaceDirection,
                                                          propSetArgs);

                Command.ExecuteCommandAndAddToSequence(command, seqCommand);
            }

            //Wrap up the sequence command
            if ((seqCommand.CommandsCount > 0) && (environment != null) && (environment.CommandQueue != null))
            {
                environment.CommandQueue.AddCommand(seqCommand);
            }

            return true;
        }





        /// <summary>
        /// Format Floor Sections / Set lowest ground plane height based on 
        /// thickest floor section
        /// </summary>
        /// <param name="target"></param>
        private void FormatFloorSections(Building target)
        {
            // STEP 1: Identify candidate floor section regions and Determine unmatched floor 
            //         sections (floor sections that don't line up with a valid region)
                // 1a) Regions and existing  (matched) floor sections
                    var regions = target.GetFloorSectionRegions();

                // 1b) Find "orphaned" floor sections that do not match any regions + remove duplicate floor sections 
                    var unmatchedFloors = target.FloorSections.GetValuesEntitiesIndexByIdAs<FloorSection>();
                    for (int i = 0; i < regions.Count; i++)
                    {
                        var region = regions[i];
                        if (region.CurrentSectionComponents == null)
                        {
                            // There are no floors in the region
                            continue;                        
                        }

                        if (region.CurrentSectionComponents.Length > 1)
                        {
                            // Determine which floor to keep by sorting floors into descending order
                            Array.Sort(region.CurrentSectionComponents, FloorSection.ReversePriorityComparer);

                            for (int floorMatchIdx = 1; floorMatchIdx < region.CurrentSectionComponents.Length; floorMatchIdx++)
                            {
                                var floor = region.CurrentSectionComponents[floorMatchIdx];
                                new FloorSectionRemoveCommand(
                                    "Merge Floors: Remove Duplicate(s)",
                                    "Join multiple overlapped floor sections by removing duplicates based on priority",
                                    target,
                                    floor
                                ).Execute();

                                unmatchedFloors.Remove(floor.Id);
                            }
                        }

                        // Remove last remaining floor from unmatched list
                        unmatchedFloors.Remove(region.CurrentSectionComponents[0].Id);
                    }

                //SequenceCommand sequence = new SequenceCommand("Format Floors: Merge and Split", "Create, Remove, Split and Join sections of floor according to building layout", target.Environment, executeInBatch:true);

            // STEP 2: Determine whether unmatched floor sections require splitting
                List<FloorSection> floorsRemoved = new List<FloorSection>(unmatchedFloors.Count);
                foreach (var floorSection in unmatchedFloors.Values)
                {
                    bool removeCommandAdded = false;
                    double floorTopYOffset = 0.0;
                    double? floorGroundYOffset = null;
                    FloorSupplierPart floorDefinition = null;

                    foreach (var region in regions)
                    {
                        if (region.CurrentSectionComponents != null)
                        {
                            // This region already has a correctly aligned floor section
                            continue;
                        }
                            

                        if (!floorSection.Anchors.InterferesWithAnchors(
                                region.Anchors, 
                                ComponentInterferenceTestType.EnclosesComponent, 
                                ComponentInterferenceTestMethod.ByBoundingGridlines, 
                                ModelAxis.X | ModelAxis.Z
                                )
                            )
                            continue;

                        if (!removeCommandAdded)
                        {
                            floorTopYOffset = floorSection.TopYOffset;
                            floorGroundYOffset = floorSection.GroundYOffset;
                            floorDefinition = floorSection.Definition;

                            new FloorSectionRemoveCommand(
                                "Split and Remove Floor",
                                "Split floor section into smaller sections, removing the original floor",
                                target,
                                floorSection
                            ).Execute();

                            removeCommandAdded = true;
                        }

                        new FloorSectionCreateCommand(
                            "Split Floor: Create new section", 
                            "Create a new part-section, splitting a previous floor section into multiple parts", 
                            target, 
                            new FloorSectionCreateCommandArgs(
                                region.Anchors.Clone(false), 
                                floorDefinition, 
                                floorTopYOffset, 
                                floorGroundYOffset
                            )
                        ).Execute();

                    }
                    if (removeCommandAdded)
                    {
                        floorsRemoved.Add(floorSection);
                    }
                }
                foreach (var floor in floorsRemoved)
                {
                    unmatchedFloors.Remove(floor.Id);
                }

            // STEP 3: Determine whether unmatched floor sections require joining
                foreach (var region in regions)
                {
                    if (region.CurrentSectionComponents != null)
                    {
                        // This region already has a correctly aligned floor section
                        continue;
                    }


                    int removeCount = 0;
                    double floorTopYOffset = double.MaxValue;
                    double? floorGroundYOffset = null;
                    FloorSupplierPart floorDefinition = null;

                    floorsRemoved = new List<FloorSection>(unmatchedFloors.Count);
                    foreach (var floorSection in unmatchedFloors.Values)
                    {
                        if (!region.Anchors.InterferesWithAnchors(
                                floorSection.Anchors,
                                ComponentInterferenceTestType.EnclosesComponent,
                                ComponentInterferenceTestMethod.ByBoundingGridlines,
                                ModelAxis.X | ModelAxis.Z
                                )
                            )
                            continue;

                        // Region completely encloses floor section
                        removeCount++;

                        new FloorSectionRemoveCommand(
                            "Merge Floors",
                            "Join multiple floor sections with a new, single floor section, removing the original smaller sections",
                            target,
                            floorSection
                        ).Execute();
                        floorsRemoved.Add(floorSection);

                        // Determine best properties to apply to new "merged" floor
                            // Floor Top Y: Use smallest "step down" (highest section)
                            floorTopYOffset = Math.Min(floorSection.TopYOffset, floorTopYOffset);

                            // Ground Y Offset: Use first found offset or largest offset (lowest ground)
                            if (floorSection.GroundYOffset != null)
                            {
                                floorGroundYOffset = (floorGroundYOffset != null) 
                                    ? Math.Max(floorSection.GroundYOffset.Value, floorGroundYOffset.Value) 
                                    : floorSection.GroundYOffset;
                            }

                            // Floor Definition: Use any non-null value
                            if (floorDefinition == null)
                            {
                                floorDefinition = floorSection.Definition;
                            }
                    }
                    foreach (var floor in floorsRemoved)
                    {
                        unmatchedFloors.Remove(floor.Id);
                    }

                    if (removeCount > 0)
                    {
                        new FloorSectionCreateCommand(
                            "Merge Floors: Create new section",
                            "Create a new part-section, splitting a previous floor section into multiple parts",
                            target,
                            new FloorSectionCreateCommandArgs(
                                region.Anchors.Clone(false),
                                floorDefinition,
                                floorTopYOffset,
                                floorGroundYOffset
                            )
                        ).Execute();
                    }

                    // Next region
                }

            // STEP 4: Remove any floor sections that have still not been matched
                foreach (var floor in unmatchedFloors.Values)
                {
                    if (floor == null)
                        continue;

                    new FloorSectionRemoveCommand(
                        "Merge Floors",
                        "Join multiple floor sections with a new, single floor section, removing the original smaller sections",
                        target,
                        floor
                    ).Execute();
                }

            // STEP 5: Create missing floor sections in default floor type
                    // Refresh floor sections
                    regions = target.GetFloorSectionRegions();  

                    // Iterate over regions, creating missing floor sections
                    {
                        var floorDefinition = target.DefaultFloorSectionDefinition;
                        foreach (var region in regions)
                        {
                            if (region.CurrentSectionComponents != null)
                            {
                                // This region already has a correctly aligned floor section
                                continue;                                
                            }

                            new FloorSectionCreateCommand(
                                "Format Floors: Create new floor",
                                "Create a new section to fill missing floor area",
                                target,
                                new FloorSectionCreateCommandArgs(
                                    region.Anchors.Clone(false),
                                    floorDefinition,
                                    0.0,
                                    null
                                )
                            ).Execute();
                        }
                    }

            // Set offsets in floor etc
                var floorSections = target.FloorSections.ToArrayOf<FloorSection>();  // FormatFloorSection may remove/add floor sections, breaking enumeration of the live FloorSections collection
                foreach (var floorSection in floorSections)
                {
                    FormatFloorSection(floorSection);
                }
        }




        /// <summary>
        /// Set offsets for floor section
        /// </summary>
        /// <param name="target"></param>
        public void FormatFloorSection(FloorSection target)
        {
            if (target == null)
                throw new ArgumentNullException("target");

            if (!target.IsRenderable)
                return;

            var building = target.Building;
            if (building == null)
                throw new ArgumentException("Building reference not set in target Floor Section");


            var rearGridline = target.GetBoundingGridline(ModelAxisDirection.Rear);
            var frontGridline = target.GetBoundingGridline(ModelAxisDirection.Front);

            foreach (var direction in new ModelAxisDirection[] { ModelAxisDirection.Left, ModelAxisDirection.Right })
            {
                // Determine whether there are any walls bordering the floor section
                
                SectionComponentAnchor anchor = target.GetAnchor(direction);
                Gridline anchorGridline = anchor.GetGridline();

                List<Wall> walls = Wall.GetWallsAlongAxis(building, anchorGridline, rearGridline, frontGridline, ComponentInterferenceTestType.IntersectsComponent);
                Wall alignmentWall = null;

                foreach (var wall in walls)
                {
                    if ((alignmentWall == null) || (wall.WallFaceDirection == direction))
                    {
                        // Favour outward facing walls, as they will require a larger slab
                        alignmentWall = wall;
                    }
                }
                
                if (alignmentWall != null && alignmentWall.Axis == ModelAxis.Z)
                {
                    var xCoordinate = alignmentWall.OuterCoordinate;
                    var sectionCoordinate = target.GetAnchorCoordinate(direction);

                    target.SetAnchorOffset(direction, xCoordinate - sectionCoordinate);
                    continue;
                }

                // If no walls were found, then align to portal frame
                var anchorFrame = anchor.Component as PortalFrame;
                
                if (anchorFrame == null)
                {
                    var anchorAwningFrame = anchor.Component as AwningFrame;
                    if (anchorAwningFrame == null)
                        continue;

                    anchorFrame = anchorAwningFrame.ParentFrame;
                    if (anchorFrame == null)
                        continue;
                }

                var neighbors = target.GetJoinedNeighbors(direction);
                bool isNeighborless = (neighbors == null || neighbors.Count == 0);

                if (isNeighborless)
                {
                    var desiredCoordinate = ((double)direction.GetAxisIncrement() * building.GirtDepth) + anchorFrame.GetAnchorCoordinate(direction);


                    // attach to far side of portal frame, plus offset for wall
                    target.SetAnchorAlignmen(direction, direction);
                    target.SetAnchorOffset(
                        direction, 
                        (anchorFrame.WallAlignment == WallAlignment.Outside)
                            ? desiredCoordinate - target.GetAnchorCoordinate(direction)
                            : 0.0
                        );
                } 
                else
                {
                    int priority = 0;
                    foreach (var neighbor in neighbors)
                    {
                        var neighborFloor = neighbor as FloorSection;
                        if (neighborFloor == null)
                            continue;

                        var floorCompareResult = FloorSection.ReversePriorityComparer.Compare(target, neighborFloor);
                        if (floorCompareResult != 0 && priority <= 0)
                        {
                            // Don't reset priority if it is 1 (i.e. the target floor is a lower priority than one of its neighbours)
                            priority = floorCompareResult;
                        }
                    }


                    var anchorAlignment = (priority != 0)
                            ? (priority < 0) ? direction : direction.ToInverse()
                            : ModelAxisDirection.Right;

                    target.SetAnchorAlignmen(direction, anchorAlignment);

                    var anchorOffset = (anchorFrame.WallAlignment == WallAlignment.Outside) 
                        ? anchorFrame.Building.GirtDepth * (double)anchorAlignment.GetAxisIncrement() 
                        : 0.0;

                    target.SetAnchorOffset(direction, anchorOffset);
                }

            }

            // Set offsets for front and rear
            foreach (var direction in new ModelAxisDirection[] { ModelAxisDirection.Front, ModelAxisDirection.Rear } )
            {
                var anchorComponent = target.GetAnchorComponent(direction);

                // Floor sections aligned to edge of building
                var anchorBuilding = anchorComponent as Building;
                if (anchorBuilding != null)
                {
                    target.SetAnchorOffset(direction, 0);
                    continue;
                }

                // Floor sections aligned to edge of awning
                var anchorAwning = anchorComponent as Awning;
                if (anchorAwning != null)
                {
                    target.SetAnchorOffset(direction, 0);
                    continue;
                }

                // Floor sections aligned to side wall gridlines
                var anchorGridline = anchorComponent as Gridline;
                if (anchorGridline != null)
                {
                    var sectionCoordinate = target.GetAnchorCoordinate(direction);
                    var zCoordinate = sectionCoordinate;

                    // Favour walls that pass through the floor section. If none are found, then 
                    // look for walls that "touch" at the corners and attempt to align to those. 
                    // Where there is conflict between intersecting, or touching walls, the 
                    // "frontmost" wall will be used. If no intersecting or abutting walls are 
                    // found then zCoordinate will be left unmodified.
                    if (!FormatFloorSection_TryGetZCoordinate(target, direction, ComponentInterferenceTestType.IntersectsComponent, ref zCoordinate))
                    {
                        FormatFloorSection_TryGetZCoordinate(target, direction, ComponentInterferenceTestType.IntersectsOrAbutsComponent, ref zCoordinate);
                    }
                   
                    // Apply offset to reach z-coordinate
                    target.SetAnchorOffset(direction, zCoordinate - sectionCoordinate);
                    continue;
                }
            }
            
        }

        private bool FormatFloorSection_TryGetZCoordinate(FloorSection floorSection, ModelAxisDirection direction, ComponentInterferenceTestType testType, ref double zCoordinate)
        {
            var walls = floorSection.GetWallsAtEdge(direction, testType);
            var zCoordinateWrk = double.MinValue;
            bool result = false;
            for (int i = 0; i < walls.Count; i++)
            {
                // Favour walls facing "front" (although there should only ever be one side wall across a floor section)
                zCoordinateWrk = Math.Max(zCoordinateWrk, walls[i].OuterCoordinate);
                result = true;
            }

            if (result)
            {
                zCoordinate = zCoordinateWrk;
            }

            return result;
        }



        private void FormatSideWallSpan(SideWallSpan sideWallSpan)
        {
            // STEP 1: Call on common wall span formatting and ABORT if not 
            //         possible to continue
                // 1a) Common Formatting
                this.FormatWallSpan(sideWallSpan);

                // 1b) ABORT if not possible to continue
                if (!sideWallSpan.IsRenderable)
                    return;

            // STEP 2: Initialise working variables
                // 2a) Ensure wall span is joined to building
                    var building = sideWallSpan.Building;
                    if (building == null)
                        throw new ArgumentException("sideWallSpan not initialised correctly");

                // 2b) Determine range of portal frames to search
                    PortalFrame left = sideWallSpan.End1WallCorner.PortalFrame;
                    PortalFrame right = sideWallSpan.End2WallCorner.PortalFrame;

                    if (left == null || right == null)
                        return;

                // 2c) Get Z Gridline
                    Gridline zGridline = sideWallSpan.AxisGridline; 
                    if (zGridline == null || zGridline.Axis != ModelAxis.Z)
                        throw new ArgumentException("sideWallSpan does not have valid axis gridline. Gridline is either null or not on the Z axis.");

            // STEP 3: Iterate over portal frames between the frames 
            //         at the end of the range (but not including them)
                for (int j = left.Index + 1; j < right.Index; j++)
                {
                    // 3a) Get X Gridline
                        var frame = building.Frames[j] as PortalFrame;
                        if (frame == null)
                            throw new Exception("Internal Error: Unexpected object in Frames collection (not a Portal Frame)");

                        var xGridline = frame.GridlineX;
                        if (xGridline == null)
                            throw new Exception("Portal frame has no X gridline");

                    // 3b) Get Existing mullions at gridline intersection + determine whether 
                    //     an intermediate mullion is required here
                        bool noMullion = false;

                        // Get existing intermediate mullions at the gridline intersection
                            var mullionsExisting = Mullion.FindMullionsAt(xGridline, zGridline); //.TakeWhile(mullion => mullion.OwnerComponent == sideWallSpan).ToArray();
                            if (mullionsExisting != null)
                            {
                                int i = 0;
                                while (i < mullionsExisting.Count)
                                {
                                    if (mullionsExisting[i].OwnerComponent != sideWallSpan)
                                    {
                                        // FLAG: No mullion required if there is a wall corner at the location
                                        noMullion = (mullionsExisting[i].OwnerComponent is WallCorner);

                                        // Remove non-owned mullions from action list
                                        mullionsExisting.RemoveAt(i);
                                        continue;
                                    }
                                    i++;
                                }
                            }

                        // Do not create mullions at fixed support locations
                            if (!noMullion)
                            {
                                var existingSupport = WallCorner.FindWallCornerSupportFixed(xGridline, zGridline, raiseExceptions: false);
                                noMullion = (existingSupport != null);
                            }

                        // Do not create mullions across RADs (e.g. where a raking beam is in place)
                            if (!noMullion)
                            {
                                foreach (var bounds in sideWallSpan.GetOpeningsBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed))
                                {
                                    if (bounds.ContainsHCoordinate(frame.GridlineX.Coordinate))
                                    {
                                        noMullion = true;
                                        break;
                                    }
                                }
                            }

                    // 3c) Maintain a single owned mullion
                        if (!noMullion && (mullionsExisting == null || mullionsExisting.Count == 0))
                        {
                            // OPTION 1: Create a new mullion
                            var mullion = new Mullion(sideWallSpan.Environment, new EntityInitArgs(ObjectInitState.New))
                            {
                                Domain = building.Domain,
                                OwnerComponent = sideWallSpan,
                                OpenFaceDirection = ModelAxisDirection.Left,

                                // Setting both gridline properties will join the mullion to the building model as the parent is refreshed
                                SupportOriginXGridline = xGridline,
                                SupportOriginZGridline = zGridline
                            };
                        }
                        else if (mullionsExisting != null)
                        {
                            // OPTION 2: Prune excess mullions
                            int startIdx = (noMullion) ? 0 : 1;     // Prune all existing intermediate mullions, or those past first linked intermediate mullion.
                            for (int index = startIdx; index < mullionsExisting.Count; index++)
                            {
                                // FLAG mullion for later cleanup by FormatMullions() method
                                mullionsExisting[index].OwnerComponent = null;
                            }
                        }
                }

        }



        //public void FormatWallSpan(WallSpan wallSpan)
        //{
        //    bool wallSpanIsValid = false;
        //    MullionCreateArgsCollection mullionCandidates;

        //    // STEP 1: Identify all fixed (immovable) supports
        //        EndWallSpan endWallSpan = wallSpan as EndWallSpan;
        //        if (endWallSpan != null)
        //        {
        //            wallSpanIsValid = true;
        //            mullionCandidates = this.GetEndWallSpanIntermediateMullions(endWallSpan);
        //        }

        //        //SideWallSpan sideWallSpan = wallSpan as SideWallSpan;
        //        //if (sideWallSpan != null)
        //        //{
        //        //    wallSpanIsValid = true;
        //        //    mullionCandidates = this.GetSideWallSpanIntermediateMullions(sideWallSpan);
        //        //}

        //    // STEP 2: 
        //}

        //private MullionCreateArgsCollection GetSideWallSpanIntermediateMullions(SideWallSpan wallSpan)
        //{
        //    //return new MullionCreateArgsCollection();
        //    return new MullionCreateArgsCollection();
        //}

        private const string C_TAG_RADLinkedMullion = "RADLINKEDMULLION";

        /// <summary>
        /// Common formatting for all wall spans, called from FormatEndWallSpan and FormatSideWallSpan
        /// </summary>
        private void FormatWallSpan(WallSpan wallSpan)
        {
        }


        private void FormatEndWallSpan(EndWallSpan endWallSpan)
        {
            const double C_MULLION_PADDING = 1.0;

            // STEP 1: Call on common wall span formatting and ABORT if not 
            //         possible to continue
                // 1a) Common Formatting
                this.FormatWallSpan(endWallSpan);

                // 1b) ABORT if not possible to continue
                if (!endWallSpan.IsRenderable)
                    return;

            // STEP 2: Initialise working variables
                if (endWallSpan == null)
                {
                    throw new ArgumentNullException("wallSpan");
                }

                var building = endWallSpan.Building;

                PortalFrame portalFrame = PortalFrame.FindPortalFrameUsingGridlineX(endWallSpan.AxisGridline);
                if (portalFrame == null)
                {
                    throw new ArgumentException("WallSpan passed to FormatEndWallSpan was not correctly initialised. Could not get axis portal frame", "wallSpan");
                }

                //ModelAxisDirection upperDirection = wallSpan.Axis.GetDirection(ModelAxisIncrement.Up);
                //ModelAxisDirection lowerDirection = wallSpan.Axis.GetDirection(ModelAxisIncrement.Down);
                // double mullionBreadth = building.MullionProfileBreadth;

                double maxSpacing = building.WindCodeMaxWidthBetweenSupports;

            // STEP 2: Initialise mullion candidates collection
                // 2a) Determine minimum number of mullions, and add some extra room for 
                //     additional mullions without resizing the collection
                    int estimatedMullionCount = (int)Math.Ceiling((endWallSpan.End2Gridline.Coordinate - endWallSpan.End1Gridline.Coordinate) / maxSpacing) + endWallSpan.FixedSupports.Count + 3;

                // 2b) Identify pairs of fixed supports and place intermediate 
                //     mullions between them as required.
                    MullionCreateArgsCollection mullionCandidates = new MullionCreateArgsCollection(endWallSpan.AxisGridline, estimatedMullionCount);
                    mullionCandidates.DefaultIntermediatePositionOwner = endWallSpan;


                    // STEP 4: Add all fixed supports to the mullion candidates collection
                    foreach (var fixedSupport in endWallSpan.FixedSupportsSorted)
                    {
                        var candidate = MullionCreateArgs.FromWallSupport(fixedSupport);
                        candidate.PositionIsFixedFraming = true;
                        mullionCandidates.Add(candidate);
                    }

            // STEP 3: Identify no go zones (openings that must not have mullions 
            //         placed across them) and locations for mullions required to 
            //         support around RADs
                var rangesExcluded = new ModelSpanCollection(endWallSpan.Axis, endWallSpan.Openings.Count);
                foreach (var opening in endWallSpan.Openings.GetValuesAs<OpeningResizable>())
                {
                    if (opening.IsSupportBisectable)
                        continue;

                    if (!opening.HasFullHeightJambs)
                        continue;

                    var openingBounds = opening.GetBounds(WallBoundsType.FramingBehind);
                    rangesExcluded.Add(openingBounds.HRange);

                    // Add fixed mullion candidate at either side of RAD
                    FormatEndWallSpan_AppendRADLinkedMullionCandidate(mullionCandidates, endWallSpan, openingBounds, opening, WallEnd.End1);
                    FormatEndWallSpan_AppendRADLinkedMullionCandidate(mullionCandidates, endWallSpan, openingBounds, opening, WallEnd.End2);
                }
                mullionCandidates.PositionRangesExcluded = rangesExcluded;

                // TODO: Calculate preferred positions between openings and attempt to move movable supports there

            // STEP 4: Optimise pairs of RAD linked mullions
                int idx = 0;
                while (idx < mullionCandidates.Count - 1)
                {
                    // Get pair of supports
                    MullionCreateArgs support1Candidate = mullionCandidates[idx];           // This will trigger a sort if required
                    MullionCreateArgs support2Candidate = mullionCandidates[idx + 1];

                    // Only work with adjacent pairs of RAD linked mullions
                    if (!support1Candidate.TagEquals(C_TAG_RADLinkedMullion) || !support2Candidate.TagEquals(C_TAG_RADLinkedMullion))
                    {
                       idx++;
                       continue; 
                    }


                    // Get ranges of allowable movement
                    var support1RangesAvailable = mullionCandidates.GetPositionRangesAllowableFor(support1Candidate);
                    var support2RangesAvailable = mullionCandidates.GetPositionRangesAllowableFor(support2Candidate);

                    // TEST 1: Determine whether there is overlap in the allowable range of movement 
                    //         for each Rad-Linked mullion. If the ranges overlap then one of the 
                    //         two mullions can be eliminated
                        var commonRangeAllowable = support1RangesAvailable.Copy();
                        commonRangeAllowable.Intersect(support2RangesAvailable);
                        if (!commonRangeAllowable.IsEmpty)
                        {
                            // Remove second mullion
                            mullionCandidates.RemoveAt(idx + 1);

                            // Move first mullion into common range
                            support1Candidate.PositionCoordinate = (commonRangeAllowable.Min + commonRangeAllowable.Max) / 2.0;
                            support1Candidate.PositionRangeConstraint = new ModelSpan(mullionCandidates.PositionAxis, commonRangeAllowable.Min, commonRangeAllowable.Max);

                            // Continue without incrementing idx (test this mullion against its new neighbour)
                            continue;
                        }

                    // TEST 2: Determine whether there is any benefit in moving Rad linked mullions away 
                    //         from their doors, toward each other (will it reduce the requirement for 
                    //         intermediate mullions?)
                        double currentPositionDifference = support2Candidate.PositionCoordinate - support1Candidate.PositionCoordinate;
                        if (currentPositionDifference > maxSpacing)
                        {
                            // Determine number of intermediates required between mullions in their present positions
                            int currentPositionIntermediateCount = MullionCreateArgsCollection.GetIntermediateCount(currentPositionDifference, maxSpacing);

                            // Determine smallest distance possible between the two mullions, and how many intermediates 
                            // would be required between them in this position
                            double closestPositionDifference = support2RangesAvailable.Min - support1RangesAvailable.Max;
                            int closestPositionIntermediateCount = MullionCreateArgsCollection.GetIntermediateCount(closestPositionDifference, maxSpacing);

                            // If it will reduce the number of required intermediate mullions, then move 
                            // the two mullion candidates closer together (within their constrained ranges of movement)
                            if (closestPositionIntermediateCount < currentPositionIntermediateCount)
                            {
                                // Calculate max span with minimum intermediates
                                double maxIntermediateSpan = closestPositionIntermediateCount * maxSpacing;

                                // Move mullions closer to each other (to maxIntermediateSpan distance)
                                mullionCandidates.SetCandidatesDistance(support1Candidate, support2Candidate, maxIntermediateSpan);
                            }
                        }

                    // If distance between both candidates is lower than max spacing, the no movement will be made
                    idx++;
                }

            // STEP X: Tidy fixed and required-movable mullions
                //mullionCandidates.OptimizePositions(maxSpacing, double.NaN);
                //mullionCandidates.TidyIntermediatePositions(maxSpacing);


            // STEP 5: Iterate over pairs of fixed supports, inserting intermediate supports
                var fixedCandidates = mullionCandidates.ToArray();      // This will trigger a sort via IEnumerable interface
                List<MullionCreateArgs> intermediateMullionsProposed = new List<MullionCreateArgs>();
                for (int i = 0; i < fixedCandidates.Length - 1; i++)
                {
                    // Get pair of supports
                    MullionCreateArgs support1Candidate = fixedCandidates[i];
                    MullionCreateArgs support2Candidate = fixedCandidates[i + 1];

                    OpeningMullion support1OpeningMullion = support1Candidate.ExistingSupport as OpeningMullion;
                    OpeningMullion support2OpeningMullion = support2Candidate.ExistingSupport as OpeningMullion;

                    if (support1OpeningMullion != null && support2OpeningMullion != null && support1OpeningMullion.OwnerComponent == support2OpeningMullion.OwnerComponent)
                    {
                        // Skip space occupied by RAD between a pair of RAD mullions
                        continue;
                    }


                    // For end walls across the full width of the shed, add an extra mullion "early" (at 11,000 width rather than 12,000).
                    double preferredSpacing = maxSpacing;
                    var column1 = support1Candidate.ExistingSupport as Column;
                    var column2 = support2Candidate.ExistingSupport as Column;
                    if (column1 != null && column2 != null && column1.SupportPosition != column2.SupportPosition)
                    {
                        // We have an end wall between the two ends of a portal frame
                        if (building.Width >= 11000.0 && building.Width <= 12000.0)
                        {
                            // Look for any RADs or Clear Openings in the wall.
                            //bool hasLargeOpenings = wallSpan.Openings.GetValuesAs<OpeningResizable>().Any(
                            //    opening => (opening.GetEndAnchor(WallEnd.End1, 0) == column1) && (opening.GetEndAnchor(WallEnd.End2, 0) == column2)
                            //);
                            bool hasLargeOpenings = false;
                            foreach (var opening in endWallSpan.Openings.GetValuesAs<OpeningResizable>())
                            {
                                if ((Opening.GetEndWallSupport(opening, WallEnd.End1) == column1) && (Opening.GetEndWallSupport(opening, WallEnd.End2) == column2))
                                {
                                    hasLargeOpenings = true;
                                    break;
                                }
                            }

                            if (!hasLargeOpenings)
                            {
                                // if the section of wall between the front and rear columns has no openings in it, and it's within the 
                                // special range (11000 - 12000), then ensure there are three mullions placed in the shed (for aesthetic / 
                                // customer-percieved strength reasons only)
                                preferredSpacing = building.Width / 4.0;    
                            }
                        }
                    }

                    //var availableRange = new ModelSpan(
                    //    wallSpan.Axis,
                    //    support1.GetBoundingCoordinate(upperDirection, ComponentBoundsType.OverallBounds),
                    //    support2.GetBoundingCoordinate(lowerDirection, ComponentBoundsType.OverallBounds)
                    //    );

                    //availableRanges.Subtract(rangesExcluded);

                    //// Add Fixed supports to mullion candidates list
                    //mullionCandidates.Add(support1Candidate);

                    // Add intermediate mullion candidates
                    mullionCandidates.FillIntermediatePositions(
                        fixedPosition1:support1Candidate, 
                        fixedPosition2:support2Candidate,

                        maxIntermediateSpacing: preferredSpacing, 
                        minIntermediateSpacing:building.MullionProfileBreadth, 
                        rangeConstraint:new ModelSpan(), 
                        
                        intermediatePositionsAdded:intermediateMullionsProposed
                    );

                    //// Add End2 Fixed support
                    //mullionCandidates.Add(support2Candidate);

                }


            // STEP 4: Refresh ranges allowable
                //mullionCandidates.RefreshPositionRangesAllowable(maxSpacing);
                //mullionCandidates.TidyIntermediatePositions(maxSpacing);


            // STEP 5: Reconcile Mullions
                // 5a) Get interesting mullions only
                List<MullionCreateArgs> mullionCandidatesToSync = new List<MullionCreateArgs>(mullionCandidates.Count);
                mullionCandidatesToSync.AddRange(mullionCandidates.Where(candidate => !candidate.PositionIsFixedFraming && candidate.OwnerComponent == endWallSpan));
    
                // 5a) Link existing mullions to candidate mullions
                    int candidateIndex = 0;
                    foreach (IWallSupport existingSupport in endWallSpan.IntermediateSupportsSorted)
                    {
                        var existingMullion = existingSupport as Mullion;
                        if (existingMullion == null)
                            continue;

                        // If we still have enough candidate positions available, map this 
                        // existing mullion to a candidate position (so we can update the 
                        // mullion's properties in the next step)
                        if (candidateIndex < mullionCandidatesToSync.Count)
                        {
                            mullionCandidatesToSync[candidateIndex].ExistingMullion = existingMullion;
                            candidateIndex++;
                            continue;
                        }

                        // There are fewer candidates than existing mullions, which means this mullion 
                        // is now surplus to requirement. FLAG it for clean-up
                        existingMullion.OwnerComponent = null;
                    }

                // 5b) FLAG excess existing mullions for removal
                    //int existingIndex = candidateIndex;
                    //while (existingIndex < endWallSpan.IntermediateSupportsSorted.Length)
                    //{
                    //    endWallSpan.IntermediateSupportsSorted[existingIndex].OwnerComponent = null;
                    //    existingIndex++;
                    //}

                // 5c) Create or update mullions
                    //Dictionary<Guid,Mullion> mullionsUsed = new Dictionary<Guid, Mullion>();
                    foreach (var intermediateMullionCandidate in mullionCandidatesToSync)
                    {
                        Mullion mullion;
                        intermediateMullionCandidate.ReconcileMullion(out mullion);
                    }

                // Invalidate wallspan supports collections
                endWallSpan.InvalidateSupports();

                //var intermediateMullions = wallSpan.IntermediateSupportsSorted;
        }

        /// <summary>
        /// Adds a mullion candidate within the required distance of a tall RAD mullion (jamb). This 
        /// mullion candidate may be shared by other nearby rad mullions (jambs)
        /// </summary>
        /// <param name="mullionCandidates"></param>
        /// <param name="wallSpan"></param>
        /// <param name="openingBounds"></param>
        /// <param name="opening"></param>
        /// <param name="openingEnd"></param>
        /// <returns></returns>
        private MullionCreateArgs FormatEndWallSpan_AppendRADLinkedMullionCandidate(MullionCreateArgsCollection mullionCandidates, EndWallSpan wallSpan, ModelVerticalRect openingBounds, Opening opening, WallEnd openingEnd)
        {
            const double C_MULLION_PADDING = 1.0;

            // STEP 1: Validate arguments / Initialise working values
                if (opening == null)
                    throw new ArgumentNullException("opening");

                var building = opening.Building;
                if (building == null)
                    throw new ArgumentException("Specified opening is not initialised correctly. Its Building reference is empty.");

                var windcodeSettings = building.Validator != null ? building.Validator.WindCodeSettings : null;
                if (windcodeSettings == null)
                    throw new ArgumentException("Building is not correctly initialised with a valid wind code/wind code settings object");

                double halfMullionBreadth = building.MullionProfileBreadth/2.0;

                double mullionCoordinate;
                ModelAxisIncrement increment;
                ModelAxisDirection mullionOpenFaceDirection;
                switch (openingEnd)
                {
                    case WallEnd.End1:
                        mullionCoordinate = openingBounds.HMin - halfMullionBreadth - C_MULLION_PADDING;
                        increment = ModelAxisIncrement.Down;
                        mullionOpenFaceDirection = ModelAxisDirection.Rear;
                        break;
                    case WallEnd.End2:
                        mullionCoordinate = openingBounds.HMax + halfMullionBreadth + C_MULLION_PADDING;
                        increment = ModelAxisIncrement.Up;
                        mullionOpenFaceDirection = ModelAxisDirection.Front;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("openingEnd");
                }

                var portalFrame = PortalFrame.FindPortalFrameUsingGridlineX(wallSpan.AxisGridline);
                if (portalFrame == null)
                    throw new ArgumentException("EndWallSpan passed to AppendRADLinkedMullion does not occur along a portal frame");

            // STEP 2: Determine mullion parent (to establish height of a mullion at the specified location)
                Gridline zReferenceGridline;
                IMullionParent mullionParent = Mullion.FindMullionParent(portalFrame, mullionCoordinate, out zReferenceGridline, raiseExceptions: false);

                #if DEBUG
                Debug.Assert(mullionParent != null, "Mullion Parent was not found by FindMullionParent()");
                #endif
                if (mullionParent == null)
                {
                    return null;
                }

            // STEP 3: Determine whether height at opening edge is tall enough to require a mullion
                //double rafterHeight = mullionParent.GetMullionTopCoordinateAt(zCoordinate);
                //bool supportMullionRequired = rafterHeight > windcodeSettings.OpeningJambLengthUnsupportedMaximum;

                MullionCreateArgs result = null;
                double mullionCoordinateRangeOuterCoordinate = mullionCoordinate + (windcodeSettings.OpeningJambSupportedProximity * (double)increment);
                    
                ModelSpan mullionPositionRange = new ModelSpan(ModelAxis.Z, mullionCoordinate, mullionCoordinateRangeOuterCoordinate);

                MullionCreateArgs nextCandidate = FormatEndWallSpan_AppendRADLinkedMullionCandidate_FindNextFixedSupport(mullionCandidates, mullionCoordinate, increment);
                if (nextCandidate == null || !mullionPositionRange.Contains(nextCandidate.PositionCoordinate))
                {
                    result = new MullionCreateArgs(building, ModelAxis.Z)
                    {
                        PositionIsMovable = true,
                        OwnerComponent = wallSpan,
                        PortalFrame = portalFrame,
                        PositionCoordinate = mullionCoordinate,
                        PositionRangeConstraint = mullionPositionRange,
                        PositionIsOptional = false,
                        OpenFaceDirection = mullionOpenFaceDirection,
                        Tag = C_TAG_RADLinkedMullion
                    };

                    mullionCandidates.Add(result);
                }
                else if (nextCandidate.PositionIsMovable)
                {
                    // Attempt to center the other RAD-linked mullion in the space between this 
                    // and the neighbouring door that the RAD linked mullion was put in for 
                    var nextCandidateRangeAllowable = mullionCandidates.GetPositionRangesAllowableFor(nextCandidate);

                    double desiredCoordinate = (nextCandidate.PositionCoordinate + mullionCoordinate) / 2.0;
                    if (nextCandidateRangeAllowable.Contains(desiredCoordinate))
                    {
                        nextCandidate.PositionCoordinate = desiredCoordinate;
                        nextCandidate.OpenFaceDirection = mullionOpenFaceDirection;
                    }
                }


            // RETURN: Created mullion candidate - or null
            return result;
        }

        private MullionCreateArgs FormatEndWallSpan_AppendRADLinkedMullionCandidate_FindNextFixedSupport(MullionCreateArgsCollection mullionCandidates, double coordinate, ModelAxisIncrement increment)
        {
            // STEP 1: Find next candidate
                MullionCreateArgs nextCandidate;
                mullionCandidates.FindNextCandidate(coordinate, increment, out nextCandidate);

            // STEP 2: If no candidate is found then RETURN null (not found)
                if (nextCandidate == null)
                    return null;

            // STEP 3: CONTINUE searching if next candidate is a RAD mullion (these aren't fixed supports)            
                var nextCandidateExistingRadMullion = nextCandidate.ExistingSupport as OpeningMullion;
                if (nextCandidateExistingRadMullion != null)
                {
                    // NOT a fixed support. Search again
                    return FormatEndWallSpan_AppendRADLinkedMullionCandidate_FindNextFixedSupport(mullionCandidates, nextCandidate.PositionCoordinate + (double)increment, increment);
                }
            
            // RETURN: Next candidate found (which has now passed all filters)
            return nextCandidate;
        }


        #region DISCARDS
        //public bool FormatWallSpan_RefreshSupports(WallSpan wallSpan)
        //{
        //    /*
        //     * WALLSPAN MULLION PROCESS
        //     * # Identify all fixed supports
        //     * > Identify all linked supports (entity reference tracking)
        //     * 
        //     * Build candidate list
        //     * > Identify "no go" zones (openings) - RAD jambs are not counted as mullions
        //     * > Add intermediate mullions whereve possible, centering between no go zones where possible - identify nearby intermediate mullions if applicable
        //     * > Add RAD mullions where needed (over 4000 high and > 1m from next support) - identify existing RAD mullions if applicable
        //     * 
        //     * Add new mullions / update existing mullions linked to candidates
        //     * 
        //     * Clean up unused linked supports
        //     * 
        //     */


        //    // STEP 1: Validate arguments / Initialise working variables
        //        if (wallSpan == null)
        //            throw new ArgumentNullException("wallSpan");

        //        if (wallSpan.End1Gridline == null || wallSpan.End2Gridline == null)
        //            return false;

        //        var building = wallSpan.Building;
        //        if (building == null)
        //            return false;

        //        GridAxis wallSpanGridAxis = building.Grid.GetGridAxis(wallSpan.Axis);

        //        var end1GridlineAxis = wallSpan.End1Gridline.Index;
        //        var end2GridlineAxis = wallSpan.End2Gridline.Index;




        //        //// STEP 2: Recycle existing intermediate mullions
        //        //int intermediateMullionIdx = 0;
        //        //foreach (var candidate in mullionCandidates)
        //        //{
        //        //    if (intermediateMullionIdx >= intermediateMullions.Count)
        //        //        break;

        //        //    if (candidate.OwnerComponent == wallSpan)
        //        //    {
        //        //        candidate.ExistingSupport = intermediateMullions[intermediateMullionIdx];
        //        //        intermediateMullionIdx++;
        //        //    }
        //        //}

            


        //        // Clear OwnerComponent relationship in remaining intermediate mullions
                

        //        // STEP 2: Clean up unused intermediate mullions
        //        //for (int i = intermediateCount; i < intermediateMullions.Count; i++)
        //        //{
        //        //    RemoveSupport(intermediateMullions[i], deleteSupport: true);
        //        //}



        //    var intermediateMullionsDictionary = new Dictionary<Guid, Mullion>();


            

        //    //STEP 3: Find Fixed Supports along the axis of the wall span
        //    // 3a) Find Columns, Awning Columns, Mullions for wall corners "pre"fixed 
        //    //     supports



        //    return true;
        //}

        //private void FormatWallSpan_AppendSupports_BetweenFixedSupportOnEndWall(MullionCreateArgsCollection mullionCandidates, WallSpan wallSpan, IWallSupport support1, IWallSupport support2, List<IWallSupport> fixedSupports, List<IWallSupport> intermediateMullions, ModelSpanCollection availableRanges)
        //{
        //    if (wallSpan == null)
        //        throw new ArgumentNullException("wallSpan");

        //    if (wallSpan.Axis != ModelAxis.Z)
        //        throw new ArgumentException("WallSpan is not an end wall span. FormatWallSpan_RefreshSupports_BetweenFixedSupportOnEndWall() requires an end wall span", "wallSpan");

        //    var building = wallSpan.Building;
        //    if (building == null)
        //    {
        //        throw new ArgumentException("WallSpan must have a valid building reference", "wallSpan");
        //    }
        //    double mullionBreadth = building.MullionProfileBreadth;
        //    double maxSpacing = building.WindCodeMaxWidthBetweenSupports;

        //    // For end walls across the full width of the shed, add an extra mullion "early" (at 11,000 width rather than 12,000).
        //    var column1 = support1 as Column;
        //    var column2 = support2 as Column;
        //    if (column1 != null && column2 != null && column1.SupportPosition != column2.SupportPosition)
        //    {
        //        // We have an end wall between the two ends of a portal frame
        //        if (building.Width >= 11000.0 && building.Width <= 12000.0)
        //        {
        //            maxSpacing = building.Width / 4.0;
        //        }
        //    }

        //    PortalFrame portalFrame = PortalFrame.FindPortalFrameUsingGridlineX(wallSpan.AxisGridline);

        //    // STEP 1: Get coordinates of fixed support pair
        //    double rearCoord = support1.GetAxisCoordinate(ModelAxis.Z);
        //    double frontCoord = support2.GetAxisCoordinate(ModelAxis.Z);

        //    // STEP 2: Determine the number of intermediate supports required
        //        double gap = frontCoord - rearCoord;
        //        var numRequired = (int)Math.Truncate(gap / maxSpacing);
        //        if ((gap % maxSpacing).IsEqualToModelDimension(0.0) && numRequired > 0)
        //            numRequired -= 1;

        //        if (numRequired == 0) 
        //            return;

        //    // STEP 3: Distribute intermediate mullions along gap - avoiding openings where necessary
        //        var spacing = gap / (numRequired + 1);
        //        //double prevCoord = rearCoord;
        //        //double coord = rearCoord + spacing;

        //        // Bottom height threshhold determines the maximum bottom height that will require a 
        //        // mullion. Currently hard-coded at 2/3rds shed height.
        //            double bottomHeightThreshhold = (building.Height * 2/3);

        //    // STEP 4: Pre-populate ideal list of candidate positions
        //        for (double coord = rearCoord + spacing; coord < frontCoord; coord += spacing)
        //        {
        //            //var searchDirection = (coord >= 0.0) ? ModelAxisIncrement.Down : ModelAxisIncrement.Up;
        //            //var zGridline = building.Grid.GetNearestGridline(ModelAxis.Z, coord, searchDirection) 
        //            //                ?? building.GridlineCenter;

        //            var candidate = new MullionCreateArgs(building, ModelAxis.Z)
        //                                {
        //                                    PortalFrame = portalFrame,
        //                                    ZCoordinate = coord,

        //                                    OwnerComponent = wallSpan,
        //                                };
        //            mullionCandidates.Add(candidate);
        //        }

        //    // STEP 4: Refine positions of candidates to fit available spaces
        //        foreach (var range in availableRanges)
        //        {
                    
        //        }


        //        //while (coord < frontCoord)
        //        //{
        //        //    bool mullionWillFit = false;

        //        //    // 4a) TEMP CODE: Check that we should be adding a mullion
        //        //    // Note: A better approach would be to filter out non-applicable horizontal 
        //        //    // ranges before entering this method, by only attempting to place mullions
        //        //        var walls = wallSpan.GetWallsAt(coord, WallBoundsType.Sheeting);
        //        //        foreach (var wall in walls)
        //        //        {
        //        //            if (wall.BottomHeightCoordinate < bottomHeightThreshhold)
        //        //            {
        //        //                mullionWillFit = true;
        //        //                break;
        //        //            }
        //        //        }

        //        //    // 4b) Check that mullion will not interfere with openings in the wall. 
        //        //    //     Adjust the position if possible to avoid openings.
        //        //        if (mullionWillFit)
        //        //        {
        //        //            foreach (var opening in fixedOpeningsBounds)
        //        //            {
        //        //                double coordFront = coord + (mullionBreadth / 2.0);
        //        //                double coordRear = coord - (mullionBreadth / 2.0);

        //        //                if (!coordFront.IsBetween(opening.HMin, opening.HMax) && !coordRear.IsBetween(opening.HMin, opening.HMax))
        //        //                {
        //        //                    // Coordinate OK
        //        //                    continue;
        //        //                }

        //        //                if (((opening.HMax + (mullionBreadth / 2.0)) - prevCoord) <= maxSpacing)
        //        //                {
        //        //                    // Coordinate can be safely moved to "far" side of opening
        //        //                    coord = opening.HMax + (mullionBreadth / 2.0);
        //        //                    continue;
        //        //                }

        //        //                if ((opening.HMin - (mullionBreadth / 2.0)) > (prevCoord + (mullionBreadth / 2.0)))
        //        //                {
        //        //                    // Coordinate can be placed on "near" side of opening
        //        //                    coord = opening.HMin - (mullionBreadth / 2.0);
        //        //                    continue;
        //        //                }

        //        //                // It is not possible to place an intermediate mullion where it is needed. Skip 
        //        //                // and allow it to be flagged as a validation error
        //        //                mullionWillFit = false;
        //        //                break;
        //        //            }                        
        //        //        }

        //        //    // 4c) Create or move an existing mullion to the specified coordinate
        //        //        if (mullionWillFit)
        //        //        {
        //        //            // TODO: Add a mullion candidate
        //        //            //ReconcileIntermediateMullion(intermediateMullions, ref intermediateMullionCount, portalFrame, coord);
        //        //        }

        //        //    // Move to next increment
        //        //    prevCoord = coord;
        //        //    coord += spacing;
        //        //}
        //}

        //private void FormatWallSpan_AppendSupports_BetweenFixedSupportOnSideWall(MullionCreateArgsCollection mullionCandidates, WallSpan wallSpan, IWallSupport support1, IWallSupport support2, List<IWallSupport> fixedSupports, List<IWallSupport> intermediateMullions, ModelSpanCollection availableRanges)
        //{
        //    // Do nothing
        //}
        #endregion // DISCARDS

    }
}
