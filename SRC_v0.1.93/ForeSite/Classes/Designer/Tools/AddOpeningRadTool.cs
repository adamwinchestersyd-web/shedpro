using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.ViewModel;
using ForeSite.Presentation.Controls.AssistantOptions;
using ForeSite.UI;
using Resolv.CMF;
using ForeSite.Designer.BuildingModel;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.Extensions.System;


namespace ForeSite.Designer.Tools
{
    public class AddOpeningRadTool : AddOpeningResizableTool
    {
        internal const string C_PROPNAME_DriveSupplierPartPreference = "DriveSupplierPartPreference";
        internal const string C_PROPNAME_DrivePartPreference = "DrivePartPreference";
        internal const string C_PROPNAME_DriveTypePreference = "DriveTypePreference";
        internal const string C_PROPNAME_DriveSide = "DriveSide";
        internal const string C_PROPNAME_IsWindlocked = "IsWindlocked";
        internal const string C_PROPNAME_RadDefinition = "RadDefinition";

        internal const string C_PROPNAME_DriveTypesAvailable = "DriveTypesAvailable";
        internal const string C_PROPNAME_RadDefinitionsAvailable = "RadDefinitionsAvailable";


        #region Field Declarations

        private RadAddOptions _optionsControl;

        private bool _isWindlocked;
        private Entity _driveTypePreference;
        private RadDrivePart _drivePartPreference;
        private OpeningSide _driveSide;
        private RadSupplierPart _radDefinition;

        private IList<RadSupplierPart> _radDefinitionsAvailable;
        private IList<Entity> _driveTypesAvailable;

        #endregion


        #region Constructors

        public AddOpeningRadTool() 
            : base()
        {
            _icon = global::System.Windows.Application.Current.Resources["icon_toolbox_openings_addradtool"] as DrawingImage;
        }

        #endregion Constructors



        #region Properties



        public bool IsWindlocked
        {
            get { return _isWindlocked; }
            set
            {
                if (_isWindlocked == value) 
                    return;

                _isWindlocked = value;

                OnPropertyChanged(C_PROPNAME_IsWindlocked);

                OnOpeningAttributeChanged();
            }
        }



        public Entity DriveTypePreference
        {
            get { return _driveTypePreference; }
            set
            {
                if (_driveTypePreference == value) 
                    return;

                _driveTypePreference = value;

                OnPropertyChanged(C_PROPNAME_DriveTypePreference);
                OnPropertyChanged(C_PROPNAME_DrivePartPreference);
                OnPropertyChanged(C_PROPNAME_DriveSupplierPartPreference);
                OnOpeningAttributeChanged();
            }
        }



        
        public RadDrivePart DrivePartPreference
        {
            get { return RadDrivePart.GetRadDrivePartFromDriveType(_driveTypePreference); }
        }


        public RadDriveSupplierPart DriveSupplierPartPreference
        {
            get
            {
                return RadDriveSupplierPart.GetRadDriveSupplierPartFromDriveType(
                    this.DriveTypePreference,
                    this.OpeningDefinition as RadSupplierPart, 
                    null
                );
            }
        }


        
        public OpeningSide DriveSide
        {
            get { return _driveSide; }
            set
            {
                if (_driveSide == value) 
                    return;

                _driveSide = value;

                OnPropertyChanged(C_PROPNAME_DriveSide);
                OnOpeningAttributeChanged();
            }
        }


        public RadSupplierPart RadDefinitionAuto
        {
            get; 
            protected set;
        }

        public RadSupplierPart RadDefinition
        {
            get { return _radDefinition; }
            set
            {
                // STEP 1: ABORT if nothing to do
                    if (_radDefinition == value) 
                        return;

                // STEP 2: Set property
                    _radDefinition = value;
                
                // STEP 3: RAISE Change notifications
                    OnPropertyChanged(C_PROPNAME_RadDefinition);
                    OnOpeningAttributeChanged();
            }
        }


        public IList<RadSupplierPart> RadDefinitionsAvailable
        {
            get
            {
                return _radDefinitionsAvailable ??
                       (_radDefinitionsAvailable = RAD.GetRadDefinitionsAvailable(this.Environment, this.IsWindlocked));
            }
        }


        public IRadPartVariation RadVariationEffective
        {
            get
            {
                var radDefinitionEffective = this.OpeningDefinition as RadSupplierPart;

                if (!this.OpeningSizeModeIsManual)
                    return radDefinitionEffective;

                // Manual Size
                if (radDefinitionEffective == null)
                    return null;

                return radDefinitionEffective.GetRadSupplierPartVariation(
                    radDefinitionEffective.OpeningWidthToDoorWidth(this.OpeningWidth),
                    radDefinitionEffective.OpeningHeightToDoorHeight(this.OpeningHeight),
                    this.OpeningFinish
                );
            }
        }




        /// <summary>
        /// Gets available drive types
        /// </summary>
        public IList<Entity> DriveTypesAvailable
        {
            get
            {
                return 
                    _driveTypesAvailable 
                    ?? (_driveTypesAvailable = RAD.GetRadDriveTypesAvailable(this.Environment, this.OpeningDefinition as RadSupplierPart));
            }
        }




        #endregion // Properties


        #region AddOpeningTool Implementation

        public override string Label
        {
            get { return "Add Roll-a-Door"; }
        }

        public override string Description
        {
            get { return "Insert a Roll-a-Door into one of the walls in the building"; }
        }

        public override bool OpeningInsertionPointsAvoidSupports
        {
            get { return false; }
        }

        protected override AssistantContent GetAssistantContentForStep1()
        {
            return new AssistantContent(
                "Add Roll-a-Door", 
                "Select a point on the plan at which you would like to insert the new Roll-a-Door.", 
                new RadAddOptions() { Tool = this }, 
                AssistantContentStyle.Normal, 
                true
            );
        }

        protected override AssistantContent GetAssistantContentForStep2()
        {
            return new AssistantContent(
                "Confirm Roll-a-Door Placement",
                "You may adjust the size of the new Roll-a-Door using the options below or the dimensions on the drawing. When you are ready to commit, click Done.",
                new RadAddOptions() { Tool = this },
                AssistantContentStyle.Normal,
                true
            );
        }


        /// <summary>
        /// Instantiates/Initialises a new opening view model based on this tool
        /// </summary>
        /// <returns></returns>
        public override OpeningAddOptionsViewModel GetNewOptionsViewModel()
        {
            if (this.Environment == null)
                throw new InvalidOperationException("AddOpeningFixedTool is not properly initialised with an Environment reference. Cannot get New Options View Model");

            // RETURN: View model, initialised with criteria for generating a list 
            //         of available openings
            return new OpeningRadAddOptionsViewModel(this);
        }

        public override bool RakingBeamInsertionPointsEnabled
        {
            get { return true; }
        }

        public override bool OpeningIsFixedSize
        {
            get { return false; }
        }

        protected override CMFName OpeningClassName
        {
            get { return new ClassName(this.GetSystem(), this.Environment.Root.Id, RAD.EntityType.CMF_CLASSNAME); }
        }


        protected override OpeningArgs DoNewOpeningCreateCommandArgs(Building building)
        {
            return new RADArgs(building);
        }

        protected override void DoFillOpeningResizableCreateCommandArgs(OpeningResizableArgs args, Wall wall, IAnchor end1Anchor, IAnchor end2Anchor, Opening previousOpening, Opening nextOpening, double? openingWidth, double? openingHeight, double? openingY, ISupport supportToRemove = null, double end1AnchorOffset = 0, bool end1AnchorOffsetIsLocked = false, double end2AnchorOffset = 0, bool end2AnchorOffsetIsLocked = false)
        {
            // STEP 1: Fill class-specific properties
                var argsNative = Converters.CastTo<RADArgs>(args);

                argsNative.RadDefinition = this.RadDefinition;
                //argsNative.RadDefinitionsAvailable = this.RadDefinitionsAvailable;

                argsNative.IsWindlocked = this.IsWindlocked;
                argsNative.DriveSide = this.DriveSide;
                argsNative.DrivePreference = this.DriveTypePreference;

            // STEP 2: Fill core properties of command args
                base.DoFillOpeningResizableCreateCommandArgs(args, wall, end1Anchor, end2Anchor, previousOpening, nextOpening, openingWidth, openingHeight, openingY, supportToRemove, end1AnchorOffset, end1AnchorOffsetIsLocked, end2AnchorOffset, end2AnchorOffsetIsLocked);
        }

        protected override void OnOpeningEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs entityPropertyChangedArgs)
        {
            if (this.IgnoreOpeningEntityPropertyChange)
                return;

            if (this.ToolStep != AddOpeningToolStep.Step2Confirm)
                return;

            base.OnOpeningEntityPropertyChanged(sender, entityPropertyChangedArgs);

            if (entityPropertyChangedArgs == null || entityPropertyChangedArgs.Property == null)
                return;

            var sourceRad = entityPropertyChangedArgs.Entity as RAD;
            if (sourceRad == null)
                return;

            switch (entityPropertyChangedArgs.Property.Name)
            {
                case RAD.C_PROPNAME_WindlockIsFitted:
                    this.IsWindlocked = sourceRad.IsWindlocked;
                    break;

                case RAD.C_PROPNAME_DriveSide:
                    this.DriveSide = sourceRad.DriveSide;
                    break;

                //case RAD.C_PROPNAME_DriveType:
                //    this.DriveType = sourceRad.DriveType;
                //    break;

                case RAD.C_PROPNAME_RadDefinition:
                    this.RadDefinition = sourceRad.RadDefinition;
                    break;
            }
        }

        protected override void DoSyncOpeningAndToolProperties()
        {
            base.DoSyncOpeningAndToolProperties();

            var sourceRad = this.Opening as RAD;
            if (sourceRad == null)
                return;

            this.IsWindlocked = sourceRad.IsWindlocked;
            this.DriveSide = sourceRad.DriveSide;

            this.DriveTypePreference = sourceRad.DrivePreference;
            this.RadDefinition = sourceRad.RadDefinition;

            this.RefreshDriveTypesAvailable();
        }


        protected override OpeningCreateCommand DoNewOpeningCreateCommand(OpeningArgs args)
        {
            return new OpeningRadCreateCommand((RADArgs)args, null);
        }


        public override void OnToolActivated()
        {
            // STEP 1: Call on base functionality
                base.OnToolActivated();

            // STEP 2: ABORT if not possible to continue
                if (this.Environment == null) 
                    return;


        }


        protected override void OnToolStepChanged(AddOpeningToolStep previousStep, AddOpeningToolStep toolStep)
        {
            // STEP 1: Perform base actions
                base.OnToolStepChanged(previousStep, toolStep);

            // STEP 2: Perform RAD-specific actions on step 1
                if (toolStep == AddOpeningToolStep.Step1SelectInsertionPoint && (this.Environment != null))
                {
                    // 2a) Force IsWindlocked property to TRUE if wind code demands it
                        if (
                            (this.Environment.Building != null)
                            && (this.Environment.Building.WindCode != null)
                            && (this.Environment.Building.WindCode.Settings.RadWindlocksMandatory)
                            )
                        {
                            this.IsWindlocked = true;
                        }

                    // 2b) Refresh RAD definitions option list (clear any customisation from previous tool use)
                        this.RefreshRadDefinitionsAvailable();

                    // 2c) Clear opening definition if Rad definition is set to "auto"
                        if (this.RadDefinition == null)
                        {
                            this.OpeningDefinition = null;
                        }

                    // 2d) Ensure DriveType has a local value
                        this.RefreshDriveTypesAvailable();
                        if (this.DriveTypePreference != null)
                        {
                            this.DriveTypePreference = this.Environment.GetLocalObjectInstance(this.DriveTypePreference);
                        }

                    // 2e) Ensure DriveSide has a value
                        if (this.DriveSide == OpeningSide.NONE)
                        {
                            this.DriveSide = OpeningSide.Left;
                        }
                }

            // STEP 3: Perform RAD-specific actions on step 2
                if (toolStep == AddOpeningToolStep.Step2Confirm && (this.Environment != null))
                {
                    
                }                
        }


        public void RefreshDriveTypesAvailable(bool refreshDriveTypePreference = true)
        {
            this._driveTypesAvailable = null;
            OnPropertyChanged(C_PROPNAME_DriveTypesAvailable);

            if (refreshDriveTypePreference)
            {
                this.DriveTypePreference = this.GetValidDriveType(this.DriveTypePreference);
                OnPropertyChanged(C_PROPNAME_DriveTypePreference);
                OnPropertyChanged(C_PROPNAME_DriveSupplierPartPreference);
            }
        }

        

        public void RefreshRadDefinitionsAvailable()
        {
            this._radDefinitionsAvailable = null;
            OnPropertyChanged(C_PROPNAME_RadDefinitionsAvailable);
        }


        protected override void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            // STEP 1: Call on base functionality
                base.OnPropertyChanged(e);


            // STEP 2: Perform actions
                switch (e.PropertyName)
                {
                    case C_PROPNAME_OpeningDefinition:
                        // Sync Drive Type
                            //var driveType = GetDriveType();

                            //this._driveTypesAvailable = null;
                            //OnPropertyChanged("DriveTypesAvailable");

                            //this.DriveType = driveType;
                            this.RefreshDriveTypesAvailable(refreshDriveTypePreference:true);
                        break;

                    case C_PROPNAME_RadDefinition:
                        // Ensure OpeningDefinition is set to automatically selected 
                        // roll-a-door series when required
                        this.RefreshOpeningDefinition();
                        break;

                    case C_PROPNAME_OpeningSizeMode:
                    case C_PROPNAME_OpeningWidth:
                    case C_PROPNAME_OpeningHeight:
                    case C_PROPNAME_IsWindlocked:
                        // Force re-build of Rad definitions available. 
                        // IMPORTANT: This must be done before calling OnOpeningAttributeChanged
                        this.RefreshRadDefinitionsAvailable();

                        // TODO: Link RAD series through different series master parts to allow consistency of selection when toggling Is Windlocked
                        //OnPropertyChanged(C_PROPNAME_OpeningDefinition);

                        // Ensure OpeningDefinition is set to automatically selected 
                        // roll-a-door series when required
                        this.RefreshOpeningDefinition();
                        break;
                }


            // STEP 3: Propogate property changes to new opening if we 
            //         are in step 2 of the tool
                var resultRad = this.Opening as RAD;
                if ((resultRad != null) && (this.ToolStep == AddOpeningToolStep.Step2Confirm))
                {
                    CMFSimplePropertySetCommand cmd = null;

                    switch (e.PropertyName)
                    {
                        case C_PROPNAME_RadDefinition:
                            cmd = new CMFSimplePropertySetCommand(
                                "Change RAD Type", "",
                                resultRad,
                                RAD.EntityType.PROPNAME_RadDefinition,
                                this.RadDefinition,
                                PropertySetArgs.SystemSpecifiedValue
                            )
                            {
                                Environment = this.Environment,
                                ExecuteInBatch = true
                            };
                            break;

                        case C_PROPNAME_DriveTypePreference:
                            cmd = new CMFSimplePropertySetCommand(
                                "Change RAD Drive Type", "",
                                resultRad,
                                RAD.EntityType.PROPNAME_DriveType,
                                this.DriveTypePreference,
                                PropertySetArgs.SystemSpecifiedValue
                            )
                            {
                                Environment = this.Environment,
                                ExecuteInBatch = true
                            };
                            break;

                        case C_PROPNAME_DriveSide:
                            cmd = new CMFSimplePropertySetCommand(
                                "Change RAD Drive Side", "",
                                resultRad,
                                RAD.EntityType.PROPNAME_DriveSide,
                                this.DriveSide,
                                PropertySetArgs.SystemSpecifiedValue
                            )
                            {
                                Environment = this.Environment,
                                ExecuteInBatch = true
                            };
                            break;

                        case C_PROPNAME_IsWindlocked:
                            cmd = new CMFSimplePropertySetCommand(
                                "Change RAD Windlock Status", "",
                                resultRad,
                                RAD.EntityType.PROPNAME_WindlockIsFitted,
                                this.IsWindlocked,
                                PropertySetArgs.SystemSpecifiedValue
                            )
                            {
                                Environment = this.Environment,
                                ExecuteInBatch = true
                            };
                            break;


                        case C_PROPNAME_DrivePartPreference:
                            cmd = new CMFSimplePropertySetCommand(
                                "Change RAD Drive Preference", "",
                                resultRad,
                                RAD.EntityType.PROPNAME_DrivePreference,
                                this.DriveTypePreference,
                                PropertySetArgs.SystemSpecifiedValue
                            )
                            {
                                Environment = this.Environment,
                                ExecuteInBatch = true
                            };
                            break;

                    }



                    if (cmd != null)
                        cmd.Execute();
                }

        }



        private void RefreshOpeningDefinition()
        {
            // STEP 1: Refresh Automatically selected RAD definition
                if (this.OpeningSizeModeIsManual)
                {
                    MetalFinish finish = this.OpeningFinish ?? this.Environment.Building.OpeningFinishEffective;
                    this.RadDefinitionAuto = RAD.GetRadDefinitionOptimum(this.RadDefinitionsAvailable, this.OpeningWidth, this.OpeningHeight, finish, this.IsWindlocked);
                }
                else
                {
                    this.RadDefinitionAuto = null;
                }

            // STEP 2: Update effective RAD definition
                this.OpeningDefinition = this.RadDefinition ?? this.RadDefinitionAuto;
        }



        protected Entity GetValidDriveType(Entity currentDriveType)
        {
            // STEP 1: Get current RAD definitiona and variation
                RadSupplierPart radDefinition = this.OpeningDefinition as RadSupplierPart;

                // Get effective rad variation, or reference to rad definition
                IRadPartVariation radVariation = this.RadVariationEffective ?? radDefinition;

                RadDriveSupplierPart currentDriveSupplierPart = currentDriveType as RadDriveSupplierPart;
                RadDrivePart currentDrivePart = RadDrivePart.GetRadDrivePartFromDriveType(currentDriveType);
                var radSupplierPartVariation = radVariation as RadSupplierPartVariation;

            // STEP 2: Get list of drive parts supported and ABORT if none are supported
                RadDriveSupplierPart[] drivePartsSupported = (radVariation != null) ? radVariation.DrivePartsSupportedList : null;
                if (drivePartsSupported == null || drivePartsSupported.Length == 0)
                {
                    if (radVariation != null)
                        return radVariation.DrivePartSupplied;

                    return null;
                }

            // STEP 3: Ensure drive supplier part is valid for current definition
                if (currentDriveSupplierPart != null) 
                {
                    if (drivePartsSupported.Contains(currentDriveSupplierPart))
                    {
                        // RETURN: Current drive type (as it is supplier-specific, and is valid)
                        return currentDriveSupplierPart;                        
                    }

                    // Current supplier part is not valid for current rad definition. Find closest match from master part
                    Entity result = RadDriveSupplierPart.GetRadDriveSupplierPartFromDriveType(currentDriveSupplierPart.Part, radDefinition, radSupplierPartVariation);
                    if (result != null)
                        return result;
                }

            // STEP 4: Try to pick closest supplier drive type from master drive part
                if (currentDrivePart != null)
                {
                    Entity result = RadDriveSupplierPart.GetRadDriveSupplierPartFromDriveType(currentDrivePart, radDefinition, radSupplierPartVariation);
                    if (result != null)
                        return result;
                }

            // RETURN: Default drive type
            return radVariation.DrivePartSupplied;
        }


        protected double GetOpeningMinClearanceTop(double openingHeight)
        {
            return (openingHeight <= 3000.0) ? 400.0 : 500.0;
        }

        //protected override double GetOpeningMinClearanceYTop(OpeningCreateCommandArgs args)
        //{
        //    // TODO: Account for Raking Beam here
        //    // TODO: Use Rad Part Variations here to get different door clearance based on height

        //    //var radArgs = Converters.CastTo<OpeningRadCreateCommandArgs>(args, "Invalid command args specified for AddOpeningRadTool.GetOpeningMinClearanceHEnd1. Expected {0} but got {1}.");
        //    //var result = radArgs.RadDefinitionEffective.DoorTopClearance;

        //    //if (args.Height > 3000 && result < 500.0)
        //    //    result = 500.0;

        //    //return result;

        //    return GetOpeningMinClearanceTop(args.Height);
        //}

        //protected override double GetOpeningMinClearanceHEnd1(OpeningCreateCommandArgs args)
        //{
        //    var radArgs = Converters.CastTo<OpeningRadCreateCommandArgs>(args, "Invalid command args specified for AddOpeningRadTool.GetOpeningMinClearanceHEnd1. Expected {0} but got {1}.");
        //    Boolean jambIsRequired = RAD.GetJambIsRequired(radArgs.Wall, radArgs.End1Anchor, radArgs.PreviousOpening);
        //    return RAD.GetSideClearance(WallEnd.End1, radArgs.Wall, radArgs.RadDefinitionEffective, radArgs.DriveSide, radArgs.DriveSupplierPart, jambIsRequired);
        //}
        //protected override double GetOpeningMinClearanceHEnd2(OpeningCreateCommandArgs args)
        //{
        //    var radArgs = Converters.CastTo<OpeningRadCreateCommandArgs>(args, "Invalid command args specified for AddOpeningRadTool.GetOpeningMinClearanceHEnd1. Expected {0} but got {1}.");
        //    Boolean jambIsRequired = RAD.GetJambIsRequired(radArgs.Wall, radArgs.End2Anchor, radArgs.NextOpening);
        //    return RAD.GetSideClearance(WallEnd.End2, radArgs.Wall, radArgs.RadDefinitionEffective, radArgs.DriveSide, radArgs.DriveSupplierPart, jambIsRequired);
        //}


        //protected override double GetOpeningMaxWidth(OpeningCreateCommandArgs args)
        //{
        //    var argsNative = Converters.CastTo<OpeningRadCreateCommandArgs>(args);

        //    // OPTION 1: Return maximum width of specified RAD definition
        //        if (argsNative.RadDefinition != null)
        //            return argsNative.RadDefinitionEffective.OpeningWidthMax;

        //    // OPTION 2: Return widest door possible using any of the available RADs
        //        double result = 0.0;
        //        foreach (var rad in argsNative.RadDefinitionsAvailable)
        //        {
        //            result = Math.Max(rad.OpeningWidthMax, result);
        //        }
        //        return result;
        //}

        //protected override double GetOpeningMaxHeight(OpeningCreateCommandArgs args)
        //{
        //    var argsNative = Converters.CastTo<OpeningRadCreateCommandArgs>(args);
        //    if (argsNative.RadDefinitionEffective != null)
        //        return argsNative.RadDefinitionEffective.OpeningHeightMax;

        //    throw new Exception("Cannot get maximum opening height - no RAD definition has been specified in creation arguments");
        //}


        #endregion // AddOpeningTool Implementation

    }
}

#region Discards

/*
        protected override bool DoFillOpeningCreateCommandArgsAutoSize(OpeningCreateCommandArgs args, WallSectionCollection wallBounds, ModelVerticalRect openingBoundsAvailable)
        {
            const double C_WIDTH_INCREMENT = 10.0;
            const double C_HEIGHT_INCREMENT = 10.0;

            // STEP 1: Initialise working variables
                var argsNative = Converters.CastTo<OpeningRadCreateCommandArgs>(args);
                RadSupplierPart radDefinitionResult = null;

            // STEP 2: Determine maximum size of opening that could be achieved with 
            //         each type of RAD
                var candidateRads = new List<RadSupplierPart>();
                double openingWidthResult = 0.0;
                double openingHeightResult = 0.0;


                // Limit RADs to be inspected to either: a single RAD definition, or all available 
                // RAD definitions (if we have been told to "select automatically")
                IEnumerable<RadSupplierPart> radDefinitions = (argsNative.RadDefinition != null)
                                                                  ? new[] {argsNative.RadDefinition}
                                                                  : argsNative.RadDefinitionsAvailable;

                foreach (var radDefinition in radDefinitions)
                {
                    double openingWidth;
                    double openingHeight;

                    if (!radDefinition.GetBestFitOpeningSize(argsNative, wallBounds, openingBoundsAvailable, out openingWidth, out openingHeight))
                    {
                        // The door will not fit into the available space
                        continue;
                    }

                    // Determine whether this RAD definition yields the largest size door, or an equal-largest size door 
                    // with rad definitions investigated so far.
                    if (
                        openingWidth.IsGreaterThan(openingWidthResult, toleranceMode:ToleranceMode.Exclusive) 
                        || (openingHeight.IsGreaterThan(openingHeightResult, 100.0, ToleranceMode.Exclusive) && openingWidth > openingWidthResult - 100.0)
                        || (openingWidth * openingHeight).IsGreaterThan((openingWidthResult * openingHeightResult), tolerance:1000.0, toleranceMode:ToleranceMode.Exclusive))
                    {
                        // This RAD definition gives the widest door, or a door that is notably taller 
                        // and not significantly narrower, or a door with a significantly larger area. 
                        // This is the BEST fit door - remove all others

                        openingWidthResult = openingWidth;
                        openingHeightResult = openingHeight;
                        candidateRads.Clear();
                        candidateRads.Add(radDefinition);
                    }
                    else if (openingHeight.IsEQ(openingHeightResult, 10.0) && openingWidth.IsIsEqualToCoordinateningWidthResult, 10.0))
                    {
                        // This RAD definition gives an opening of (near enough) equal size to the current best fit door
                        candidateRads.Add(radDefinition);
                    }
                }

            // STEP 2: For the maximum size RAD, determine the cheapest
                if (candidateRads.Count > 1)
                {
                    MetalFinish finish = argsNative.OpeningFinish ?? this.Environment.Building.OpeningFinishEffective;
                    radDefinitionResult = RAD.GetRadDefinition(candidateRads, openingWidthResult, openingHeightResult, finish, argsNative.IsWindlocked);
                } 
                else if (candidateRads.Count == 1)
                {
                    radDefinitionResult = candidateRads[0];
                }

                if (radDefinitionResult == null)
                {
                    // RETURN: FAILURE (No door will fit the space!)
                    return false;
                }

            // STEP 3: Populate Args
                args.OpeningDefinition = radDefinitionResult;
                args.Width = openingWidthResult;
                args.Height = openingHeightResult;

            // STEP 4: Clean up width / height
                // 4a) Round width to nearest increment if the door is *NOT* a candidate for 
                //     jambless construction (in which case we want to maximise the width of 
                //     the door precisely to eliminate the jamb)
                bool end1JambRequired = RAD.GetJambIsRequired(args.Wall, args.End1Anchor, args.PreviousOpening);
                bool end2JambRequired = RAD.GetJambIsRequired(args.Wall, args.End2Anchor, args.NextOpening);
                if (end1JambRequired || end2JambRequired)
                {
                    args.Width = Math.Truncate(args.Width / C_WIDTH_INCREMENT) * C_WIDTH_INCREMENT;
                }

                // 4b) Round height to nearest increment
                args.Height = Math.Truncate(args.Height / C_HEIGHT_INCREMENT) * C_HEIGHT_INCREMENT;

            // RETURN: SUCCESS (found a door to fit)
            return true;
        }

        //protected override void DoFillOpeningDefinitionToBestFit(OpeningCreateCommandArgs args, double widthAvailable, double heightAvailable)
        //{
        //    // TODO: Move this to RAD class and embody all logic required to optimise clearances on left/right/top

        //    var argsNative = Converters.CastTo<OpeningRadCreateCommandArgs>(args);

        //    var candidateRads = new List<RadSupplierPart>(argsNative.RadDefinitionsAvailable.Count);

        //    // TEST 1: Find Rads that will accomodate the target width/height completely
        //        foreach (var rad in argsNative.RadDefinitionsAvailable)
        //        {
        //            var provisionalOpeningHeight = Math.Min(heightAvailable, rad.OpeningHeightMax);

        //            var targetDoorWidth = rad.OpeningWidthToDoorWidth(widthAvailable);
        //            var targetDoorHeight = rad.OpeningHeightToDoorHeight(heightAvailable - rad.GetTopClearance(provisionalOpeningHeight));

        //            if (rad.WidthConstraint.Contains(targetDoorWidth) && rad.HeightConstraint.Contains(targetDoorHeight))
        //            {
        //                candidateRads.Add(rad);
        //            }
        //        }

        //    // TEST 2: If no Rads were found that would accomodate the target size completely, then find the one that matches 
        //    //         closest - favouring height before width
        //        if (candidateRads.Count == 0)
        //        {
        //            RadSupplierPart radOptimal = null;
        //            double heightShortfallOptimal = double.MaxValue;
        //            double widthShortfallOptimal = double.MaxValue;
        //            foreach (var rad in argsNative.RadDefinitionsAvailable)
        //            {
        //                var heightShortfall = heightAvailable - rad.DoorTopClearance - rad.OpeningHeightMax;
        //                var widthShortfall = widthAvailable - rad.OpeningWidthMax;

        //                if (
        //                    (heightShortfall < heightShortfallOptimal)
        //                    ||
        //                    (heightShortfall.IsNeIsEqualToCoordinateghtShortfallOptimal) && (widthShortfall < widthShortfallOptimal))
        //                    )
        //                {
        //                    heightShortfallOptimal = heightShortfall;
        //                    widthShortfallOptimal = widthShortfall;
        //                    radOptimal = rad;
        //                }
        //            }

        //            if (radOptimal != null)
        //            {
        //                argsNative.OpeningDefinition = radOptimal;
        //                return;
        //            }   
        //        }

        //    // TEST 3: Get cheapest Rad Definition (if multiple definitions are found)
        //        // TODO: Remove magic number (400) here
        //        argsNative.OpeningDefinition = RAD.GetRadDefinition(
        //            candidateRads, 
        //            widthAvailable, 
        //            heightAvailable - GetOpeningMinClearanceTop(heightAvailable - 400.0), 
        //            argsNative.IsWindlocked
        //        );
        //}

 */
#endregion // Discards