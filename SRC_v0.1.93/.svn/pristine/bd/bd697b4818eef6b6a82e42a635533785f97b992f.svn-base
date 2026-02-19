using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.CMF.Storage;
using ForeSite.Designer.MaterialList;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.Designer.WindCode
{
    #region Supporting Types

    public enum WindCodeMainBuildingRafterScheduleSource : int
    {
        FromColumnRafterSchedule = 1,
        FromRafterSchedule = 2
    }

    #endregion


    public class WindCodeSettings : Entity
    {
        #region Property Name Constants

        protected const string C_PROPNAME_PartScheduleColumnBaseJointStandard = "PartSchedule.ColumnBaseJointStandard";
        protected const string C_PROPNAME_PartScheduleColumnBaseJointCastIn = "PartSchedule.ColumnBaseJointCastIn";
        protected const string C_PROPNAME_PartScheduleColumnBaseJointLegInGround = "PartSchedule.ColumnBaseJointLegInGround";

        protected const string C_PROPNAME_PartScheduleMullionBaseJointStandard = "PartSchedule.MullionBaseJointStandard";
        protected const string C_PROPNAME_PartScheduleMullionBaseJointCastIn = "PartSchedule.MullionBaseJointCastIn";
        protected const string C_PROPNAME_PartScheduleMullionBaseJointLegInGround = "PartSchedule.MullionBaseJointLegInGround";

        protected const string C_PROPNAME_PartScheduleApexJoint = "PartSchedule.ApexJoint";
        protected const string C_PROPNAME_PartScheduleApexTieToRafterJoint = "PartSchedule.ApexTieToRafterJoint";

        protected const string C_PROPNAME_PartScheduleKneeJointLeft = "PartSchedule.KneeJointLeft";
        protected const string C_PROPNAME_PartScheduleKneeJointRight = "PartSchedule.KneeJointRight";
        
        protected const string C_PROPNAME_PartScheduleKneeBraceToRafterJoint = "PartSchedule.KneeBraceToRafterJoint";
        protected const string C_PROPNAME_PartScheduleKneeBraceToColumnJoint = "PartSchedule.KneeBraceToColumnJoint";

        protected const string C_PROPNAME_PartScheduleRakingBeamToColumnJointLeft = "PartSchedule.RakingBeamToColumnJointLeft";
        protected const string C_PROPNAME_PartScheduleRakingBeamToColumnJointRight = "PartSchedule.RakingBeamToColumnJointRight";
        protected const string C_PROPNAME_PartScheduleRakingBeamToRafterJointLeft = "PartSchedule.RakingBeamToRafterJointLeft";
        protected const string C_PROPNAME_PartScheduleRakingBeamToRafterJointRight = "PartSchedule.RakingBeamToRafterJointRight";

        protected const string C_PROPNAME_PartScheduleAwningColumnBaseJointStandard = "PartSchedule.AwningColumnBaseJointStandard";
        protected const string C_PROPNAME_PartScheduleAwningColumnBaseJointCastIn = "PartSchedule.AwningColumnBaseJointCastIn";
        protected const string C_PROPNAME_PartScheduleAwningColumnBaseJointLegInGround = "PartSchedule.AwningColumnBaseJointLegInGround";

        protected const string C_PROPNAME_PartScheduleAwningColumnToRafterJoint = "PartSchedule.AwningColumnToRafterJoint";

        protected const string C_PROPNAME_PartScheduleAwningEndRafterToPurlinJoint = "PartSchedule.AwningEndRafterToPurlinJoint";
        protected const string C_PROPNAME_PartScheduleAwningIntermediateRafterToPurlinJoint = "PartSchedule.AwningIntermediateRafterToPurlinJoint";

        protected const string C_PROPNAME_PartScheduleBarnAwningRafterToMainBuildingJoint = "PartSchedule.BarnAwningRafterToMainBuildingJoint";
        protected const string C_PROPNAME_PartScheduleStandardAwningRafterToMainBuildingJoint = "PartSchedule.StandardAwningRafterToMainBuildingJoint";

        protected const string C_PROPNAME_PartScheduleEndWallMullionToRafterJoint = "PartSchedule.EndWallMullionToRafterJoint";
        protected const string C_PROPNAME_PartScheduleEndWallMullionBaseJointStandard = "PartSchedule.EndWallMullionBaseJointStandard";
        protected const string C_PROPNAME_PartScheduleEndWallMullionBaseJointCastIn = "PartSchedule.EndWallMullionBaseJointCastIn";
        protected const string C_PROPNAME_PartScheduleEndWallMullionBaseJointLegInGround = "PartSchedule.EndWallMullionBaseJointLegInGround";

        protected const string C_PROPNAME_PartScheduleEndWallRADMullionToRafterJoint = "PartSchedule.EndWallRADMullionToRafterJoint";
        protected const string C_PROPNAME_PartScheduleEndWallRADMullionBaseJointStandard = "PartSchedule.EndWallRADMullionBaseJointStandard";
        protected const string C_PROPNAME_PartScheduleEndWallRADMullionBaseJointCastIn = "PartSchedule.EndWallRADMullionBaseJointCastIn";
        protected const string C_PROPNAME_PartScheduleEndWallRADMullionBaseJointLegInGround = "PartSchedule.EndWallRADMullionBaseJointLegInGround";

        protected const string C_PROPNAME_PartScheduleEndWallPADoorMullionToRafterJoint = "PartSchedule.EndWallPADoorMullionToRafterJoint";
        protected const string C_PROPNAME_PartScheduleEndWallPADoorMullionBaseJointStandard = "PartSchedule.EndWallPADoorMullionBaseJointStandard";
        protected const string C_PROPNAME_PartScheduleEndWallPADoorMullionBaseJointCastIn = "PartSchedule.EndWallPADoorMullionBaseJointCastIn";
        protected const string C_PROPNAME_PartScheduleEndWallPADoorMullionBaseJointLegInGround = "PartSchedule.EndWallPADoorMullionBaseJointLegInGround";

        protected const string C_PROPNAME_PartScheduleSideWallMullionTopJoint = "PartSchedule.SideWallMullionTopJoint";
        protected const string C_PROPNAME_PartScheduleSideWallMullionBaseJointStandard = "PartSchedule.SideWallMullionBaseJointStandard";
        protected const string C_PROPNAME_PartScheduleSideWallMullionBaseJointCastIn = "PartSchedule.SideWallMullionBaseJointCastIn";
        protected const string C_PROPNAME_PartScheduleSideWallMullionBaseJointLegInGround = "PartSchedule.SideWallMullionBaseJointLegInGround";

        protected const string C_PROPNAME_PartScheduleSideWallRADMullionTopJoint = "PartSchedule.SideWallRADMullionTopJoint";
        protected const string C_PROPNAME_PartScheduleSideWallRADMullionBaseJointStandard = "PartSchedule.SideWallRADMullionBaseJointStandard";
        protected const string C_PROPNAME_PartScheduleSideWallRADMullionBaseJointCastIn = "PartSchedule.SideWallRADMullionBaseJointCastIn";
        protected const string C_PROPNAME_PartScheduleSideWallRADMullionBaseJointLegInGround = "PartSchedule.SideWallRADMullionBaseJointLegInGround";

        protected const string C_PROPNAME_PartScheduleSideWallPADoorMullionTopJoint = "PartSchedule.SideWallPADoorMullionTopJoint";
        protected const string C_PROPNAME_PartScheduleSideWallPADoorMullionBaseJointStandard = "PartSchedule.SideWallPADoorMullionBaseJointStandard";
        protected const string C_PROPNAME_PartScheduleSideWallPADoorMullionBaseJointCastIn = "PartSchedule.SideWallPADoorMullionBaseJointCastIn";
        protected const string C_PROPNAME_PartScheduleSideWallPADoorMullionBaseJointLegInGround = "PartSchedule.SideWallPADoorMullionBaseJointLegInGround";

        protected const string C_PROPNAME_PartScheduleEavePurlinToColumnJointNoJoin = "PartSchedule.EavePurlinToColumnJointNoJoin";
        protected const string C_PROPNAME_PartScheduleEavePurlinToColumnJointWithJoin = "PartSchedule.EavePurlinToColumnJointWithJoin";

        protected const string C_PROPNAME_PartScheduleBuildingRafterToPurlinJoint = "PartSchedule.BuildingRafterToPurlinJoint";

        protected const string C_PROPNAME_PartScheduleMullionToGirtJoint = "PartSchedule.MullionToGirtJoint";
        protected const string C_PROPNAME_PartScheduleRADMullionToGirtJoint = "PartSchedule.RADMullionToGirtJoint";
        protected const string C_PROPNAME_PartSchedulePADoorMullionToGirtJoint = "PartSchedule.PADoorMullionToGirtJoint";
        protected const string C_PROPNAME_PartScheduleWindowUprightToGirtJoint = "PartSchedule.WindowUprightToGirtJoint";

        protected const string C_PROPNAME_PartScheduleColumnToGirtJoint = "PartSchedule.ColumnToGirtJoint";
        protected const string C_PROPNAME_PartScheduleAwningColumnToGirtJoint = "PartSchedule.AwningColumnToGirtJoint";

        protected const string C_PROPNAME_PartScheduleStubBraceToMullionJoint = "PartSchedule.StubBraceToMullionJoint";
        protected const string C_PROPNAME_PartScheduleStubBraceToPurlinJoint = "PartSchedule.StubBraceToPurlinJoint ";


        private const string C_PROPNAME_PartScheduleBuildingComponent = "PartSchedule.BuildingComponent";

        private const string C_PROPNAME_PartScheduleWallSpanComponent = "PartSchedule.WallSpanComponent";
        private const string C_PROPNAME_PartScheduleEndWallSpanComponent = "PartSchedule.EndWallSpanComponent";
        private const string C_PROPNAME_PartScheduleSideWallSpanComponent = "PartSchedule.SideWallSpanComponent";

        private const string C_PROPNAME_PartSchedulePortalFrameComponent = "PartSchedule.PortalFrameComponent";
        private const string C_PROPNAME_PartSchedulePortalFrameRakingBeamComponent = "PartSchedule.PortalFrameRakingBeamComponent";
        private const string C_PROPNAME_PartSchedulePortalFrameColumnComponent = "PartSchedule.PortalFrameColumnComponent";

        private const string C_PROPNAME_PartScheduleAwningComponent = "PartSchedule.AwningComponent";
        private const string C_PROPNAME_PartScheduleBarnAwningComponent = "PartSchedule.BarnAwningComponent";
        private const string C_PROPNAME_PartScheduleStandardAwningComponent = "PartSchedule.StandardAwningComponent";

        private const string C_PROPNAME_PartScheduleAwningFrameComponent = "PartSchedule.AwningFrameComponent";
        private const string C_PROPNAME_PartScheduleBarnAwningFrameComponent = "PartSchedule.BarnAwningFrameComponent";
        private const string C_PROPNAME_PartScheduleStandardAwningFrameComponent = "PartSchedule.StandardAwningFrameComponent";

        private const string C_PROPNAME_PartScheduleOpeningComponent = "PartSchedule.OpeningComponent";
        private const string C_PROPNAME_PartScheduleRADComponent = "PartSchedule.RADComponent";
        private const string C_PROPNAME_PartScheduleClearOpeningComponent = "PartSchedule.ClearOpeningComponent";
        private const string C_PROPNAME_PartScheduleWindowComponent = "PartSchedule.WindowComponent";
        private const string C_PROPNAME_PartSchedulePADoorComponent = "PartSchedule.PADoorComponent";

        private const string C_PROPNAME_PartScheduleMullionComponent = "PartSchedule.MullionComponent";
        private const string C_PROPNAME_PartScheduleFloorSectionComponent = "PartSchedule.FloorSectionComponent";

        private const string C_PROPNAME_PartScheduleFootingComponent = "PartSchedule.FootingComponent";

        


        #endregion // Property Name Constants


        #region Constructors

        /// <summary>
        /// Instantiate a new instance of this Entity type, using the default Entity class (if no other class 
        /// is specified within the args argument)
        /// </summary>
        /// <param name="environment">
        /// Reference to the environment that will contain the entity instance
        /// </param>
        /// <param name="args">
        /// Optional entity initialisation args. This can be used to initialise an 
        /// existing object from storage, or specify whether a new object should be virtual. The 
        /// CMF class associated with the entity can also be overriden using the .Class property.
        /// </param>
        public WindCodeSettings(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region CMF Methods


        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
            OperationResult result = base.DoInitializeNew(args);
            if (!result.IsSuccess())
                return result;

            // TODO: Find out why setting enum value as an Int works, whereas native Int won't match valuesettings allowedvalues
            Property property = this.Environment.Properties[EntityType.PROPID_MainBuildingRafterScheduleSource];
            InitializePropertyValue(property, new SimplePropertyValue(this, property, (int)WindCodeMainBuildingRafterScheduleSource.FromColumnRafterSchedule));

            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion // CMF Methods



        /// <summary>
        /// Specifies the maximum length that an opening jamb may be, before it must be in close proximity to a mullion
        /// </summary>
        public virtual double OpeningJambLengthUnsupportedMaximum
        {
            get { return 4000.0; }
        }

        /// <summary>
        /// Specifies the maximum distance from a mullion that an opening jamb may be located, and be considered "supported"
        /// </summary>
        public virtual double OpeningJambSupportedProximity
        {
            get { return 1000.0; }
        }



        public OrderedCollectionPropertyValue RoofPitchesAvailable
        {
            get { return GetPropertyValue<OrderedCollectionPropertyValue>(EntityType.PROPNAME_RoofPitchesAvailable); }
            set { SetPropertyValue(EntityType.PROPNAME_RoofPitchesAvailable, value); }
        }

        public NumericRange MainBuildingLengthConstraints
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_MainBuildingLengthConstraints, new NumericRange()); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_MainBuildingLengthConstraints, value); }
        }

        public NumericRange MainBuildingSpanConstraints
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_MainBuildingSpanConstraints, new NumericRange()); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_MainBuildingSpanConstraints, value); }
        }

        public NumericRange MainBuildingHeightConstraints
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_MainBuildingHeightConstraints, new NumericRange()); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_MainBuildingHeightConstraints, value); }
        }

        public OrderedChildEntityPropertyValue MainBuildingColumnRafterSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_MainBuildingColumnRafterSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_MainBuildingColumnRafterSchedule, value); }
        }

        public IEnumerable<BuildingColumnAndRafterSchedule> MainBuildingColumnRafterScheduleItems
        {
            get { return this.MainBuildingColumnRafterSchedule.GetValuesAs<BuildingColumnAndRafterSchedule>(); }
        }

        public WindCodeMainBuildingRafterScheduleSource MainBuildingRafterScheduleSource
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_MainBuildingRafterScheduleSource, (WindCodeMainBuildingRafterScheduleSource)0); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_MainBuildingRafterScheduleSource, value); }
        }

        public OrderedChildEntityPropertyValue MainBuildingRafterSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_MainBuildingRafterSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_MainBuildingRafterSchedule, value); }
        }


        public OrderedChildEntityPropertyValue MainBuildingApexTieSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_MainBuildingApexTieSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_MainBuildingApexTieSchedule, value); }
        }
        public IEnumerable<BuildingApexTieSchedule> MainBuildingApexTieScheduleItems
        {
            get { return this.MainBuildingApexTieSchedule.GetValuesAs<BuildingApexTieSchedule>(); }
        }




        public OrderedChildEntityPropertyValue MainBuildingKneeBraceSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_MainBuildingKneeBraceSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_MainBuildingKneeBraceSchedule, value); }
        }
        public IEnumerable<BuildingKneeBraceSchedule> MainBuildingKneeBraceScheduleItems
        {
            get { return this.MainBuildingKneeBraceSchedule.GetValuesAs<BuildingKneeBraceSchedule>(); }
        }

        public OrderedChildEntityPropertyValue MainBuildingMullionSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_MainBuildingMullionSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_MainBuildingMullionSchedule, value); }
        }
        public IEnumerable<BuildingMullionSchedule> MainBuildingMullionScheduleItems
        {
            get { return this.MainBuildingMullionSchedule.GetValuesAs<BuildingMullionSchedule>(); }
        }


        public OrderedChildEntityPropertyValue MainBuildingRakingBeamSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_MainBuildingRakingBeamSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_MainBuildingRakingBeamSchedule, value); }
        }
        public IEnumerable<BuildingRakingBeamSchedule> MainBuildingRakingBeamScheduleItems
        {
            get { return this.MainBuildingRakingBeamSchedule.GetValuesAs<BuildingRakingBeamSchedule>(); }
        }

        public OrderedChildEntityPropertyValue MainBuildingBaySizeMaxSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_MainBuildingBaySizeMaxSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_MainBuildingBaySizeMaxSchedule, value); }
        }

        public IEnumerable<BuildingBaySizeMaxSchedule> MainBuildingBaySizeMaxScheduleItems
        {
            get { return this.MainBuildingBaySizeMaxSchedule.GetValuesAs<BuildingBaySizeMaxSchedule>(); }
        }


        public OrderedChildEntityPropertyValue MainBuildingGirtPurlinLateralBracingSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_MainBuildingGirtPurlinLateralBracingSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_MainBuildingGirtPurlinLateralBracingSchedule, value); }
        }

        public OrderedChildEntityPropertyValue MainBuildingColumnLateralBracingSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_MainBuildingColumnLateralBracingSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_MainBuildingColumnLateralBracingSchedule, value); }
        }

        public OrderedChildEntityPropertyValue MainBuildingRafterLateralBracingSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_MainBuildingRafterLateralBracingSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_MainBuildingRafterLateralBracingSchedule, value); }
        }

        public double MainBuildingEavePurlinLengthMaximum
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_MainBuildingEavePurlinLengthMaximum, 0.0); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_MainBuildingEavePurlinLengthMaximum, value); }
        }


        public LinearMetal GirtMaterial
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_GirtMaterial, (LinearMetal)null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_GirtMaterial, value); }
        }

        public double GirtLengthMaximum
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_GirtLengthMaximum, 0.0); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_GirtLengthMaximum, value); }
        }

        

        public OrderedChildEntityPropertyValue GirtSpacingSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_GirtSpacingSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_GirtSpacingSchedule, value); }
        }


        public LinearMetal PurlinMaterial
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_PurlinMaterial, (LinearMetal)null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_PurlinMaterial, value); }
        }

        public double PurlinLengthMaximum
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_PurlinLengthMaximum, 0.0); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_PurlinLengthMaximum, value); }
        }

        public OrderedChildEntityPropertyValue PurlinSpacingSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_PurlinSpacingSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_PurlinSpacingSchedule, value); }
        }


        public OrderedChildEntityPropertyValue MainBuildingFootingPiersSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_MainBuildingFootingPiersSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_MainBuildingFootingPiersSchedule, value); }
        }

        public OrderedChildEntityPropertyValue MainBuildingFootingMassSlabSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_MainBuildingFootingMassSlabSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_MainBuildingFootingMassSlabSchedule, value); }
        }


        public double AwningOpenRoofPitch
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_AwningOpenRoofPitch, 0.0); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_AwningOpenRoofPitch, value); }
        }

        public double AwningEnclosedRoofPitch
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_AwningEnclosedRoofPitch, 0.0); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_AwningEnclosedRoofPitch, value); }
        }

        public NumericRange AwningSpanConstraints
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_AwningSpanConstraints, new NumericRange()); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_AwningSpanConstraints, value); }
        }

        public OrderedChildEntityPropertyValue AwningColumnRafterSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_AwningColumnRafterSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_AwningColumnRafterSchedule, value); }
        }
        public IEnumerable<AwningColumnAndRafterSchedule> AwningColumnRafterScheduleItems
        {
            get { return this.AwningColumnRafterSchedule.GetValuesAs<AwningColumnAndRafterSchedule>(); }
        }

        public double? AwningPurlinsMaxSpacing
        {
            get { return GetSimplePropertyValue<double?>(EntityType.PROPNAME_AwningPurlinsMaxSpacing, (double?)null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_AwningPurlinsMaxSpacing, value); }
        }

        public double? AwningMaxSpan
        {
            get { return GetSimplePropertyValue<double?>(EntityType.PROPNAME_AwningMaxSpan, (double?)null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_AwningMaxSpan, value); }
        }

        /// <summary>
        /// Specifies members for awning columns and rafters where a raking beam is used
        /// </summary>
        public OrderedChildEntityPropertyValue AwningColumnRafterScheduleRakingBeam
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_AwningColumnRafterScheduleRakingBeam); }
            set { SetPropertyValue(EntityType.PROPNAME_AwningColumnRafterScheduleRakingBeam, value); }
        }
        public IEnumerable<AwningRakingBeamSchedule> AwningColumnRafterScheduleRakingBeamItems
        {
            get { return this.AwningColumnRafterScheduleRakingBeam.GetValuesAs<AwningRakingBeamSchedule>(); }
        }

        /// <summary>
        /// Returns TRUE if awnings are allowed. This is based on whether there are any 
        /// items in the awning member schedules. Awnings can be disabled for a given 
        /// wind-code by clearing all items from the awning column/rafter schedule.
        /// </summary>
        public bool AwningIsAllowed
        {
            get { return this.AwningMaxSpan != null && this.AwningMaxSpan.Value > 0.0 && this.AwningColumnRafterSchedule.Count > 0; }
        }


        
        public OrderedChildEntityPropertyValue AwningRakingBeamSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_AwningRakingBeamSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_AwningRakingBeamSchedule, value); }
        }
        public IEnumerable<AwningRakingBeamSchedule> AwningRakingBeamScheduleItems
        {
            get { return this.AwningRakingBeamSchedule.GetValuesAs<AwningRakingBeamSchedule>(); }
        }


        public OrderedChildEntityPropertyValue AwningPurlinSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_AwningPurlinSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_AwningPurlinSchedule, value); }
        }
        public IEnumerable<AwningPurlinSchedule> AwningPurlinScheduleItems
        {
            get { return this.AwningPurlinSchedule.GetValuesAs<AwningPurlinSchedule>(); }
        }



        public OrderedChildEntityPropertyValue AwningPurlinScheduleRakingBeam
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_AwningPurlinScheduleRakingBeam); }
            set { SetPropertyValue(EntityType.PROPNAME_AwningPurlinScheduleRakingBeam, value); }
        }
        public IEnumerable<AwningRakingBeamSchedule> AwningPurlinScheduleRakingBeamItems
        {
            get { return this.AwningPurlinScheduleRakingBeam.GetValuesAs<AwningRakingBeamSchedule>(); }
        }






        public double AwningEavePurlinLengthMaximum
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_AwningEavePurlinLengthMaximum, 0.0); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_AwningEavePurlinLengthMaximum, value); }
        }

        

        public OrderedChildEntityPropertyValue AwningFootingNoSlabSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_AwningFootingNoSlabSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_AwningFootingNoSlabSchedule, value); }
        }

        public OrderedChildEntityPropertyValue AwningFootingSlabSchedule
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_AwningFootingSlabSchedule); }
            set { SetPropertyValue(EntityType.PROPNAME_AwningFootingSlabSchedule, value); }
        }


        public bool RadWindlocksMandatory
        {
            get { return GetSimplePropertyValue<bool>(EntityType.PROPNAME_RadWindlocksMandatory, false); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_RadWindlocksMandatory, value); }
        }

        public NumericRange RadWidthConstraints
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_RadWidthConstraints, new NumericRange()); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_RadWidthConstraints, value); }
        }

        public NumericRange RadHeightConstraints
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_RadHeightConstraints, new NumericRange()); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_RadHeightConstraints, value); }
        }

        /// <summary>
        /// Returns valid materials for use as roof sheeting, as per materials configured 
        /// with purlin spacings. If a particular sheeting type has no entry in the Purlin 
        /// Spacing schedule then it is not allowed as a roofing material.
        /// </summary>
        public SheetMetal[] RoofMaterialConstraints
        {
            get { return GetSheetMetalProfilesAvailable(this.PurlinSpacingSchedule); }
        }

        /// <summary>
        /// Returns valid materials for use as wall sheeting, as per materials configured 
        /// with girt spacings. If a particular sheeting type has no entry in the Girt 
        /// Spacing schedule then it is not allowed as a wall material.
        /// </summary>
        public SheetMetal[] WallMaterialConstraints
        {
            get { return GetSheetMetalProfilesAvailable(this.GirtSpacingSchedule); }
        }

        #region Helper Methods


        private SheetMetal[] GetSheetMetalProfilesAvailable(CollectionPropertyValue engineeringSchedule)
        {
            if (engineeringSchedule == null)
                return new SheetMetal[0];

            var result = new SheetMetal[engineeringSchedule.Count];

            int i = 0;
            foreach (var item in engineeringSchedule.GetValuesAs<SheetMetalEngineeringProfile>())
            {
                result[i] = item.Part;
                i++;
            }

            if (i < result.Length)
            {
                Debug.Print("WARNING: GetSheetMetalProfilesAvailable() found fewer items than source collection. Some items may be null or contain invalid values!");
                var resultSource = result;
                result = new SheetMetal[i];

                Array.Copy(resultSource, result, i);
            }

            return result;
        }

        #endregion // Helper Methods



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("6A78C99A-EF49-4D7D-AC79-200340B99343");

            public static readonly Guid CMF_SCHEMAID_AwningExtra = new Guid("41D93658-152C-491D-8CA0-95C9E176F08B");

            public static readonly Guid CMF_CLASSID = new Guid("DFC6AAD5-1241-41A8-9EB1-D26F742AF371");
            public const string CMF_CLASSNAME = "ForeSite.Designer.WindCodeSettings";

            #region Wind Code Parameters

            public const string PROPNAME_RoofPitchesAvailable = "WindCodeSettings.RoofPitchesAvailable";
            public static readonly Guid PROPID_RoofPitchesAvailable = new Guid("9240E77C-683E-49C7-9D67-D82AE0A27D7D");

            public const string PROPNAME_MainBuildingSpanConstraints = "WindCodeSettings.MainBuildingSpanConstraints";
            public static readonly Guid PROPID_MainBuildingSpanConstraints = new Guid("62637EE9-3B9C-482C-A4E0-786B529DE8D2");

            public const string PROPNAME_MainBuildingHeightConstraints = "WindCodeSettings.MainBuildingHeightConstraints";
            public static readonly Guid PROPID_MainBuildingHeightConstraints = new Guid("EEA88D37-B345-4586-9DB6-1E54D28200F6");

            public const string PROPNAME_MainBuildingLengthConstraints = "WindCodeSettings.MainBuildingLengthConstraints";
            public static readonly Guid PROPID_MainBuildingLengthConstraints = new Guid("0B4C6C0E-A403-4CE8-A2D9-8FE8B6E0A707");


            public const string PROPNAME_MainBuildingColumnRafterSchedule = "WindCodeSettings.MainBuildingColumnRafterSchedule";
            public static readonly Guid PROPID_MainBuildingColumnRafterSchedule = new Guid("AFC6C611-35BB-40D2-A225-00DF0DDCBD5B");

            public const string PROPNAME_MainBuildingRafterScheduleSource = "WindCodeSettings.MainBuildingRafterScheduleSource";
            public static readonly Guid PROPID_MainBuildingRafterScheduleSource = new Guid("9DB86217-B27D-4F09-A19B-02D87FECFEEE");

            public const string PROPNAME_MainBuildingRafterSchedule = "WindCodeSettings.MainBuildingRafterSchedule";
            public static readonly Guid PROPID_MainBuildingRafterSchedule = new Guid("8D7FFD30-43BF-4F48-826A-0ADAC4DF51C3");


            public const string PROPNAME_MainBuildingApexTieSchedule = "WindCodeSettings.MainBuildingApexTieSchedule";
            public static readonly Guid PROPID_MainBuildingApexTieSchedule = new Guid("9D2E00E3-1C59-4D59-B7A4-D313DC85D010");

            public const string PROPNAME_MainBuildingKneeBraceSchedule = "WindCodeSettings.MainBuildingKneeBraceSchedule";
            public static readonly Guid PROPID_MainBuildingKneeBraceSchedule = new Guid("2AA25F16-D868-4FC8-ABD6-E29C984279A2");


            public const string PROPNAME_MainBuildingGirtPurlinLateralBracingSchedule = "WindCodeSettings.MainBuildingGirtPurlinLateralBracingSchedule";
            public static readonly Guid PROPID_MainBuildingGirtPurlinLateralBracingSchedule = new Guid("B39606AE-F4C2-4D6C-8A09-31C98D483631");

            public const string PROPNAME_MainBuildingEavePurlinLengthMaximum = "WindCodeSettings.MainBuildingEavePurlinLengthMaximum";
            public static readonly Guid PROPID_MainBuildingEavePurlinLengthMaximum = new Guid("8C48C66B-2BBF-4CE1-A493-AEC8783EB5DC");



            public const string PROPNAME_GirtMaterial = "WindCodeSettings.GirtMaterial";
            public static readonly Guid PROPID_GirtMaterial = new Guid("BD0F7128-C35E-47F8-8E21-AC86D7B4A4E8");

            public const string PROPNAME_GirtLengthMaximum = "WindCodeSettings.GirtLengthMaximum";
            public static readonly Guid PROPID_GirtLengthMaximum = new Guid("5C069222-B25D-404C-A1FF-1D45FD41C0FD");

            public const string PROPNAME_GirtSpacingSchedule = "WindCodeSettings.GirtSpacingSchedule";
            public static readonly Guid PROPID_GirtSpacingSchedule = new Guid("363F3CDD-3519-44E9-BC2C-3B9CCA0D59D1");





            public const string PROPNAME_PurlinMaterial = "WindCodeSettings.PurlinMaterial";
            public static readonly Guid PROPID_PurlinMaterial = new Guid("2D4D832C-6EAD-479F-BCE0-9AD8643A3786");

            public const string PROPNAME_PurlinLengthMaximum = "WindCodeSettings.PurlinLengthMaximum";
            public static readonly Guid PROPID_PurlinLengthMaximum = new Guid("304FE4C0-A850-4800-8248-F3E59A98E0D8");

            public const string PROPNAME_PurlinSpacingSchedule = "WindCodeSettings.PurlinSpacingSchedule";
            public static readonly Guid PROPID_PurlinSpacingSchedule = new Guid("2123348C-CA3C-488F-9132-4FB8BB3203B7");




            public const string PROPNAME_MainBuildingMullionSchedule = "WindCodeSettings.MainBuildingMullionSchedule";
            public static readonly Guid PROPID_MainBuildingMullionSchedule = new Guid("8723FA87-84AE-4FD5-BC55-D15C38411092");


            public const string PROPNAME_MainBuildingRakingBeamSchedule = "WindCodeSettings.MainBuildingRakingBeamSchedule";
            public static readonly Guid PROPID_MainBuildingRakingBeamSchedule = new Guid("4A7DBDC6-BC72-47A0-B923-9DCF81974C43");


            public const string PROPNAME_MainBuildingBaySizeMaxSchedule = "WindCodeSettings.MainBuildingBaySizeMaxSchedule";
            public static readonly Guid PROPID_MainBuildingBaySizeMaxSchedule = new Guid("14058A35-78B1-4859-9D67-76D5AD9D46FE");


            public const string PROPNAME_MainBuildingColumnLateralBracingSchedule = "WindCodeSettings.MainBuildingColumnLateralBracingSchedule";
            public static readonly Guid PROPID_MainBuildingColumnLateralBracingSchedule = new Guid("327D9ED3-08D3-489C-94EC-92653F90E9BA");

            public const string PROPNAME_MainBuildingRafterLateralBracingSchedule = "WindCodeSettings.MainBuildingRafterLateralBracingSchedule";
            public static readonly Guid PROPID_MainBuildingRafterLateralBracingSchedule = new Guid("6E4189B5-4646-437E-AF0C-5FCD7A9CC565");



            public const string PROPNAME_MainBuildingFootingPiersSchedule = "WindCodeSettings.MainBuildingFootingPiersSchedule";
            public static readonly Guid PROPID_MainBuildingFootingPiersSchedule = new Guid("EB7ADA6D-6550-42EF-B691-0E94396AFAEE");

            public const string PROPNAME_MainBuildingFootingMassSlabSchedule = "WindCodeSettings.MainBuildingFootingMassSlabSchedule";
            public static readonly Guid PROPID_MainBuildingFootingMassSlabSchedule = new Guid("DD5E2F02-16F9-4AE4-B219-263CC4CAA9E9");


            // - - - - AWNNGS - - - - - - - -

            public const string PROPNAME_AwningOpenRoofPitch = "WindCodeSettings.AwningOpenRoofPitch";
            public static readonly Guid PROPID_AwningOpenRoofPitch = new Guid("3E072E50-E823-4ED3-A4A2-95CDC9DF84F9");

            public const string PROPNAME_AwningEnclosedRoofPitch = "WindCodeSettings.AwningEnclosedRoofPitch";
            public static readonly Guid PROPID_AwningEnclosedRoofPitch = new Guid("7F511199-2CBA-4540-BB95-D602D1D05957");

            public const string PROPNAME_AwningSpanConstraints = "WindCodeSettings.AwningSpanConstraints";
            public static readonly Guid PROPID_AwningSpanConstraints = new Guid("6AEBAF21-1A7F-40EC-8C80-6649A8A279C6");

            public const string PROPNAME_AwningEavePurlinLengthMaximum = "WindCodeSettings.AwningEavePurlinLengthMaximum";
            public static readonly Guid PROPID_AwningEavePurlinLengthMaximum = new Guid("5F4D4695-1A32-4322-B5BB-CA2BF4DBA7E5");


            public const string PROPNAME_AwningColumnRafterSchedule = "WindCodeSettings.AwningColumnRafterSchedule";
            public static readonly Guid PROPID_AwningColumnRafterSchedule = new Guid("3B2D843A-CACC-4062-ABEC-0A4B8751EA3B");

            public const string PROPNAME_AwningPurlinSchedule = "WindCodeSettings.AwningPurlinSchedule";
            public static readonly Guid PROPID_AwningPurlinSchedule = new Guid("6B8DB216-A235-4DE2-BAA9-78BA9D9A0DC6");

            public const string PROPNAME_AwningColumnRafterScheduleRakingBeam = "WindCodeSettings.AwningColumnRafterScheduleRakingBeam";
            public static readonly Guid PROPID_AwningColumnRafterScheduleRakingBeam = new Guid("C71FBE4F-3B1D-46F6-B2F6-925F8EB56180");

            public const string PROPNAME_AwningPurlinScheduleRakingBeam = "WindCodeSettings.AwningPurlinScheduleRakingBeam";
            public static readonly Guid PROPID_AwningPurlinScheduleRakingBeam = new Guid("3D844A08-0C9E-45B3-BF54-67894F3FBEFD");

            public const string PROPNAME_AwningFootingNoSlabSchedule = "WindCodeSettings.AwningFootingNoSlabSchedule";
            public static readonly Guid PROPID_AwningFootingNoSlabSchedule = new Guid("69C32C2B-13E5-4B18-879B-FFA837E02EFE");

            public const string PROPNAME_AwningFootingSlabSchedule = "WindCodeSettings.AwningFootingSlabSchedule";
            public static readonly Guid PROPID_AwningFootingSlabSchedule = new Guid("5983F625-F16D-488C-9C7B-A31C4A226DE6");


            public const string PROPNAME_AwningRakingBeamSchedule = "WindCodeSettings.AwningRakingBeamSchedule";
            public static readonly Guid PROPID_AwningRakingBeamSchedule = new Guid("ACCA27CB-6869-48D2-BE8E-F97724D102C7");

            public const string PROPNAME_AwningPurlinsMaxSpacing = "WindCodeSettings.AwningPurlinsMaxSpacing";
            public static readonly Guid PROPID_AwningPurlinsMaxSpacing = new Guid("14A34356-1EE8-4E46-A962-7BEACC2215B7");

            public const string PROPNAME_AwningMaxSpan = "WindCodeSettings.AwningMaxSpan";
            public static readonly Guid PROPID_AwningMaxSpan = new Guid("4127F59F-ACBE-4929-B228-38C9ED78001D");


            // - - - - - RADS - - - - - - - - - - - - -

            public const string PROPNAME_RadWindlocksMandatory = "WindCodeSettings.RadWindlocksMandatory";
            public static readonly Guid PROPID_RadWindlocksMandatory = new Guid("A3CAC347-BFAA-45C2-BCB4-6FB84C8B5357");

            public const string PROPNAME_RadWidthConstraints = "WindCodeSettings.RadWidthConstraints";
            public static readonly Guid PROPID_RadWidthConstraints = new Guid("9747C4CB-D178-40F6-BBA5-2271CC174D23");

            public const string PROPNAME_RadHeightConstraints = "WindCodeSettings.RadHeightConstraints";
            public static readonly Guid PROPID_RadHeightConstraints = new Guid("32DE1B46-2012-4BB5-8050-C6CE10ABD4CD");


            #endregion // Wind Code Parameters



            // - - - - -  PART SCHEDULES - - - - - - -
            #region Part Schedule Properties

            public static readonly Guid CMF_SCHEMAID_PartSchedules = new Guid("E58A0C3D-9714-416C-AA2D-3DBEAA54943D");
            public static readonly string CMF_SCHEMANAME_PartSchedules = "ForeSite.Designer.WindCode.PartSchedules";


            public static readonly string PROPNAME_PartScheduleColumnBaseJointStandard = C_PROPNAME_PartScheduleColumnBaseJointStandard;
            public static readonly Guid PROPID_PartScheduleColumnBaseJointStandard = new Guid("8077EB25-D21B-4C02-BFD9-B4F0235BA120");

            public static readonly string PROPNAME_PartScheduleColumnBaseJointCastIn = C_PROPNAME_PartScheduleColumnBaseJointCastIn;
            public static readonly Guid PROPID_PartScheduleColumnBaseJointCastIn = new Guid("7777D1BE-9526-4795-A451-6F34343C87EA");

            public static readonly string PROPNAME_PartScheduleColumnBaseJointLegInGround = C_PROPNAME_PartScheduleColumnBaseJointLegInGround;
            public static readonly Guid PROPID_PartScheduleColumnBaseJointLegInGround = new Guid("86D27663-F706-485B-BAD6-11EAA42F5F7C");


            public static readonly string PROPNAME_PartScheduleMullionBaseJointStandard = C_PROPNAME_PartScheduleMullionBaseJointStandard;
            public static readonly Guid PROPID_PartScheduleMullionBaseJointStandard = new Guid("68934394-238F-4DD1-8C20-BB2407A41271");

            public static readonly string PROPNAME_PartScheduleMullionBaseJointCastIn = C_PROPNAME_PartScheduleMullionBaseJointCastIn;
            public static readonly Guid PROPID_PartScheduleMullionBaseJointCastIn = new Guid("DE96D806-F712-448F-ABB5-CC59925D6C10");

            public static readonly string PROPNAME_PartScheduleMullionBaseJointLegInGround = C_PROPNAME_PartScheduleMullionBaseJointLegInGround;
            public static readonly Guid PROPID_PartScheduleMullionBaseJointLegInGround = new Guid("01170BA2-5B57-437C-ADC4-04A4011B2FEC");


            public static readonly string PROPNAME_PartScheduleApexJoint = C_PROPNAME_PartScheduleApexJoint;
            public static readonly Guid PROPID_PartScheduleApexJoint = new Guid("3464B3C2-C209-4BA1-BAFF-99B2D9DA05B6");

            public static readonly string PROPNAME_PartScheduleApexTieToRafterJoint = C_PROPNAME_PartScheduleApexTieToRafterJoint;
            public static readonly Guid PROPID_PartScheduleApexTieToRafterJoint = new Guid("766D34E1-3249-4755-A1A0-66EF283B6904");


            public static readonly string PROPNAME_PartScheduleKneeJointLeft = C_PROPNAME_PartScheduleKneeJointLeft;
            public static readonly Guid PROPID_PartScheduleKneeJointLeft = new Guid("E4C4D8C7-DE44-4DCB-9480-A44E880607FA");

            public static readonly string PROPNAME_PartScheduleKneeJointRight = C_PROPNAME_PartScheduleKneeJointRight;
            public static readonly Guid PROPID_PartScheduleKneeJointRight = new Guid("7510D6A2-C95F-4582-9845-11257F41C1F1");


            public static readonly string PROPNAME_PartScheduleKneeBraceToRafterJoint = C_PROPNAME_PartScheduleKneeBraceToRafterJoint;
            public static readonly Guid PROPID_PartScheduleKneeBraceToRafterJoint = new Guid("A9D98515-EC19-4EA9-B236-B3026FDDF7F4");

            public static readonly string PROPNAME_PartScheduleKneeBraceToColumnJoint = C_PROPNAME_PartScheduleKneeBraceToColumnJoint;
            public static readonly Guid PROPID_PartScheduleKneeBraceToColumnJoint = new Guid("657CAEED-98D8-46E8-A88B-19B6E13D4FE8");


            public static readonly string PROPNAME_PartScheduleRakingBeamToColumnJointLeft = C_PROPNAME_PartScheduleRakingBeamToColumnJointLeft;
            public static readonly Guid PROPID_PartScheduleRakingBeamToColumnJointLeft = new Guid("C9583646-1D21-46BD-B893-AEF0A45B6A85");

            public static readonly string PROPNAME_PartScheduleRakingBeamToColumnJointRight = C_PROPNAME_PartScheduleRakingBeamToColumnJointRight;
            public static readonly Guid PROPID_PartScheduleRakingBeamToColumnJointRight = new Guid("DC1786FC-CD6D-43EE-BD1E-9E14842CC50B");

            public static readonly string PROPNAME_PartScheduleRakingBeamToRafterJointLeft = C_PROPNAME_PartScheduleRakingBeamToRafterJointLeft;
            public static readonly Guid PROPID_PartScheduleRakingBeamToRafterJointLeft = new Guid("08164584-1758-4FEA-B4AC-EDB806E515A4");

            public static readonly string PROPNAME_PartScheduleRakingBeamToRafterJointRight = C_PROPNAME_PartScheduleRakingBeamToRafterJointRight;
            public static readonly Guid PROPID_PartScheduleRakingBeamToRafterJointRight = new Guid("595CAC85-CB3A-4FE1-B209-F38179B6DF7B");



            public static readonly string PROPNAME_PartScheduleAwningColumnBaseJointStandard = C_PROPNAME_PartScheduleAwningColumnBaseJointStandard;
            public static readonly Guid PROPID_PartScheduleAwningColumnBaseJointStandard = new Guid("4C036250-000D-46AD-BEE2-B93642D6F36A");

            public static readonly string PROPNAME_PartScheduleAwningColumnBaseJointCastIn = C_PROPNAME_PartScheduleAwningColumnBaseJointCastIn;
            public static readonly Guid PROPID_PartScheduleAwningColumnBaseJointCastIn = new Guid("FBE9B667-D30E-4C99-9133-BD462FCCBF19");

            public static readonly string PROPNAME_PartScheduleAwningColumnBaseJointLegInGround = C_PROPNAME_PartScheduleAwningColumnBaseJointLegInGround;
            public static readonly Guid PROPID_PartScheduleAwningColumnBaseJointLegInGround = new Guid("45875A1A-30E6-436A-A23B-A4B5FF401FF5");


            public static readonly string PROPNAME_PartScheduleAwningColumnToRafterJoint = C_PROPNAME_PartScheduleAwningColumnToRafterJoint;
            public static readonly Guid PROPID_PartScheduleAwningColumnToRafterJoint = new Guid("E52C700C-0BBC-4F4E-B603-2A2B31BC205F");


            public static readonly string PROPNAME_PartScheduleAwningEndRafterToPurlinJoint = C_PROPNAME_PartScheduleAwningEndRafterToPurlinJoint;
            public static readonly Guid PROPID_PartScheduleAwningEndRafterToPurlinJoint = new Guid("671E5349-1DC2-4B96-B941-894F2A76A4E5");

            public static readonly string PROPNAME_PartScheduleAwningIntermediateRafterToPurlinJoint = C_PROPNAME_PartScheduleAwningIntermediateRafterToPurlinJoint;
            public static readonly Guid PROPID_PartScheduleAwningIntermediateRafterToPurlinJoint = new Guid("53BBBCE2-14AB-4CEC-88EA-B6EDAF484CE3");


            public static readonly string PROPNAME_PartScheduleBarnAwningRafterToMainBuildingJoint = C_PROPNAME_PartScheduleBarnAwningRafterToMainBuildingJoint;
            public static readonly Guid PROPID_PartScheduleBarnAwningRafterToMainBuildingJoint = new Guid("06023F33-3472-492B-8480-6B65825A74D7");

            public static readonly string PROPNAME_PartScheduleStandardAwningRafterToMainBuildingJoint = C_PROPNAME_PartScheduleStandardAwningRafterToMainBuildingJoint;
            public static readonly Guid PROPID_PartScheduleStandardAwningRafterToMainBuildingJoint = new Guid("E4F9852D-625D-4818-ACE8-8E508406F62D");


            public static readonly string PROPNAME_PartScheduleEndWallMullionToRafterJoint = C_PROPNAME_PartScheduleEndWallMullionToRafterJoint;
            public static readonly Guid PROPID_PartScheduleEndWallMullionToRafterJoint = new Guid("02BD953F-B198-4716-B386-68E5294895B9");

            public static readonly string PROPNAME_PartScheduleEndWallMullionBaseJointStandard = C_PROPNAME_PartScheduleEndWallMullionBaseJointStandard;
            public static readonly Guid PROPID_PartScheduleEndWallMullionBaseJointStandard = new Guid("9CD0D118-295E-4333-8979-A89350E2A1EE");

            public static readonly string PROPNAME_PartScheduleEndWallMullionBaseJointCastIn = C_PROPNAME_PartScheduleEndWallMullionBaseJointCastIn;
            public static readonly Guid PROPID_PartScheduleEndWallMullionBaseJointCastIn = new Guid("70AD6268-79C8-487D-B249-EC8B5F966D62");

            public static readonly string PROPNAME_PartScheduleEndWallMullionBaseJointLegInGround = C_PROPNAME_PartScheduleEndWallMullionBaseJointLegInGround;
            public static readonly Guid PROPID_PartScheduleEndWallMullionBaseJointLegInGround = new Guid("6C09C1FD-B805-43F4-B9F3-5E17BBB3B7F1");


            public static readonly string PROPNAME_PartScheduleEndWallRADMullionToRafterJoint = C_PROPNAME_PartScheduleEndWallRADMullionToRafterJoint;
            public static readonly Guid PROPID_PartScheduleEndWallRADMullionToRafterJoint = new Guid("E60F354D-2949-46F3-AC48-F2DBB7A09230");

            public static readonly string PROPNAME_PartScheduleEndWallRADMullionBaseJointStandard = C_PROPNAME_PartScheduleEndWallRADMullionBaseJointStandard;
            public static readonly Guid PROPID_PartScheduleEndWallRADMullionBaseJointStandard = new Guid("5398883C-FAD7-46DF-865C-454FBBB132F8");

            public static readonly string PROPNAME_PartScheduleEndWallRADMullionBaseJointCastIn = C_PROPNAME_PartScheduleEndWallRADMullionBaseJointCastIn;
            public static readonly Guid PROPID_PartScheduleEndWallRADMullionBaseJointCastIn = new Guid("BD04A7E4-6782-4610-8DAD-5D1C9889EBD3");

            public static readonly string PROPNAME_PartScheduleEndWallRADMullionBaseJointLegInGround = C_PROPNAME_PartScheduleEndWallRADMullionBaseJointLegInGround;
            public static readonly Guid PROPID_PartScheduleEndWallRADMullionBaseJointLegInGround = new Guid("28865394-D68B-4AB8-98E6-7932C8FE23B6");


            public static readonly string PROPNAME_PartScheduleEndWallPADoorMullionToRafterJoint = C_PROPNAME_PartScheduleEndWallPADoorMullionToRafterJoint;
            public static readonly Guid PROPID_PartScheduleEndWallPADoorMullionToRafterJoint = new Guid("14BDA3C6-D5BC-4E08-8890-522915D709B2");

            public static readonly string PROPNAME_PartScheduleEndWallPADoorMullionBaseJointStandard = C_PROPNAME_PartScheduleEndWallPADoorMullionBaseJointStandard;
            public static readonly Guid PROPID_PartScheduleEndWallPADoorMullionBaseJointStandard = new Guid("344A2A73-151E-42B8-A304-B640379510FB");

            public static readonly string PROPNAME_PartScheduleEndWallPADoorMullionBaseJointCastIn = C_PROPNAME_PartScheduleEndWallPADoorMullionBaseJointCastIn;
            public static readonly Guid PROPID_PartScheduleEndWallPADoorMullionBaseJointCastIn = new Guid("CC3186DB-C090-4E42-BB21-1125B635B42E");

            public static readonly string PROPNAME_PartScheduleEndWallPADoorMullionBaseJointLegInGround = C_PROPNAME_PartScheduleEndWallPADoorMullionBaseJointLegInGround;
            public static readonly Guid PROPID_PartScheduleEndWallPADoorMullionBaseJointLegInGround = new Guid("A99A26B5-147D-4160-85F2-528444223089");



            public static readonly string PROPNAME_PartScheduleSideWallMullionTopJoint = C_PROPNAME_PartScheduleSideWallMullionTopJoint;
            public static readonly Guid PROPID_PartScheduleSideWallMullionTopJoint = new Guid("361FBB34-FE7E-449B-BDE3-AF77EBFD9F08");

            public static readonly string PROPNAME_PartScheduleSideWallMullionBaseJointStandard = C_PROPNAME_PartScheduleSideWallMullionBaseJointStandard;
            public static readonly Guid PROPID_PartScheduleSideWallMullionBaseJointStandard = new Guid("50FA6D4B-B444-4FD3-9E4E-A4F63C16AD7B");

            public static readonly string PROPNAME_PartScheduleSideWallMullionBaseJointCastIn = C_PROPNAME_PartScheduleSideWallMullionBaseJointCastIn;
            public static readonly Guid PROPID_PartScheduleSideWallMullionBaseJointCastIn = new Guid("98D96903-45E7-420A-B283-F70F25A8170C");

            public static readonly string PROPNAME_PartScheduleSideWallMullionBaseJointLegInGround = C_PROPNAME_PartScheduleSideWallMullionBaseJointLegInGround;
            public static readonly Guid PROPID_PartScheduleSideWallMullionBaseJointLegInGround = new Guid("9D59F6BA-F5E8-4784-B0AA-E7FA282D82A3");


            public static readonly string PROPNAME_PartScheduleSideWallRADMullionTopJoint = C_PROPNAME_PartScheduleSideWallRADMullionTopJoint;
            public static readonly Guid PROPID_PartScheduleSideWallRADMullionTopJoint = new Guid("104196B7-7FB7-4B1E-975F-1D957558BA13");

            public static readonly string PROPNAME_PartScheduleSideWallRADMullionBaseJointStandard = C_PROPNAME_PartScheduleSideWallRADMullionBaseJointStandard;
            public static readonly Guid PROPID_PartScheduleSideWallRADMullionBaseJointStandard = new Guid("02DA8899-848D-418E-9884-3930E0170697");

            public static readonly string PROPNAME_PartScheduleSideWallRADMullionBaseJointCastIn = C_PROPNAME_PartScheduleSideWallRADMullionBaseJointCastIn;
            public static readonly Guid PROPID_PartScheduleSideWallRADMullionBaseJointCastIn = new Guid("633A6340-0391-40B3-B6DE-C396F8B304BE");

            public static readonly string PROPNAME_PartScheduleSideWallRADMullionBaseJointLegInGround = C_PROPNAME_PartScheduleSideWallRADMullionBaseJointLegInGround;
            public static readonly Guid PROPID_PartScheduleSideWallRADMullionBaseJointLegInGround = new Guid("F00CDF69-A22C-427C-8C36-5124B6BF2441");


            public static readonly string PROPNAME_PartScheduleSideWallPADoorMullionTopJoint = C_PROPNAME_PartScheduleSideWallPADoorMullionTopJoint;
            public static readonly Guid PROPID_PartScheduleSideWallPADoorMullionTopJoint = new Guid("534BF41B-12EF-4D66-AD8F-C6629B4742E9");

            public static readonly string PROPNAME_PartScheduleSideWallPADoorMullionBaseJointStandard = C_PROPNAME_PartScheduleSideWallPADoorMullionBaseJointStandard;
            public static readonly Guid PROPID_PartScheduleSideWallPADoorMullionBaseJointStandard = new Guid("700D7F0B-7373-402C-B992-CC08078E1E53");

            public static readonly string PROPNAME_PartScheduleSideWallPADoorMullionBaseJointCastIn = C_PROPNAME_PartScheduleSideWallPADoorMullionBaseJointCastIn;
            public static readonly Guid PROPID_PartScheduleSideWallPADoorMullionBaseJointCastIn = new Guid("C65C34DC-9858-4E46-B576-125082D2E0EA");

            public static readonly string PROPNAME_PartScheduleSideWallPADoorMullionBaseJointLegInGround = C_PROPNAME_PartScheduleSideWallPADoorMullionBaseJointLegInGround;
            public static readonly Guid PROPID_PartScheduleSideWallPADoorMullionBaseJointLegInGround = new Guid("70A459E6-DC47-4A0C-8D38-EF01C7CA737F");


            public static readonly string PROPNAME_PartScheduleEavePurlinToColumnJointNoJoin = C_PROPNAME_PartScheduleEavePurlinToColumnJointNoJoin;
            public static readonly Guid PROPID_PartScheduleEavePurlinToColumnJointNoJoin = new Guid("56F4B617-7D27-4CA1-83F2-99E20B743064");

            public static readonly string PROPNAME_PartScheduleEavePurlinToColumnJointWithJoin = C_PROPNAME_PartScheduleEavePurlinToColumnJointWithJoin;
            public static readonly Guid PROPID_PartScheduleEavePurlinToColumnJointWithJoin = new Guid("98933DC0-A565-482E-953F-3900BCE8FDDB");


            public static readonly string PROPNAME_PartScheduleBuildingRafterToPurlinJoint = C_PROPNAME_PartScheduleBuildingRafterToPurlinJoint;
            public static readonly Guid PROPID_PartScheduleBuildingRafterToPurlinJoint = new Guid("7D8A8874-FF6A-46EF-BFD8-7BDFB9A11022");


            public static readonly string PROPNAME_PartScheduleMullionToGirtJoint = C_PROPNAME_PartScheduleMullionToGirtJoint;
            public static readonly Guid PROPID_PartScheduleMullionToGirtJoint = new Guid("59F2BD56-8708-45B2-B89B-0A46E25958A9");

            public static readonly string PROPNAME_PartScheduleRADMullionToGirtJoint = C_PROPNAME_PartScheduleRADMullionToGirtJoint;
            public static readonly Guid PROPID_PartScheduleRADMullionToGirtJoint = new Guid("BAB8818D-1C78-4E48-94B2-8BDCE393E5CC");

            public static readonly string PROPNAME_PartSchedulePADoorMullionToGirtJoint = C_PROPNAME_PartSchedulePADoorMullionToGirtJoint;
            public static readonly Guid PROPID_PartSchedulePADoorMullionToGirtJoint = new Guid("D99AE037-FE31-4398-BFE2-C4CFD610AB57");

            public static readonly string PROPNAME_PartScheduleWindowUprightToGirtJoint = C_PROPNAME_PartScheduleWindowUprightToGirtJoint;
            public static readonly Guid PROPID_PartScheduleWindowUprightToGirtJoint = new Guid("0E5F936B-597B-4E6F-8C9C-ED309AD0EA24");


            public static readonly string PROPNAME_PartScheduleColumnToGirtJoint = C_PROPNAME_PartScheduleColumnToGirtJoint;
            public static readonly Guid PROPID_PartScheduleColumnToGirtJoint = new Guid("1531C029-755D-4C82-AD87-D822BB6A90AB");


            public static readonly string PROPNAME_PartScheduleAwningColumnToGirtJoint = C_PROPNAME_PartScheduleAwningColumnToGirtJoint;
            public static readonly Guid PROPID_PartScheduleAwningColumnToGirtJoint = new Guid("76224183-1500-442E-9681-8C3D67CF9085");


            public static readonly string PROPNAME_PartScheduleStubBraceToMullionJoint = C_PROPNAME_PartScheduleStubBraceToMullionJoint;
            public static readonly Guid PROPID_PartScheduleStubBraceToMullionJoint = new Guid("09B599CA-D3DF-4173-9DC4-B5B68402703C");

            public static readonly string PROPNAME_PartScheduleStubBraceToPurlinJoint = C_PROPNAME_PartScheduleStubBraceToPurlinJoint;
            public static readonly Guid PROPID_PartScheduleStubBraceToPurlinJoint = new Guid("1C9441C1-1FB7-403B-A054-E44C39595C8F");


            // Part Schedules - for Components






            public static readonly string PROPNAME_PartScheduleBuildingComponent = C_PROPNAME_PartScheduleBuildingComponent;
            public static readonly Guid PROPID_PartScheduleBuildingComponent = new Guid("454CDF81-078F-473F-909E-7DA3ECA80721");

            
            public static readonly string PROPNAME_PartScheduleWallSpanComponent = C_PROPNAME_PartScheduleWallSpanComponent;
            public static readonly Guid PROPID_PartScheduleWallSpanComponent = new Guid("719E607A-6B13-4A56-9B07-569AD8727131");

                
                public static readonly string PROPNAME_PartScheduleEndWallSpanComponent = C_PROPNAME_PartScheduleEndWallSpanComponent;
                public static readonly Guid PROPID_PartScheduleEndWallSpanComponent = new Guid("A57157A5-878C-4544-8958-90CCD10208A2");

                
                public static readonly string PROPNAME_PartScheduleSideWallSpanComponent = C_PROPNAME_PartScheduleSideWallSpanComponent;
                public static readonly Guid PROPID_PartScheduleSideWallSpanComponent = new Guid("929FB39F-7A97-4D52-A5AE-0ABF25E20187");

            
            public static readonly string PROPNAME_PartSchedulePortalFrameComponent = C_PROPNAME_PartSchedulePortalFrameComponent;
            public static readonly Guid PROPID_PartSchedulePortalFrameComponent = new Guid("BDB48718-661D-4743-8BD9-9498E7328C8F");

            public static readonly string PROPNAME_PartSchedulePortalFrameRakingBeamComponent = C_PROPNAME_PartSchedulePortalFrameRakingBeamComponent;
            public static readonly Guid PROPID_PartSchedulePortalFrameRakingBeamComponent = new Guid("F357079D-A323-4816-9971-60996FD0ED8D");

            public static readonly string PROPNAME_PartSchedulePortalFrameColumnComponent = C_PROPNAME_PartSchedulePortalFrameColumnComponent;
            public static readonly Guid PROPID_PartSchedulePortalFrameColumnComponent = new Guid("521F7077-8D50-4202-A55E-5E2C14D24339");

            
            public static readonly string PROPNAME_PartScheduleAwningComponent = C_PROPNAME_PartScheduleAwningComponent;
            public static readonly Guid PROPID_PartScheduleAwningComponent = new Guid("C63891F8-B523-431D-A1DB-C9D9CC0B9AA4");

                
                public static readonly string PROPNAME_PartScheduleBarnAwningComponent = C_PROPNAME_PartScheduleBarnAwningComponent;
                public static readonly Guid PROPID_PartScheduleBarnAwningComponent = new Guid("78C53799-4BF7-4389-A7D1-4D3B3CB20760");

               
                public static readonly string PROPNAME_PartScheduleStandardAwningComponent = C_PROPNAME_PartScheduleStandardAwningComponent;
                public static readonly Guid PROPID_PartScheduleStandardAwningComponent = new Guid("06A123E6-7FD2-4B24-B081-2FC8D616E4D4");

            
            public static readonly string PROPNAME_PartScheduleAwningFrameComponent = C_PROPNAME_PartScheduleAwningFrameComponent;
            public static readonly Guid PROPID_PartScheduleAwningFrameComponent = new Guid("79DDD329-E13D-4CCB-9EF9-64DDDD549C86");

                
                public static readonly string PROPNAME_PartScheduleBarnAwningFrameComponent = C_PROPNAME_PartScheduleBarnAwningFrameComponent;
                public static readonly Guid PROPID_PartScheduleBarnAwningFrameComponent = new Guid("929371A3-F94E-4FB1-9190-95B95F2508C3");

                
                public static readonly string PROPNAME_PartScheduleStandardAwningFrameComponent = C_PROPNAME_PartScheduleStandardAwningFrameComponent;
                public static readonly Guid PROPID_PartScheduleStandardAwningFrameComponent = new Guid("7534411A-DE67-484C-BFF5-DD5E271689BF");

            
            public static readonly string PROPNAME_PartScheduleOpeningComponent = C_PROPNAME_PartScheduleOpeningComponent;
            public static readonly Guid PROPID_PartScheduleOpeningComponent = new Guid("C9429F1F-F980-4196-83AC-457C7BC76F60");

                
                public static readonly string PROPNAME_PartScheduleRADComponent = C_PROPNAME_PartScheduleRADComponent;
                public static readonly Guid PROPID_PartScheduleRADComponent = new Guid("56D8F8D0-DF7E-46DF-A223-8C3BC16EF27A");

                
                public static readonly string PROPNAME_PartScheduleClearOpeningComponent = C_PROPNAME_PartScheduleClearOpeningComponent;
                public static readonly Guid PROPID_PartScheduleClearOpeningComponent = new Guid("E0B23282-E200-41CC-8201-82E002A2E8A1");

                
                public static readonly string PROPNAME_PartScheduleWindowComponent = C_PROPNAME_PartScheduleWindowComponent;
                public static readonly Guid PROPID_PartScheduleWindowComponent = new Guid("1203A967-23C4-4A09-95A2-304FD5CE304C");

                
                public static readonly string PROPNAME_PartSchedulePADoorComponent = C_PROPNAME_PartSchedulePADoorComponent;
                public static readonly Guid PROPID_PartSchedulePADoorComponent = new Guid("0BB815C8-5506-4BFB-AA6D-1B5B9B2CF235");
            
            public static readonly string PROPNAME_PartScheduleMullionComponent = C_PROPNAME_PartScheduleMullionComponent;
            public static readonly Guid PROPID_PartScheduleMullionComponent = new Guid("0966C54C-DC82-464D-B8F1-27FABE43169C");
            
            public static readonly string PROPNAME_PartScheduleFloorSectionComponent = C_PROPNAME_PartScheduleFloorSectionComponent;
            public static readonly Guid PROPID_PartScheduleFloorSectionComponent = new Guid("1796EE29-D7D6-4465-B27B-C14E001D1A7D");


            
            public static readonly string PROPNAME_PartScheduleFootingComponent = C_PROPNAME_PartScheduleFootingComponent;
            public static readonly Guid PROPID_PartScheduleFootingComponent = new Guid("91975EA6-C4C9-4204-BA27-5921812B3832");



            //private const string C_PROPNAME_PartScheduleXXXComponent = "PartSchedule.XXXComponent";
            //public static readonly string PROPNAME_PartScheduleXXXComponent = C_PROPNAME_PartScheduleXXXComponent;
            //public static readonly Guid PROPID_PartScheduleXXXComponent = new Guid();



            public static string[] PROPNAMES_PartSchedules
            {
                get
                {
                    return new string[]
                    {
                        PROPNAME_PartScheduleColumnBaseJointStandard,
                        PROPNAME_PartScheduleColumnBaseJointCastIn,
                        PROPNAME_PartScheduleColumnBaseJointLegInGround,

                        PROPNAME_PartScheduleMullionBaseJointStandard,
                        PROPNAME_PartScheduleMullionBaseJointCastIn,
                        PROPNAME_PartScheduleMullionBaseJointLegInGround,

                        PROPNAME_PartScheduleApexJoint,
                        PROPNAME_PartScheduleApexTieToRafterJoint,

                        PROPNAME_PartScheduleKneeJointLeft,
                        PROPNAME_PartScheduleKneeJointRight,

                        PROPNAME_PartScheduleKneeBraceToRafterJoint,
                        PROPNAME_PartScheduleKneeBraceToColumnJoint,

                        PROPNAME_PartScheduleRakingBeamToColumnJointLeft,
                        PROPNAME_PartScheduleRakingBeamToColumnJointRight,
                        PROPNAME_PartScheduleRakingBeamToRafterJointLeft,
                        PROPNAME_PartScheduleRakingBeamToRafterJointRight,

                        PROPNAME_PartScheduleAwningColumnBaseJointStandard,
                        PROPNAME_PartScheduleAwningColumnBaseJointCastIn,
                        PROPNAME_PartScheduleAwningColumnBaseJointLegInGround,

                        PROPNAME_PartScheduleAwningColumnToRafterJoint,

                        PROPNAME_PartScheduleAwningEndRafterToPurlinJoint,
                        PROPNAME_PartScheduleAwningIntermediateRafterToPurlinJoint,

                        PROPNAME_PartScheduleBarnAwningRafterToMainBuildingJoint,
                        PROPNAME_PartScheduleStandardAwningRafterToMainBuildingJoint,

                        PROPNAME_PartScheduleEndWallMullionToRafterJoint,
                        PROPNAME_PartScheduleEndWallMullionBaseJointStandard,
                        PROPNAME_PartScheduleEndWallMullionBaseJointCastIn,
                        PROPNAME_PartScheduleEndWallMullionBaseJointLegInGround,

                        PROPNAME_PartScheduleEndWallRADMullionToRafterJoint,
                        PROPNAME_PartScheduleEndWallRADMullionBaseJointStandard,
                        PROPNAME_PartScheduleEndWallRADMullionBaseJointCastIn,
                        PROPNAME_PartScheduleEndWallRADMullionBaseJointLegInGround,

                        PROPNAME_PartScheduleEndWallPADoorMullionToRafterJoint,
                        PROPNAME_PartScheduleEndWallPADoorMullionBaseJointStandard,
                        PROPNAME_PartScheduleEndWallPADoorMullionBaseJointCastIn,
                        PROPNAME_PartScheduleEndWallPADoorMullionBaseJointLegInGround,

                        PROPNAME_PartScheduleSideWallMullionTopJoint,
                        PROPNAME_PartScheduleSideWallMullionBaseJointStandard,
                        PROPNAME_PartScheduleSideWallMullionBaseJointCastIn,
                        PROPNAME_PartScheduleSideWallMullionBaseJointLegInGround,

                        PROPNAME_PartScheduleSideWallRADMullionTopJoint,
                        PROPNAME_PartScheduleSideWallRADMullionBaseJointStandard,
                        PROPNAME_PartScheduleSideWallRADMullionBaseJointCastIn,
                        PROPNAME_PartScheduleSideWallRADMullionBaseJointLegInGround,

                        PROPNAME_PartScheduleSideWallPADoorMullionTopJoint,
                        PROPNAME_PartScheduleSideWallPADoorMullionBaseJointStandard,
                        PROPNAME_PartScheduleSideWallPADoorMullionBaseJointCastIn,
                        PROPNAME_PartScheduleSideWallPADoorMullionBaseJointLegInGround,

                        PROPNAME_PartScheduleEavePurlinToColumnJointNoJoin,
                        PROPNAME_PartScheduleEavePurlinToColumnJointWithJoin,

                        PROPNAME_PartScheduleBuildingRafterToPurlinJoint,

                        PROPNAME_PartScheduleMullionToGirtJoint,
                        PROPNAME_PartScheduleRADMullionToGirtJoint,
                        PROPNAME_PartSchedulePADoorMullionToGirtJoint,
                        PROPNAME_PartScheduleWindowUprightToGirtJoint,

                        PROPNAME_PartScheduleColumnToGirtJoint,
                        PROPNAME_PartScheduleAwningColumnToGirtJoint,

                        PROPNAME_PartScheduleStubBraceToMullionJoint,
                        PROPNAME_PartScheduleStubBraceToPurlinJoint,

                        PROPNAME_PartScheduleBuildingComponent,

                        PROPNAME_PartScheduleWallSpanComponent,
                        PROPNAME_PartScheduleEndWallSpanComponent,
                        PROPNAME_PartScheduleSideWallSpanComponent,

                        PROPNAME_PartSchedulePortalFrameComponent,
                        PROPNAME_PartSchedulePortalFrameRakingBeamComponent,
                        PROPNAME_PartSchedulePortalFrameColumnComponent,

                        PROPNAME_PartScheduleAwningComponent,
                        PROPNAME_PartScheduleBarnAwningComponent,
                        PROPNAME_PartScheduleStandardAwningComponent,

                        PROPNAME_PartScheduleAwningFrameComponent,
                        PROPNAME_PartScheduleBarnAwningFrameComponent,
                        PROPNAME_PartScheduleStandardAwningFrameComponent,

                        PROPNAME_PartScheduleOpeningComponent,
                        PROPNAME_PartScheduleRADComponent,
                        PROPNAME_PartScheduleClearOpeningComponent,
                        PROPNAME_PartScheduleWindowComponent,
                        PROPNAME_PartSchedulePADoorComponent,

                        PROPNAME_PartScheduleMullionComponent,

                        PROPNAME_PartScheduleFloorSectionComponent,

                        PROPNAME_PartScheduleFootingComponent,
                    };
                }
            }

            public Guid[] PROPIDS_PartSchedules
            {
                get
                {
                    return new Guid[]
                    {
                        PROPID_PartScheduleColumnBaseJointStandard,
                        PROPID_PartScheduleColumnBaseJointCastIn,
                        PROPID_PartScheduleColumnBaseJointLegInGround,

                        PROPID_PartScheduleMullionBaseJointStandard,
                        PROPID_PartScheduleMullionBaseJointCastIn,
                        PROPID_PartScheduleMullionBaseJointLegInGround,

                        PROPID_PartScheduleApexJoint,
                        PROPID_PartScheduleApexTieToRafterJoint,

                        PROPID_PartScheduleKneeJointLeft,
                        PROPID_PartScheduleKneeJointRight,

                        PROPID_PartScheduleKneeBraceToRafterJoint,
                        PROPID_PartScheduleKneeBraceToColumnJoint,

                        PROPID_PartScheduleRakingBeamToColumnJointLeft,
                        PROPID_PartScheduleRakingBeamToColumnJointRight,
                        PROPID_PartScheduleRakingBeamToRafterJointLeft,
                        PROPID_PartScheduleRakingBeamToRafterJointRight,

                        PROPID_PartScheduleAwningColumnBaseJointStandard,
                        PROPID_PartScheduleAwningColumnBaseJointCastIn,
                        PROPID_PartScheduleAwningColumnBaseJointLegInGround,

                        PROPID_PartScheduleAwningColumnToRafterJoint,

                        PROPID_PartScheduleAwningEndRafterToPurlinJoint,
                        PROPID_PartScheduleAwningIntermediateRafterToPurlinJoint,

                        PROPID_PartScheduleBarnAwningRafterToMainBuildingJoint,
                        PROPID_PartScheduleStandardAwningRafterToMainBuildingJoint,

                        PROPID_PartScheduleEndWallMullionToRafterJoint,
                        PROPID_PartScheduleEndWallMullionBaseJointStandard,
                        PROPID_PartScheduleEndWallMullionBaseJointCastIn,
                        PROPID_PartScheduleEndWallMullionBaseJointLegInGround,

                        PROPID_PartScheduleEndWallRADMullionToRafterJoint,
                        PROPID_PartScheduleEndWallRADMullionBaseJointStandard,
                        PROPID_PartScheduleEndWallRADMullionBaseJointCastIn,
                        PROPID_PartScheduleEndWallRADMullionBaseJointLegInGround,

                        PROPID_PartScheduleEndWallPADoorMullionToRafterJoint,
                        PROPID_PartScheduleEndWallPADoorMullionBaseJointStandard,
                        PROPID_PartScheduleEndWallPADoorMullionBaseJointCastIn,
                        PROPID_PartScheduleEndWallPADoorMullionBaseJointLegInGround,

                        PROPID_PartScheduleSideWallMullionTopJoint,
                        PROPID_PartScheduleSideWallMullionBaseJointStandard,
                        PROPID_PartScheduleSideWallMullionBaseJointCastIn,
                        PROPID_PartScheduleSideWallMullionBaseJointLegInGround,

                        PROPID_PartScheduleSideWallRADMullionTopJoint,
                        PROPID_PartScheduleSideWallRADMullionBaseJointStandard,
                        PROPID_PartScheduleSideWallRADMullionBaseJointCastIn,
                        PROPID_PartScheduleSideWallRADMullionBaseJointLegInGround,

                        PROPID_PartScheduleSideWallPADoorMullionTopJoint,
                        PROPID_PartScheduleSideWallPADoorMullionBaseJointStandard,
                        PROPID_PartScheduleSideWallPADoorMullionBaseJointCastIn,
                        PROPID_PartScheduleSideWallPADoorMullionBaseJointLegInGround,

                        PROPID_PartScheduleEavePurlinToColumnJointNoJoin,
                        PROPID_PartScheduleEavePurlinToColumnJointWithJoin,

                        PROPID_PartScheduleBuildingRafterToPurlinJoint,

                        PROPID_PartScheduleMullionToGirtJoint,
                        PROPID_PartScheduleRADMullionToGirtJoint,
                        PROPID_PartSchedulePADoorMullionToGirtJoint,
                        PROPID_PartScheduleWindowUprightToGirtJoint,

                        PROPID_PartScheduleColumnToGirtJoint,
                        PROPID_PartScheduleAwningColumnToGirtJoint,

                        PROPID_PartScheduleStubBraceToMullionJoint,
                        PROPID_PartScheduleStubBraceToPurlinJoint,

                        PROPID_PartScheduleBuildingComponent,

                        PROPID_PartScheduleWallSpanComponent,
                        PROPID_PartScheduleEndWallSpanComponent,
                        PROPID_PartScheduleSideWallSpanComponent,

                        PROPID_PartSchedulePortalFrameComponent,
                        PROPID_PartSchedulePortalFrameRakingBeamComponent,
                        PROPID_PartSchedulePortalFrameColumnComponent,


                        PROPID_PartScheduleAwningComponent,
                        PROPID_PartScheduleBarnAwningComponent,
                        PROPID_PartScheduleStandardAwningComponent,

                        PROPID_PartScheduleAwningFrameComponent,
                        PROPID_PartScheduleBarnAwningFrameComponent,
                        PROPID_PartScheduleStandardAwningFrameComponent,

                        PROPID_PartScheduleOpeningComponent,
                        PROPID_PartScheduleRADComponent,
                        PROPID_PartScheduleClearOpeningComponent,
                        PROPID_PartScheduleWindowComponent,
                        PROPID_PartSchedulePADoorComponent,

                        PROPID_PartScheduleMullionComponent,

                        PROPID_PartScheduleFloorSectionComponent,

                        PROPID_PartScheduleFootingComponent

                    };
                }
            }


            public static string[] PROPTITLES_PartSchedules
            {
                get
                {
                    return new string[]
                    {
                        "Column Base Joint: Standard",
                        "Column Base Joint: Cast-In",
                        "Column Base Joint: Leg in Ground",

                        "Mullion Base Joint: Standard",
                        "Mullion Base Joint: Cast-In",
                        "Mullion Base Joint: Leg in Ground",

                        "Apex Joint",
                        "Apex Tie to Rafter Joint",

                        "Knee Joint: Left",
                        "Knee Joint: Right",

                        "Knee Brace to Rafter Joint",
                        "Knee Brace to Column Joint",

                        "Raking Beam to Column Joint: Left",
                        "Raking Beam to Column Joint: Right",
                        "Raking Beam to Rafter Joint: Left",
                        "Raking Beam to Rafter Joint: Right",

                        "Awning Column Base Joint: Standard",
                        "Awning Column Base Joint: Cast-In",
                        "Awning Column Base Joint: Leg in Ground",

                        "Awning Column to Rafter Joint",

                        "Awning End Rafter to Purlin Joint",
                        "Awning Intermediate Rafter to Purlin Joint",

                        "Barn Awning Rafter to Main Building Joint",
                        "Standard Awning Rafter to Main Building Joint",

                        "End Wall Mullion to Rafter Joint",
                        "End Wall Mullion Base Joint: Standard",
                        "End Wall Mullion Base Joint: Cast-In",
                        "End Wall Mullion Base Joint: Leg in Ground",

                        "End Wall RAD Mullion to Rafter Joint",
                        "End Wall RAD Mullion Base Joint: Standard",
                        "End Wall RAD Mullion Base Joint: Cast-In",
                        "End Wall RAD Mullion Base Joint: Leg in Ground",

                        "End Wall PA Door Mullion Top Joint",
                        "End Wall PA Door Mullion Base Joint: Standard",
                        "End Wall PA Door Mullion Base Joint: Cast-In",
                        "End Wall PA Door Mullion Base Joint: Leg in Ground",

                        "Side Wall Mullion to Rafter Joint",
                        "Side Wall Mullion Base Joint: Standard",
                        "Side Wall Mullion Base Joint: Cast-In",
                        "Side Wall Mullion Base Joint: Leg in Ground",

                        "Side Wall RAD Mullion to Rafter Joint",
                        "Side Wall RAD Mullion Base Joint: Standard",
                        "Side Wall RAD Mullion Base Joint: Cast-In",
                        "Side Wall RAD Mullion Base Joint: Leg in Ground",

                        "Side Wall PA Door Mullion Top Joint",
                        "Side Wall PA Door Mullion Base Joint: Standard",
                        "Side Wall PA Door Mullion Base Joint: Cast-In",
                        "Side Wall PA Door Mullion Base Joint: Leg in Ground",

                        "Eave Purlin to Column Joint: No Join",
                        "Eave Purlin to Column Joint: At Eave Purlin Join",

                        "Main Building Rafter to Purlin Joint",

                        "Mullion to Girt Joint",
                        "RAD Mullion to Girt Joint",
                        "PA Door Mullion to Girt Joint",
                        "Window Upright to Girt Joint",

                        "Column to Girt Joint",
                        "Awning Column to Girt Joint",

                        "Stub Brace to Mullion Joint",
                        "Stub Brace to Purlin Joint",

                        "Building Component",

                        "Wall (Common) Component",
                        "End Wall Component",
                        "Side Wall Component",

                        "Portal Frame Component",
                        "Portal Frame Raking Beam Component",
                        "Portal Frame Column Component",

                        "Awning (Common) Component",
                        "Barn Awning Component",
                        "Standard Awning Component",

                        "Awning Frame (Common) Component",
                        "Barn Awning Frame Component",
                        "Standard Awning Frame Component",

                        "Wall Opening (Common) Component",
                        "Roll-a-Door Component",
                        "Clear Opening (Hole) Component",
                        "Window Component",
                        "PA Door Component",

                        "Mullion Component",

                        "Floor Section Component",

                        "Footing Component"
                    };
                }
            }


            public static string[] PROPDESCRIPTIONS_PartSchedules
            {
                get
                {
                    return new string[]
                    {
                        "", //PartScheduleColumnBaseJointStandard,
                        "", //PartScheduleColumnBaseJointCastIn,
                        "", //PartScheduleColumnBaseJointLegInGround,

                        "", //PartScheduleMullionBaseJointStandard,
                        "", //PartScheduleMullionBaseJointCastIn,
                        "", //PartScheduleMullionBaseJointLegInGround,

                        "", //PartScheduleApexJoint,
                        "", //PartScheduleApexTieToRafterJoint,

                        "", //PartScheduleKneeJointLeft,
                        "", //PartScheduleKneeJointRight,

                        "", //PartScheduleKneeBraceToRafterJoint,
                        "", //PartScheduleKneeBraceToColumnJoint,

                        "", //PartScheduleRakingBeamToColumnJointLeft,
                        "", //PartScheduleRakingBeamToColumnJointRight,
                        "", //PartScheduleRakingBeamToRafterJointLeft,
                        "", //PartScheduleRakingBeamToRafterJointRight,

                        "", //PartScheduleAwningColumnBaseJointStandard,
                        "", //PartScheduleAwningColumnBaseJointCastIn,
                        "", //PartScheduleAwningColumnBaseJointLegInGround,

                        "", //PartScheduleAwningColumnToRafterJoint,

                        "", //PartScheduleAwningEndRafterToPurlinJoint,
                        "", //PartScheduleAwningIntermediateRafterToPurlinJoint,

                        "", //PartScheduleBarnAwningRafterToMainBuildingJoint,
                        "", //PartScheduleStandardAwningRafterToMainBuildingJoint,

                        "", //PartScheduleEndWallMullionToRafterJoint,
                        "", //PartScheduleEndWallMullionBaseJointStandard,
                        "", //PartScheduleEndWallMullionBaseJointCastIn,
                        "", //PartScheduleEndWallMullionBaseJointLegInGround,

                        "", //PartScheduleEndWallRADMullionToRafterJoint,
                        "", //PartScheduleEndWallRADMullionBaseJointStandard,
                        "", //PartScheduleEndWallRADMullionBaseJointCastIn,
                        "", //PartScheduleEndWallRADMullionBaseJointLegInGround,

                        "", //PartScheduleEndWallPADoorMullionToRafterJoint,
                        "", //PartScheduleEndWallPADoorMullionBaseJointStandard,
                        "", //PartScheduleEndWallPADoorMullionBaseJointCastIn,
                        "", //PartScheduleEndWallPADoorMullionBaseJointLegInGround,

                        "", //PartScheduleSideWallMullionTopJoint,
                        "", //PartScheduleSideWallMullionBaseJointStandard,
                        "", //PartScheduleSideWallMullionBaseJointCastIn,
                        "", //PartScheduleSideWallMullionBaseJointLegInGround,

                        "", //PartScheduleSideWallRADMullionTopJoint,
                        "", //PartScheduleSideWallRADMullionBaseJointStandard,
                        "", //PartScheduleSideWallRADMullionBaseJointCastIn,
                        "", //PartScheduleSideWallRADMullionBaseJointLegInGround,

                        "", //PartScheduleSideWallPADoorMullionTopJoint,
                        "", //PartScheduleSideWallPADoorMullionBaseJointStandard,
                        "", //PartScheduleSideWallPADoorMullionBaseJointCastIn,
                        "", //PartScheduleSideWallPADoorMullionBaseJointLegInGround,

                        "Used when constructing an eave purlin to column joint where the column is placed at the end of the building, or mid-way along a single eave purlin", //PartScheduleEavePurlinToColumnJointNoJoin,
                        "Used when constructing an eave purline to column joint that lies at the join between two adjacent lengths of eave purlin", //PartScheduleEavePurlinToColumnJointWithJoin,

                        "", //PartScheduleBuildingRafterToPurlinJoint,
                        
                        "", //PartScheduleMullionToGirtJoint,
                        "", //PartScheduleRADMullionToGirtJoint,
                        "", //PartSchedulePADoorMullionToGirtJoint,
                        "", //PartScheduleWindowUprightToGirtJoint,


                        "", //PartScheduleColumnToGirtJoint,
                        "", //PartScheduleAwningColumnToGirtJoint,

                        "Parts required for joint between diagonal stub-mullion brace and stub mullion", // PartScheduleStubBraceToMullionJoint,
                        "Parts required for joint between diagonal stub-mullion brace and main roof or awning purlin", // PartScheduleStubBraceToPurlinJoint,

                        "", // PartScheduleBuildingComponent,

                        "", // PartScheduleWallSpanComponent,
                        "", // PartScheduleEndWallSpanComponent,
                        "", // PartScheduleSideWallSpanComponent,

                        "", // PartSchedulePortalFrameComponent,
                        "", // PartSchedulePortalFrameRakingBeamComponent,
                        "", // PartSchedulePortalFrameColumnComponent,

                        "", // PartScheduleAwningComponent,
                        "", // PartScheduleBarnAwningComponent,
                        "", // PartScheduleStandardAwningComponent,

                        "", // PartScheduleAwningFrameComponent,
                        "", // PartScheduleBarnAwningFrameComponent,
                        "", // PartScheduleStandardAwningFrameComponent,

                        "", // PartScheduleOpeningComponent,
                        "", // PartScheduleRADComponent,
                        "", // PartScheduleClearOpeningComponent,
                        "", // PartScheduleWindowComponent,
                        "", // PartSchedulePADoorComponent,

                        "", // PartScheduleMullionComponent,

                        "", // PartScheduleFloorSectionComponent,

                        "" // PartScheduleFootingComponent,
                    };
                }
            }


            #endregion // Part Schedule Properties





            #endregion // CMF Constants



            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new WindCodeSettings(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }


            #region Storage Initialisation


            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion,
                StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                if (schemaVersion.Equals(FSEngineeringSchemaV2.Identifier))
                {
                    return this.DoInitializeStoragePropertiesV2(schemaVersion, schemaStatus, environment);
                }
                if (schemaVersion.Equals(FSEngineeringSchemaV4.Identifier))
                {
                    return this.DoInitializeStoragePropertiesV4(schemaVersion, schemaStatus, environment);
                }

                return OperationResult.Success | OperationResult.Cancelled;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                if (schemaVersion.Equals(FSEngineeringSchemaV2.Identifier))
                {
                    return this.DoInitializeStorageSchemataV2(schemaVersion, schemaStatus, environment);
                }
                if (schemaVersion.Equals(FSEngineeringSchemaV4.Identifier))
                {
                    return this.DoInitializeStorageSchemataV4(schemaVersion, schemaStatus, environment);
                }

                return OperationResult.Success | OperationResult.Cancelled;
            }

            protected override OperationResult DoInitializeStorageClasses(
                StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                if (schemaVersion.Equals(FSEngineeringSchemaV2.Identifier))
                {
                    return this.DoInitializeStorageClassesV2(schemaVersion, schemaStatus, environment);
                }

                return OperationResult.Success | OperationResult.Cancelled;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(
                StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                if (schemaVersion.Equals(FSEngineeringSchemaV2.Identifier))
                {
                    return this.DoInitializeStoragePropertySettingsV2(schemaVersion, schemaStatus, environment);
                }

                return OperationResult.Success | OperationResult.Cancelled;
            }

            protected override OperationResult DoInitializeStorageValueSettings(
                StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                if (schemaVersion.Equals(FSEngineeringSchemaV2.Identifier))
                {
                    return this.DoInitializeStorageValueSettingsV2(schemaVersion, schemaStatus, environment);
                }

                return OperationResult.Success | OperationResult.Cancelled;
            }

            protected override OperationResult DoInitializeEntities(
                StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                if (schemaVersion.Equals(FSEngineeringSchemaV2.Identifier))
                {
                    return this.DoInitializeEntitiesV2(schemaVersion, schemaStatus, environment);
                }
                if (schemaVersion.Equals(FSEngineeringSchemaV4.Identifier))
                {
                    return this.DoInitializeEntitiesV4(schemaVersion, schemaStatus, environment);
                }
                if (schemaVersion.Equals(FSEngineeringSchemaV6.Identifier))
                {
                    return this.DoInitializeEntitiesV6(schemaVersion, schemaStatus, environment);
                }

                return OperationResult.Success | OperationResult.Cancelled;
            }




            #region Version 2 Schema Init

            protected OperationResult DoInitializeStoragePropertiesV2(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                #region Wind Code Parameters

                new Property(environment)
                {
                    Id = PROPID_RoofPitchesAvailable,
                    Domain = environment.Root,
                    Name = PROPNAME_RoofPitchesAvailable,
                    InitialState = ObjectInitState.New,

                    Type = OrderedCollectionPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Integer,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_MainBuildingLengthConstraints,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingLengthConstraints,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.NumericRange,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_MainBuildingSpanConstraints,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingSpanConstraints,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.NumericRange,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_MainBuildingHeightConstraints,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingHeightConstraints,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.NumericRange,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();




                new Property(environment)
                {
                    Id = PROPID_MainBuildingColumnRafterSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingColumnRafterSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_MainBuildingRafterScheduleSource,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingRafterScheduleSource,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Enum,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_MainBuildingRafterSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingRafterSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();



                new Property(environment)
                {
                    Id = PROPID_MainBuildingApexTieSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingApexTieSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_MainBuildingKneeBraceSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingKneeBraceSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_MainBuildingGirtPurlinLateralBracingSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingGirtPurlinLateralBracingSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_MainBuildingEavePurlinLengthMaximum,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingEavePurlinLengthMaximum,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();




                new Property(environment)
                {
                    Id = PROPID_GirtMaterial,
                    Domain = environment.Root,
                    Name = PROPNAME_GirtMaterial,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_GirtLengthMaximum,
                    Domain = environment.Root,
                    Name = PROPNAME_GirtLengthMaximum,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_GirtSpacingSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_GirtSpacingSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();



                new Property(environment)
                {
                    Id = PROPID_PurlinMaterial,
                    Domain = environment.Root,
                    Name = PROPNAME_PurlinMaterial,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_PurlinLengthMaximum,
                    Domain = environment.Root,
                    Name = PROPNAME_PurlinLengthMaximum,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_PurlinSpacingSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_PurlinSpacingSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_MainBuildingMullionSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingMullionSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_MainBuildingRakingBeamSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingRakingBeamSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_MainBuildingBaySizeMaxSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingBaySizeMaxSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_MainBuildingColumnLateralBracingSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingColumnLateralBracingSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_MainBuildingRafterLateralBracingSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingRafterLateralBracingSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();



                new Property(environment)
                {
                    Id = PROPID_MainBuildingFootingPiersSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingFootingPiersSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_MainBuildingFootingMassSlabSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_MainBuildingFootingMassSlabSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                // - - - - AWNNGS - - - - - - - -


                new Property(environment)
                {
                    Id = PROPID_AwningOpenRoofPitch,
                    Domain = environment.Root,
                    Name = PROPNAME_AwningOpenRoofPitch,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_AwningEnclosedRoofPitch,
                    Domain = environment.Root,
                    Name = PROPNAME_AwningEnclosedRoofPitch,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_AwningSpanConstraints,
                    Domain = environment.Root,
                    Name = PROPNAME_AwningSpanConstraints,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.NumericRange,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_AwningEavePurlinLengthMaximum,
                    Domain = environment.Root,
                    Name = PROPNAME_AwningEavePurlinLengthMaximum,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_AwningColumnRafterSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_AwningColumnRafterSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_AwningPurlinSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_AwningPurlinSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();



                new Property(environment)
                {
                    Id = PROPID_AwningColumnRafterScheduleRakingBeam,
                    Domain = environment.Root,
                    Name = PROPNAME_AwningColumnRafterScheduleRakingBeam,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();
                new Property(environment)
                {
                    Id = PROPID_AwningPurlinScheduleRakingBeam,
                    Domain = environment.Root,
                    Name = PROPNAME_AwningPurlinScheduleRakingBeam,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();
                   


                new Property(environment)
                {
                    Id = PROPID_AwningFootingNoSlabSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_AwningFootingNoSlabSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_AwningFootingSlabSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_AwningFootingSlabSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                // - - - - RADS - - - - - - - -
                new Property(environment)
                {
                    Id = PROPID_RadWindlocksMandatory,
                    Domain = environment.Root,
                    Name = PROPNAME_RadWindlocksMandatory,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Boolean,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_RadWidthConstraints,
                    Domain = environment.Root,
                    Name = PROPNAME_RadWidthConstraints,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.NumericRange,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_RadHeightConstraints,
                    Domain = environment.Root,
                    Name = PROPNAME_RadHeightConstraints,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.NumericRange,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                #endregion // Wind Code Parameters


                #region Part Schedules

                var partSchedulePropertyIds = PROPIDS_PartSchedules;
                var partSchedulePropertyNames = PROPNAMES_PartSchedules;

                for (int i = 0; i < partSchedulePropertyIds.Length; i++)
                {
                    new Property(environment)
                    {
                        Id = partSchedulePropertyIds[i],
                        Domain = environment.Root,
                        Name = partSchedulePropertyNames[i],
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityLink,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();
                }


                #endregion Part Schedules


                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected OperationResult DoInitializeStorageSchemataV2(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var roofPitchesProperty = environment.Properties[PROPID_RoofPitchesAvailable];

                    var mainBuildingSpanConstraintsProperty = environment.Properties[PROPID_MainBuildingSpanConstraints];

                    var mainBuildingColumnRafterScheduleProperty = environment.Properties[PROPID_MainBuildingColumnRafterSchedule];
                    var mainBuildingRafterScheduleSourceProperty = environment.Properties[PROPID_MainBuildingRafterScheduleSource];
                    var mainBuildingRafterScheduleProperty = environment.Properties[PROPID_MainBuildingRafterSchedule];

                    var mainBuildingApexTieScheduleProperty = environment.Properties[PROPID_MainBuildingApexTieSchedule];
                    var mainBuildingKneeBraceScheduleProperty = environment.Properties[PROPID_MainBuildingKneeBraceSchedule];


                    var mainBuildingMullionScheduleProperty = environment.Properties[PROPID_MainBuildingMullionSchedule];
                    var mainBuildingRakingBeamScheduleProperty = environment.Properties[PROPID_MainBuildingRakingBeamSchedule];
                    var mainBuildingBaySizeMaxScheduleProperty = environment.Properties[PROPID_MainBuildingBaySizeMaxSchedule];

                    var mainBuildingGirtPurlinLateralBracingScheduleProperty = environment.Properties[PROPID_MainBuildingGirtPurlinLateralBracingSchedule];
                    var mainBuildingColumnLateralBracingScheduleProperty = environment.Properties[PROPID_MainBuildingColumnLateralBracingSchedule];
                    var mainBuildingRafterLateralBracingScheduleProperty = environment.Properties[PROPID_MainBuildingRafterLateralBracingSchedule];

                    var girtMaterialProperty = environment.Properties[PROPID_GirtMaterial];
                    var girtSpacingScheduleProperty = environment.Properties[PROPID_GirtSpacingSchedule];

                    var purlinMaterialProperty = environment.Properties[PROPID_PurlinMaterial];
                    var purlinSpacingScheduleProperty = environment.Properties[PROPID_PurlinSpacingSchedule];

                    var mainBuildingFootingPiersScheduleProperty = environment.Properties[PROPID_MainBuildingFootingPiersSchedule];
                    var mainBuildingFootingMassSlabScheduleProperty = environment.Properties[PROPID_MainBuildingFootingMassSlabSchedule];

                    //var Property = environment.Properties[PROPID_xxxxx];
                    //var Property = environment.Properties[PROPID_xxxxx];
                    //var Property = environment.Properties[PROPID_xxxxx];


                // STEP 2: Create new objects
                    var schema = new Schema(environment)
                    {
                        Id = CMF_SCHEMAID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Wind Code Settings",
                        Description = "Engineering constraints and mappings of material types for use in construction of buildings to a specified wind code.",

                        PropertiesList = new[] 
                            {
                                roofPitchesProperty,

                                environment.Properties[PROPID_MainBuildingLengthConstraints],
                                mainBuildingSpanConstraintsProperty,
                                environment.Properties[PROPID_MainBuildingHeightConstraints],

                                mainBuildingColumnRafterScheduleProperty,
                                mainBuildingRafterScheduleSourceProperty,
                                mainBuildingRafterScheduleProperty,

                                mainBuildingApexTieScheduleProperty,
                                mainBuildingKneeBraceScheduleProperty,

                                mainBuildingMullionScheduleProperty,
                                mainBuildingRakingBeamScheduleProperty,
                                mainBuildingBaySizeMaxScheduleProperty,

                                mainBuildingGirtPurlinLateralBracingScheduleProperty,
                                mainBuildingColumnLateralBracingScheduleProperty,
                                mainBuildingRafterLateralBracingScheduleProperty,

                                environment.Properties[PROPID_MainBuildingEavePurlinLengthMaximum],

                                girtMaterialProperty,
                                environment.Properties[PROPID_GirtLengthMaximum],
                                girtSpacingScheduleProperty,

                                purlinMaterialProperty,
                                environment.Properties[PROPID_PurlinLengthMaximum],
                                purlinSpacingScheduleProperty,

                                mainBuildingFootingPiersScheduleProperty,
                                mainBuildingFootingMassSlabScheduleProperty,

                                environment.Properties[PROPID_AwningOpenRoofPitch],
                                environment.Properties[PROPID_AwningEnclosedRoofPitch],
                                environment.Properties[PROPID_AwningSpanConstraints],

                                environment.Properties[PROPID_AwningColumnRafterSchedule],
                                environment.Properties[PROPID_AwningPurlinSchedule],
                                environment.Properties[PROPID_AwningColumnRafterScheduleRakingBeam],
                                environment.Properties[PROPID_AwningPurlinScheduleRakingBeam],

                                environment.Properties[PROPID_AwningEavePurlinLengthMaximum],

                                environment.Properties[PROPID_AwningFootingNoSlabSchedule],
                                environment.Properties[PROPID_AwningFootingSlabSchedule],

                                environment.Properties[PROPID_RadWindlocksMandatory],
                                environment.Properties[PROPID_RadWidthConstraints],
                                environment.Properties[PROPID_RadHeightConstraints],
                            }
                    };
                    schema.Save();


                    schema = new Schema(environment)
                    {
                        Id = CMF_SCHEMAID_PartSchedules,
                        Domain = environment.Root,
                        Name = CMF_SCHEMANAME_PartSchedules,
                        InitialState = ObjectInitState.New,

                        Title = "Wind Code Part Schedules",
                        Description = "Administrator-configurable mapping of part schedules to building components.",

                        PropertiesIdList = PROPIDS_PartSchedules
                    };
                    schema.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected OperationResult DoInitializeStorageClassesV2(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var windCodeSchema = environment.Schemata[CMF_SCHEMAID];
                    var partScheduleSchema = environment.Schemata[CMF_SCHEMAID_PartSchedules];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = Entity.EntityType.CMF_CLASSID,

                        Title = windCodeSchema.Title,
                        Description = windCodeSchema.Description,
                        EntityTypeClass = typeof(WindCodeSettings.EntityType),

                        SchemataList = new[]
                            {
                                windCodeSchema,
                                partScheduleSchema
                            }
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected OperationResult DoInitializeStoragePropertySettingsV2(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var roofPitchesProperty = environment.Properties[PROPID_RoofPitchesAvailable];

                    var mainBuildingSpanConstraintsProperty = environment.Properties[PROPID_MainBuildingSpanConstraints];

                    var mainBuildingColumnRafterScheduleProperty = environment.Properties[PROPID_MainBuildingColumnRafterSchedule];
                    var mainBuildingRafterScheduleSourceProperty = environment.Properties[PROPID_MainBuildingRafterScheduleSource];
                    var mainBuildingRafterScheduleProperty = environment.Properties[PROPID_MainBuildingRafterSchedule];

                    var mainBuildingApexTieScheduleProperty = environment.Properties[PROPID_MainBuildingApexTieSchedule];
                    var mainBuildingKneeBraceScheduleProperty = environment.Properties[PROPID_MainBuildingKneeBraceSchedule];

                    var mainBuildingRakingBeamScheduleProperty = environment.Properties[PROPID_MainBuildingRakingBeamSchedule];
                    var mainBuildingBaySizeMaxScheduleProperty = environment.Properties[PROPID_MainBuildingBaySizeMaxSchedule];

                    var mainBuildingGirtPurlinLateralBracingScheduleProperty = environment.Properties[PROPID_MainBuildingGirtPurlinLateralBracingSchedule];
                    var mainBuildingColumnLateralBracingScheduleProperty = environment.Properties[PROPID_MainBuildingColumnLateralBracingSchedule];
                    var mainBuildingRafterLateralBracingScheduleProperty = environment.Properties[PROPID_MainBuildingRafterLateralBracingSchedule];

                    var girtMaterialProperty = environment.Properties[PROPID_GirtMaterial];
                    var girtSpacingScheduleProperty = environment.Properties[PROPID_GirtSpacingSchedule];

                    var purlinMaterialProperty = environment.Properties[PROPID_PurlinMaterial];
                    var purlinSpacingScheduleProperty = environment.Properties[PROPID_PurlinSpacingSchedule];

                    var recursiveSaveArgs = new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced, IsLocked = true};

                // STEP 2: Create new objects
                    #region Wind Code Parameters

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_RoofPitchesAvailable,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Available Roof Pitches",
                            Description = "List of allowable roof pitches",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            MinimumItems = 1,
                            //DefaultValue = null,
                        }
                    );


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_MainBuildingLengthConstraints,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Main Building Length Constraints",
                            Description = "Minimum and maximum allowable overall length for main building",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );


                    mainBuildingSpanConstraintsProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Main Building Span (Width) Constraints",
                        Description = "Minimum and maximum allowable span for main building (excluding awnings)",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true
                    };
                    mainBuildingSpanConstraintsProperty.Save(recursiveSaveArgs);


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_MainBuildingHeightConstraints,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Main Building Height Constraints",
                            Description = "Minimum and maximum allowable heights for main building",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );



                    mainBuildingColumnRafterScheduleProperty.Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Main Building, Column & Rafter Size Schedule",
                        Description = "A mapping of column (and optionally rafter) sizes against the width of the main building (the \"span\").",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    };
                    mainBuildingColumnRafterScheduleProperty.Save(recursiveSaveArgs);


                    mainBuildingRafterScheduleSourceProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Main Building Rafter Size Schedule Source",
                        Description = "Select the source of rafter sizes. You may choose to use the common column and rafter table, or to define an independent table specific to rafter sizes.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    };
                    mainBuildingRafterScheduleSourceProperty.Save(recursiveSaveArgs);


                    mainBuildingRafterScheduleProperty.Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Main Building, Rafter Size Schedule",
                        Description = "If the Main Building Rafter Size Source is set to \"Use Rafter Schedule\" then  this schedule will be used to select rafter sizes independently of column sizes.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    };
                    mainBuildingRafterScheduleProperty.Save(recursiveSaveArgs);



                    mainBuildingApexTieScheduleProperty.Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Main Building Apex Tie Schedule",
                        Description = "Specifies when (for which building width/height ranges) Apex Ties will be fitted, and what type of profile to use.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //DefaultValue = null,
                    };
                    mainBuildingApexTieScheduleProperty.Save(recursiveSaveArgs);

                    mainBuildingKneeBraceScheduleProperty.Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Main Building Knee Brace Conditions",
                        Description = "Specifies when (for which building width/height ranges) Knee Braces will be fitted, and what type of profile to use.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //DefaultValue = null,
                    };
                    mainBuildingKneeBraceScheduleProperty.Save(recursiveSaveArgs);


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_MainBuildingMullionSchedule,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Main Building Mullion Schedule",
                            Description = "Specifies the steel profile used to construct mullions in buildings of differing sizes (based on main building width)",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            MinimumItems = 1,
                            //DefaultValue = null,
                        }
                    );


                    mainBuildingRakingBeamScheduleProperty.Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Main Building Raking Beam Schedule",
                        Description = "Specifies the steel profile used to construct raking beams in buildings of differing sizes (based on main building width).",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //DefaultValue = null,
                    };
                    mainBuildingRakingBeamScheduleProperty.Save(recursiveSaveArgs);

                    mainBuildingBaySizeMaxScheduleProperty.Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Main Building Maximum Bay Size Schedule",
                        Description = "Specifies the maximum allowable bay size for buildings of differing sizes (based on the main building width, or \"span\").\r\nThis option works in conjunction with the \"Main Building Girt and Purlin Lateral Bracing\" option. Thus, the maximums specified here should be the largest bay allowable with the most lateral bracing applied.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //DefaultValue = null,
                    };
                    mainBuildingBaySizeMaxScheduleProperty.Save(recursiveSaveArgs);


                    mainBuildingGirtPurlinLateralBracingScheduleProperty.Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Main Building Girt and Purlin Lateral Brace Schedule",
                        Description = "Specifies how many girts and purlins should have lateral bracing applied - based on the width of a bay.\r\n\r\n" +
                                      "The lateral brace count is an \"1 per n girts/purlins\" figure. " +
                                      "So, to specify that every girt should have lateral bracing applied, you would enter 1 (1 brace per 1 girt). " +
                                      "To specify bracing for every second girt, enter 2 (1 brace per 2 girts). To exlude lateral bracing, enter zero.\r\n\r\n" +
                                      "Any ranges not specified here will NOT have lateral bracing added (equivalent to 0 \"lateral brace per N girts\").",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //DefaultValue = null,
                    };
                    mainBuildingGirtPurlinLateralBracingScheduleProperty.Save(recursiveSaveArgs);

                    mainBuildingColumnLateralBracingScheduleProperty.Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Main Building Column Lateral Brace Schedule",
                        Description = "Specifies the number of lateral braces applied to columns, based on the main building height.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //DefaultValue = null,
                    };
                    mainBuildingColumnLateralBracingScheduleProperty.Save(recursiveSaveArgs);

                    mainBuildingRafterLateralBracingScheduleProperty.Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Main Building Rafter Lateral Brace Schedule",
                        Description = "Specifies the number of lateral braces applied to rafters, based on the overall building width (of the main building excluding awnings).",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //DefaultValue = null,
                    };
                    mainBuildingRafterLateralBracingScheduleProperty.Save(recursiveSaveArgs);



                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_MainBuildingEavePurlinLengthMaximum,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Main Building Maximum Eave Purlin Length",
                            Description = "Specifies the longest continuous length of eave purlin allowable. When a longer eave purlin is required it will be constructed of multiple lengths joined together. Enter zero for no maximum.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        }
                    );



                    girtMaterialProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Girt Profile",
                        Description = "Specifies the steel profile used for wall girts throughout the entire building",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //DefaultValue = null,
                    };
                    girtMaterialProperty.Save(recursiveSaveArgs);


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_GirtLengthMaximum,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Maximum Girt Length",
                            Description = "Specifies the longest continuous length of girt allowable. When a longer girt is required it will be constructed of multiple lengths joined together. Enter zero for no maximum.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        }
                    );

                    girtSpacingScheduleProperty.Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Girt Spacing Schedule",
                        Description = "Maximum and preferred spacing for wall girts can be assigned for each type of sheeting profile.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //DefaultValue = null,
                    };
                    girtSpacingScheduleProperty.Save(recursiveSaveArgs);


                    purlinMaterialProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Main Building Purlin Profile",
                        Description = "Specifies the steel profile used for purlins in the main building roof. Awning purlins are specified separately.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //DefaultValue = null,
                    };
                    purlinMaterialProperty.Save(recursiveSaveArgs);


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_PurlinLengthMaximum,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Main Building Maximum Purlin Length",
                            Description = "Specifies the longest continuous length of purlin allowable. When a longer purlin is required it will be constructed of multiple lengths joined together. Enter zero for no maximum.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                        }
                    );



                    purlinSpacingScheduleProperty.Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Main Building Purlin Spacing Schedule",
                        Description = "Maximum and preferred spacing for roof purlins can be assigned for each type of sheeting profile.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //DefaultValue = null,
                    };
                    purlinSpacingScheduleProperty.Save(recursiveSaveArgs);

                    
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_MainBuildingFootingMassSlabSchedule,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Main Building Footing Schedule - Mass Footings",
                            Description = "Specifies dimensions (length, width, depth) for mass-slab footings, dependent on building span (overall width excluding awnings)",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //DefaultValue = null,                                
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_MainBuildingFootingPiersSchedule,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Main Building Footing Schedule - Bored Piers",
                            Description = "Specifies dimensions (diameter, depth) for bored pier footings, dependent on building span (overall width excluding awnings)",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //DefaultValue = null,                                
                        }
                    );



                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_AwningOpenRoofPitch,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Open Awning Roof Pitch",
                            Description = "Fixed roof pitch for awning with no walls. Specified in Degrees.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_AwningEnclosedRoofPitch,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Enclosed Awning Roof Pitch",
                            Description = "Fixed roof pitch for awning with wall(s) underneath. Specified in Degrees.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_AwningSpanConstraints,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Awning Span Constraint",
                            Description = "Minimum and Maximum span (width) for a single awning.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_AwningColumnRafterSchedule,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Awning Column & Rafter Size Schedule",
                            Description = "Specifies the material used for columns and rafters in an awning, depending on the span (overall width) of the awning.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //DefaultValue = null,                                
                        }
                    );



                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_AwningPurlinSchedule,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Awning Purlin Size Schedule",
                            Description = "Specifies the material used for purlins in an awning, depending on the span (overall width) of the awning. " +
                                          "It is recommended to set these member sizes to the same profile as the Columns/Rafters, " +
                                          "but use the thinnest sheet metal available for the profile size.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //DefaultValue = null,                                
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_AwningColumnRafterScheduleRakingBeam,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Awning Column & Rafter Size Schedule (with Raking Beam)",
                            Description = "Specifies the material used for columns and rafters in an awning, depending on the span (overall width) of the awning when a raking beam is included anywhere in the awning",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //DefaultValue = null,                                
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_AwningPurlinScheduleRakingBeam,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Awning Purlin Size Schedule (with Raking Beam)",
                            Description = "Specifies the material used for purlins in an awning, when a raking beam is present anywhere in the awning. " +
                                          "It is recommended to set these member sizes to the same profile as the Columns/Rafters, " +
                                          "but use the thinnest sheet metal available for the profile size.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //DefaultValue = null,                                
                        }
                    );


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_AwningEavePurlinLengthMaximum,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Awning Maximum Eave Purlin Length",
                            Description = "Specifies the longest continuous length of eave purlin allowable in an awning. When a longer eave purlin is required it will be constructed of multiple lengths joined together.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );




                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_AwningFootingNoSlabSchedule,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Awning Footing Schedule - No Slab",
                            Description = "Footing sizes, based on awning width, where there is no slab beneath the awning.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //DefaultValue = null,                                
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_AwningFootingSlabSchedule,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Awning Footing Schedule - Under Slab",
                            Description = "Footing sizes, based on awning width, where there is a slab beneath the awning.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //DefaultValue = null,                                
                        }
                    );




                    // - - - RADS - - - - - - - - 
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_RadWindlocksMandatory,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "RAD Windlocks Mandatory?",
                            Description = "If this option is set to Yes then Windlocks will always be added with each Roll-a-Door and users will not have the option to remove them.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_RadWidthConstraints,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "RAD Width Constraints",
                            Description = "Minimum and Maxium allowable width for Roll-a-Doors",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_RadHeightConstraints,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "RAD Height Constraints",
                            Description = "Minimum and Maxium allowable height for Roll-a-Doors",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //DefaultValue = null,
                        }
                    );

                    #endregion // Wind Code Parameters


                    #region Part Schedule Parameters

                    var propertyIds = PROPIDS_PartSchedules;
                    var propertyTitles = PROPTITLES_PartSchedules;
                    var propertyDescriptions = PROPDESCRIPTIONS_PartSchedules;

                    for (int i = 0; i < propertyIds.Length; i++)
                    {
                        PropertySettings.SetDefaultPropertySettings(
                            propertyIds[i],
                            new SimplePropertySettings(environment)
                            {
                                InitialState = ObjectInitState.New,

                                Title = propertyTitles[i],
                                Description = (!String.IsNullOrEmpty(propertyDescriptions[i]))
                                                    ? propertyDescriptions[i]
                                                    : String.Concat("Part schedule that describes how a \"", propertyTitles[i], "\" is constructed"),

                                IsUserVisible = true,
                                IsUserEditable = true,
                                IsReadOnly = false,
                                IsGroupSettable = true,
                                DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            }
                        );
                    }

                    #endregion Part Schedule Parameters


                    // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected OperationResult DoInitializeStorageValueSettingsV2(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Initialise working variables
                // STEP 2: Create new objects
                    #region Wind Code Parameters
                    // PROPERTY: Roof Pitches

                    // PROPERTY: Main Building Rafter/Column Sizes
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_MainBuildingColumnRafterSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = BuildingColumnAndRafterSchedule.EntityType.CMF_CLASSNAME
                            }
                        );


                    // PROPERTY: Main Building Rafter Size Schedule
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_MainBuildingRafterScheduleSource,
                            new EnumValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                ValuesList = new[]
                                {
                                    new NamedValue<int>(
                                        (int)WindCodeMainBuildingRafterScheduleSource.FromColumnRafterSchedule,
                                        "Use Shared Column / Rafter Schedule", 
                                        ""
                                    ),
                                    new NamedValue<int>(
                                        (int) WindCodeMainBuildingRafterScheduleSource.FromRafterSchedule,
                                        "Use Rafter Schedule", 
                                        ""
                                    ),
                                }
                            }
                        );

                    // PROPERTY: Main Building Rafter Sizes
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_MainBuildingRafterSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = BuildingColumnAndRafterSchedule.EntityType.CMF_CLASSNAME
                            }
                        );


                    // PROPERTY: Main Building Apex Tie Schedule
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_MainBuildingApexTieSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = BuildingApexTieSchedule.EntityType.CMF_CLASSNAME
                            }
                        );

                    // PROPERTY: Main Building Knee Brace Schedule
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_MainBuildingKneeBraceSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = BuildingKneeBraceSchedule.EntityType.CMF_CLASSNAME
                            }
                        );


                    // PROPERTY: Main Building Mullion Schedule
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_MainBuildingMullionSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = BuildingMullionSchedule.EntityType.CMF_CLASSNAME
                            }
                        );
    

                    // PROPERTY: Main Building Raking Beam Schedule
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_MainBuildingRakingBeamSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = BuildingRakingBeamSchedule.EntityType.CMF_CLASSNAME
                            }
                        );

                    // PROPERTY: Main Building Max Bay Size Schedule
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_MainBuildingBaySizeMaxSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = BuildingBaySizeMaxSchedule.EntityType.CMF_CLASSNAME
                            }
                        );

                    // PROPERTY: Main Building Girt and Purlin Lateral Bracing Schedule
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_MainBuildingGirtPurlinLateralBracingSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = BuildingPurlinAndGirtLateralBracingSchedule.EntityType.CMF_CLASSNAME
                            }
                        );


                    // PROPERTY: Main Building Column Lateral Bracing Schedule
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_MainBuildingColumnLateralBracingSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = BuildingColumnLateralBracingSchedule.EntityType.CMF_CLASSNAME
                            }
                        );

                    // PROPERTY: Main Building Rafter Lateral Bracing Schedule
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_MainBuildingRafterLateralBracingSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = BuildingRafterLateralBracingSchedule.EntityType.CMF_CLASSNAME
                            }
                        );

                    // PROPERTY: Main Building Eave Purlin Maximum Length
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_MainBuildingEavePurlinLengthMaximum,
                            new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                            }
                        );



                    // PROPERTY: Girt Material
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_GirtMaterial,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = CMF.Entities.Inventory.Parts.Part.EntityType.CMF_CLASSNAME
                            }
                        );
                    
                    // PROPERTY: Girt Maximum Length
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_GirtLengthMaximum,
                            new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                            }
                        );

                    // PROPERTY: Girt Spacing Schedule
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_GirtSpacingSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = SheetMetalEngineeringProfile.EntityType.CMF_CLASSNAME
                            }
                        );


                    // PROPERTY: Purlin Material
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_PurlinMaterial,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = CMF.Entities.Inventory.Parts.Part.EntityType.CMF_CLASSNAME
                            }
                        );

                    // PROPERTY: Girt Maximum Length
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_PurlinLengthMaximum,
                            new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                            }
                        );


                    // PROPERTY: Main Building Purlin Spacing Schedule
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_PurlinSpacingSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = SheetMetalEngineeringProfile.EntityType.CMF_CLASSNAME
                            }
                        );



                    // PROPERTY: Main Building Footing Schedule - Mass Slab
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_MainBuildingFootingMassSlabSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = BuildingMassFootingSchedule.EntityType.CMF_CLASSNAME
                            }
                        );

                    // PROPERTY: Main Building Footing Schedule - Bored Piers
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_MainBuildingFootingPiersSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = BuildingBoredPierFootingSchedule.EntityType.CMF_CLASSNAME
                            }
                        );



                    // - - - - - AWNINGS - - - - - - - - - - - - -
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_AwningOpenRoofPitch,
                            new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 45.0),
                            }
                        );

                        ValueSettings.SetDefaultValueSettings(
                            PROPID_AwningEnclosedRoofPitch,
                            new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 45.0),
                            }
                        );

                        // PROPID_AwningSpanConstraints
                        // No NumericRangeValueSettings yet

                        ValueSettings.SetDefaultValueSettings(
                            PROPID_AwningColumnRafterSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = AwningColumnAndRafterSchedule.EntityType.CMF_CLASSNAME,
                            }
                        );

                        ValueSettings.SetDefaultValueSettings(
                            PROPID_AwningPurlinSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = Designer.WindCode.AwningPurlinSchedule.EntityType.CMF_CLASSNAME,
                            }
                        );

                        ValueSettings.SetDefaultValueSettings(
                            PROPID_AwningColumnRafterScheduleRakingBeam,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = Designer.WindCode.AwningRakingBeamSchedule.EntityType.CMF_CLASSNAME,
                            }
                        );
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_AwningPurlinScheduleRakingBeam,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = Designer.WindCode.AwningRakingBeamSchedule.EntityType.CMF_CLASSNAME,
                            }
                        );

                        // PROPERTY: Main Building Eave Purlin Maximum Length
                        ValueSettings.SetDefaultValueSettings(
                            PROPID_AwningEavePurlinLengthMaximum,
                            new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                            }
                        );


                        ValueSettings.SetDefaultValueSettings(
                            PROPID_AwningFootingNoSlabSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = AwningFootingSchedule.EntityType.CMF_CLASSNAME,
                            }
                        );

                        ValueSettings.SetDefaultValueSettings(
                            PROPID_AwningFootingSlabSchedule,
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = AwningFootingSchedule.EntityType.CMF_CLASSNAME,
                            }
                        );

                    #endregion // Wind Code Parameters


                    #region Part Schedule Parameters

                    var propertyIds = PROPIDS_PartSchedules;

                    for (int i = 0; i < propertyIds.Length; i++)
                    {
                        ValueSettings.SetDefaultValueSettings(
                            propertyIds[i],
                            new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = ForeSite.Designer.MaterialList.PartSchedule.EntityType.CMF_CLASSNAME
                            }
                        );
                    }

                    #endregion Part Schedule Parameters


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }


            protected OperationResult DoInitializeEntitiesV2(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                CreateBaseDataV2_N2(environment);
                CreateBaseDataV2_N3(environment);
                CreateBaseDataV2_N4(environment);

                CreateBaseDataV2_C1(environment);
                CreateBaseDataV2_C2(environment);

                CreateBaseDataV2_S1(environment);
                CreateBaseDataV2_S2(environment);

                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Version 2 Schema Init

            #region Version 4 Schema Init

            protected OperationResult DoInitializeStoragePropertiesV4(StorageSchemaIdentifier schemaVersion,
                StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                new Property(environment)
                {
                    Id = PROPID_AwningMaxSpan,
                    Domain = environment.Root,
                    Name = PROPNAME_AwningMaxSpan,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Integer,
                    StorageType = PropertyStorageType.CMFStorage,
                    Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Awning Maximum Span",
                        Description = "Specifies the maximum span allowable for awnings. Set to zero to disable support for awnings entirely in this wind code",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        ValueSettings = new NumericValueSettings(environment, new EntityInitArgs(ObjectInitState.New))
                        {
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 10000.0),
                            IsOptional = false,
                            DefaultValueNative = 0.0
                        }
                    }
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_AwningPurlinsMaxSpacing,
                    Domain = environment.Root,
                    Name = PROPNAME_AwningPurlinsMaxSpacing,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Integer,
                    StorageType = PropertyStorageType.CMFStorage,
                    Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Awning Maximum Purlin Spacing",
                        Description = "Specifies the maximum spacing allowed between awning purlins. If this is left blank then the end/intermediate/overhang distances from the relevant roof sheeting profile will be used.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        ValueSettings = new NumericValueSettings(environment, new EntityInitArgs(ObjectInitState.New))
                        {
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 10000.0),
                            IsOptional = true,
                            DefaultValueNative = (double?)null
                        }
                    }
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_AwningRakingBeamSchedule,
                    Domain = environment.Root,
                    Name = PROPNAME_AwningRakingBeamSchedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,

                    Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Awning Raking Beam Schedule",
                        Description = "Specifies the material used for raking beams in an awning, depending on the span (overall width) of the awning",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //DefaultValue = null,       
                        
                        ItemValueSettings = new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = Designer.WindCode.AwningRakingBeamSchedule.EntityType.CMF_CLASSNAME,
                        }
                    }
                }.Save();
                
                return OperationResult.Success | OperationResult.DataChanged;
            }
            protected OperationResult DoInitializeStorageSchemataV4(StorageSchemaIdentifier schemaVersion,
                StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                CMFObjectSaveArgs recursiveSaveArgs = new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllChildren};

                var schema = new Schema(environment)
                {
                    Id = CMF_SCHEMAID_AwningExtra,
                    Domain = environment.Root,
                    Name = String.Concat(CMF_CLASSNAME, ".AwningExtra"),
                    InitialState = ObjectInitState.New,

                    Title = "Wind Code Settings: Awning Settings V4",
                    Description = "",

                    PropertiesList = new[]
                    {
                        environment.Properties[PROPID_AwningPurlinsMaxSpacing],
                        environment.Properties[PROPID_AwningRakingBeamSchedule],

                        environment.Properties[PROPID_AwningMaxSpan],
                    }
                };
                schema.Save();


                Class cmfClass = environment.Classes[CMF_CLASSID];
                cmfClass.Schemata.Insert(1, schema);
                cmfClass.Save(recursiveSaveArgs);

                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected OperationResult DoInitializeEntitiesV4(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // Set all wind codes to use 1000mm awning spacing

                WindCodeSettings windCodeSettings;

                windCodeSettings = environment.GetEntityAs<WindCodeSettings>(ENTITYID_N2);
                CreateBaseDataV4_ApplySettings_N2(environment, windCodeSettings);
                CreateBaseDataV4_ApplySettings_Common(environment, windCodeSettings);
                windCodeSettings.Save();


                windCodeSettings = environment.GetEntityAs<WindCodeSettings>(ENTITYID_N3);
                CreateBaseDataV4_ApplySettings_N3(environment, windCodeSettings);
                CreateBaseDataV4_ApplySettings_Common(environment, windCodeSettings);
                windCodeSettings.Save();

                windCodeSettings = environment.GetEntityAs<WindCodeSettings>(ENTITYID_N4);
                CreateBaseDataV4_ApplySettings_N4(environment, windCodeSettings);
                CreateBaseDataV4_ApplySettings_Common(environment, windCodeSettings);
                windCodeSettings.Save();

                windCodeSettings = environment.GetEntityAs<WindCodeSettings>(ENTITYID_C1);
                CreateBaseDataV4_ApplySettings_C1(environment, windCodeSettings);
                CreateBaseDataV4_ApplySettings_Common(environment, windCodeSettings);
                windCodeSettings.Save();

                windCodeSettings = environment.GetEntityAs<WindCodeSettings>(ENTITYID_C2);
                CreateBaseDataV4_ApplySettings_C2(environment, windCodeSettings);
                CreateBaseDataV4_ApplySettings_Common(environment, windCodeSettings);
                windCodeSettings.Save();

                windCodeSettings = environment.GetEntityAs<WindCodeSettings>(ENTITYID_S1);
                CreateBaseDataV4_ApplySettings_S1(environment, windCodeSettings);
                //CreateBaseDataV4_ApplySettings_Common(environment, windCodeSettings);
                windCodeSettings.Save();

                windCodeSettings = environment.GetEntityAs<WindCodeSettings>(ENTITYID_S2);
                CreateBaseDataV4_ApplySettings_S2(environment, windCodeSettings);
                //CreateBaseDataV4_ApplySettings_Common(environment, windCodeSettings);
                windCodeSettings.Save();

                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Version 4 Schema Init


            #region Version 6 Schema Init

            protected OperationResult DoInitializeEntitiesV6(StorageSchemaIdentifier schemaVersion,
                StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: REMOVE all wind code settings, and re-create
                    WindCode windCodeN2 = environment.GetEntityAs<WindCode>(WindCode.EntityType.ENTITYID_N2);
                    windCodeN2.Settings.Delete(true);
                    environment.Entities.UnregisterItem(windCodeN2.Settings);

                    WindCode windCodeN3 = environment.GetEntityAs<WindCode>(WindCode.EntityType.ENTITYID_N3);
                    windCodeN3.Settings.Delete(true);
                    environment.Entities.UnregisterItem(windCodeN3.Settings);

                    WindCode windCodeN4 = environment.GetEntityAs<WindCode>(WindCode.EntityType.ENTITYID_N4);
                    windCodeN4.Settings.Delete(true);
                    environment.Entities.UnregisterItem(windCodeN4.Settings);

                    WindCode windCodeC1 = environment.GetEntityAs<WindCode>(WindCode.EntityType.ENTITYID_C1);
                    windCodeC1.Settings.Delete(true);
                    environment.Entities.UnregisterItem(windCodeC1.Settings);

                    WindCode windCodeC2 = environment.GetEntityAs<WindCode>(WindCode.EntityType.ENTITYID_C2);
                    windCodeC2.Settings.Delete(true);
                    environment.Entities.UnregisterItem(windCodeC2.Settings);

                    WindCode windCodeS1 = environment.GetEntityAs<WindCode>(WindCode.EntityType.ENTITYID_S1);
                    windCodeS1.Settings.Delete(true);
                    environment.Entities.UnregisterItem(windCodeS1.Settings);

                    WindCode windCodeS2 = environment.GetEntityAs<WindCode>(WindCode.EntityType.ENTITYID_S2);
                    windCodeS2.Settings.Delete(true);
                    environment.Entities.UnregisterItem(windCodeS2.Settings);

                // STEP 2: Re-initialise wind code settings
                    DoInitializeEntitiesV2(schemaVersion, schemaStatus, environment);
                    DoInitializeEntitiesV4(schemaVersion, schemaStatus, environment);

                // RETURN: Success
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion


            #endregion // Storage Initialisation






            #region Base Data Initialisation

            #region CMF Entity ID Constants

            public static readonly Guid ENTITYID_Default = new Guid("2A0AA28A-9A89-42A9-8C55-6C6B9CAF4048");

            public static readonly Guid ENTITYID_N2 = new Guid("915EF531-1B4E-44D6-A1C6-C6676B995224");
            public static readonly Guid ENTITYID_N3 = new Guid("A75381D1-A3FD-4A01-A518-C0001A50C6B5");
            public static readonly Guid ENTITYID_N4 = new Guid("00E9A847-8AF2-43A5-8949-E8FEBEEB1793");
            public static readonly Guid ENTITYID_C1 = new Guid("FB6FCD8D-65CD-45F7-A6C2-F1D6A4DA4905");
            public static readonly Guid ENTITYID_C2 = new Guid("04BDE340-C42D-468E-9674-CE23912F4753");

            public static readonly Guid ENTITYID_S1 = new Guid("89D2AD2C-F7A7-42EC-BF44-DFA2CCD1BF84");
            public static readonly Guid ENTITYID_S2 = new Guid("6FA10824-1B69-4596-8B84-74A0942BA38B");

            #endregion





            #region Schema V2 Base Data Initialisation


            //private static void CreateBaseData_Default(CMFEnvironment environment)
            //{
            //    WindCodeSettings item;

            //    item = new WindCodeSettings(environment)
            //    {
            //        Id = ENTITYID_Default,
            //        InitialState = ObjectInitState.New,

            //        Title = "Common Settings",
            //        Description =
            //            "The common wind code is used to store preferences that apply to multiple codes. " +
            //            "The values defined here will be used by all wind codes unless they are overridden by a specific wind code."
            //    };

            //    // Apply default properties
            //    CreateBaseData_ApplySharedDefaults(environment, item);

            //    // PROPERTY: Main Building Rafter Source
            //        item.MainBuildingRafterScheduleSource = (WindCodeMainBuildingRafterScheduleSource)0;

            //    item.Save(new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced});
            //}


            private static void CreateBaseDataV2_ApplySharedDefaults(CMFEnvironment environment, WindCodeSettings item)
            {
                // PROPERTY: Roof Pitches Availabvle
                    item.RoofPitchesAvailable.AppendValue(10.0, PropertySetArgs.SystemSpecifiedValue);
                    item.RoofPitchesAvailable.AppendValue(15.0, PropertySetArgs.SystemSpecifiedValue);
                    item.RoofPitchesAvailable.AppendValue(20.0, PropertySetArgs.SystemSpecifiedValue);
                    item.RoofPitchesAvailable.AppendValue(25.0, PropertySetArgs.SystemSpecifiedValue);
                    item.RoofPitchesAvailable.AppendValue(30.0, PropertySetArgs.SystemSpecifiedValue);

                // PROPERTY: Main Building Span Constraint
                    item.MainBuildingSpanConstraints = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 24000.0);
                    item.MainBuildingHeightConstraints = new NumericRange(ComparisonOperator.GTE, 1000.0, ComparisonOperator.LTE, 7000.0);
                    item.MainBuildingLengthConstraints = new NumericRange(ComparisonOperator.GTE, 1000.0, ComparisonOperator.LTE, 100000.0);


                // PROPERTY: Main Building Column Lateral Bracing Schedule
                    item.MainBuildingColumnLateralBracingSchedule.AppendValue(
                        new BuildingColumnLateralBracingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            HeightCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 4000),
                            LateralBracingCount = 1
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnLateralBracingSchedule.AppendValue(
                        new BuildingColumnLateralBracingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            HeightCondition = new NumericRange(ComparisonOperator.GT, 4000, ComparisonOperator.LTE, 5000),
                            LateralBracingCount = 2
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnLateralBracingSchedule.AppendValue(
                        new BuildingColumnLateralBracingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            HeightCondition = new NumericRange(ComparisonOperator.GT, 5000, ComparisonOperator.LTE, 6000),
                            LateralBracingCount = 3
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Main Building Rafter Lateral Bracing Schedule
                    item.MainBuildingRafterLateralBracingSchedule.AppendValue(
                        new BuildingRafterLateralBracingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.NONE, 0),
                            LateralBracingCount = 1
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Main Building Mullion Schedule
                    item.MainBuildingMullionSchedule.AppendValue(
                        new BuildingMullionSchedule(environment)
                            {
                                InitialState = ObjectInitState.New,
                                MullionHeightMaxCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 4000),
                                Part = environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C15012)
                            },
                            PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingMullionSchedule.AppendValue(
                        new BuildingMullionSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            MullionHeightMaxCondition = new NumericRange(ComparisonOperator.GT, 4000, ComparisonOperator.NONE, 0),
                            Part = environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C20015)
                        },
                            PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY : Main Building Eave Purlin Maximum Length
                    item.MainBuildingEavePurlinLengthMaximum = 8000.00;

                // PROPERTY: Maximum Purlin Length
                    item.PurlinLengthMaximum = 8500.0;

                // PROPERTY: Maximum Girt Length
                    item.GirtLengthMaximum = 8500.0;


                // PROPERTY: Awning Open Roof Pitch
                    item.AwningOpenRoofPitch = 3;

                // PROPERTY: Awning Enclosed Roof Pitch
                    item.AwningEnclosedRoofPitch = 5;

                // PROPERTY: Awning Span Constraint
                    item.AwningSpanConstraints = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 9000);

                // PROPERTY : Awning Eave Purlin Maximum Length
                    item.MainBuildingEavePurlinLengthMaximum = 8500.00;



                // PROPERTIES: RAD Properties
                    item.RadHeightConstraints = new NumericRange(ComparisonOperator.GTE, 500, ComparisonOperator.LTE, 5100);
                    item.RadWidthConstraints = new NumericRange(ComparisonOperator.GTE, 950, ComparisonOperator.LTE, 5100);


                // PROPERTIES: Part Schedules
                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleColumnBaseJointStandard, 
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_ColumnBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleColumnBaseJointCastIn,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_ColumnBaseJointCastIn, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleColumnBaseJointLegInGround,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_ColumnBaseJointLegInGround, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleMullionBaseJointStandard,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_MullionBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleMullionBaseJointCastIn,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_MullionBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleMullionBaseJointLegInGround,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_MullionBaseJointLegInGround, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleApexJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_ApexJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleApexTieToRafterJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_ApexTieToRafterJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleKneeJointLeft,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_KneeJointRed, ObjectDetailLevel.Summary)
                    );
                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleKneeJointRight,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_KneeJointGreen, ObjectDetailLevel.Summary)
                    );


                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleKneeBraceToRafterJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_KneeBraceToRafterJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleKneeBraceToColumnJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_KneeBraceToColumnJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleRakingBeamToColumnJointLeft,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_RakingBeamToColumnJointRed, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleRakingBeamToColumnJointRight,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_RakingBeamToColumnJointGreen, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleRakingBeamToRafterJointLeft,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_RakingBeamToRafterJointRed, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleRakingBeamToRafterJointRight,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_RakingBeamToRafterJointGreen, ObjectDetailLevel.Summary)
                    );


                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleAwningColumnBaseJointStandard,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_AwningColumnBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleAwningColumnBaseJointCastIn,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_AwningColumnBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleAwningColumnBaseJointLegInGround,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_AwningColumnBaseJointLegInGround, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleAwningColumnToRafterJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_AwningColumnToRafterJoint, ObjectDetailLevel.Summary)
                    );



                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleAwningEndRafterToPurlinJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_AwningEndRafterToPurlinJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleAwningIntermediateRafterToPurlinJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_AwningIntermediateRafterToPurlinJoint, ObjectDetailLevel.Summary)
                    );


                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleBarnAwningRafterToMainBuildingJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_AwningRafterToBuildingJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleStandardAwningRafterToMainBuildingJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_AwningRafterToBuildingJoint, ObjectDetailLevel.Summary)
                    );



                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleEndWallMullionToRafterJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_MullionToRafterJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleEndWallMullionBaseJointStandard,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_MullionBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleEndWallMullionBaseJointCastIn,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_MullionBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleEndWallMullionBaseJointLegInGround,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_MullionBaseJointLegInGround, ObjectDetailLevel.Summary)
                    );


                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleEndWallRADMullionToRafterJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_RADMullionToRafterJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleEndWallRADMullionBaseJointStandard,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_RADMullionBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleEndWallRADMullionBaseJointCastIn,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_RADMullionBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleEndWallRADMullionBaseJointLegInGround,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_RADMullionBaseJointLegInGround, ObjectDetailLevel.Summary)
                    );


                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleEndWallPADoorMullionToRafterJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_PADoorMullionTopJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleEndWallPADoorMullionBaseJointStandard,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_PADoorMullionBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleEndWallPADoorMullionBaseJointCastIn,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_PADoorMullionBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleEndWallPADoorMullionBaseJointLegInGround,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_PADoorMullionBaseJointLegInGround, ObjectDetailLevel.Summary)
                    );



                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleSideWallMullionTopJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_MullionToRafterJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleSideWallMullionBaseJointStandard,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_MullionBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleSideWallMullionBaseJointCastIn,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_MullionBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleSideWallMullionBaseJointLegInGround,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_MullionBaseJointLegInGround, ObjectDetailLevel.Summary)
                    );


                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleSideWallRADMullionTopJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_RADMullionToRafterJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleSideWallRADMullionBaseJointStandard,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_RADMullionBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleSideWallRADMullionBaseJointCastIn,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_RADMullionBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleSideWallRADMullionBaseJointLegInGround,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_RADMullionBaseJointLegInGround, ObjectDetailLevel.Summary)
                    );


                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleSideWallPADoorMullionTopJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_PADoorMullionTopJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleSideWallPADoorMullionBaseJointStandard,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_PADoorMullionBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleSideWallPADoorMullionBaseJointCastIn,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_PADoorMullionBaseJointStandard, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleSideWallPADoorMullionBaseJointLegInGround,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_PADoorMullionBaseJointLegInGround, ObjectDetailLevel.Summary)
                    );


                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleEavePurlinToColumnJointNoJoin,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_EavePurlinToColumnJointNoJoin, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleEavePurlinToColumnJointWithJoin,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_EavePurlinToColumnJointWithJoin, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleBuildingRafterToPurlinJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_BuildingRafterToPurlinJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleMullionToGirtJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_MullionToGirtJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleRADMullionToGirtJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_RADMullionToGirtJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartSchedulePADoorMullionToGirtJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_InPlaneUprightToGirtJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleWindowUprightToGirtJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_InPlaneUprightToGirtJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleColumnToGirtJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_FixedUprightToGirtJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleAwningColumnToGirtJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_FixedUprightToGirtJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleStubBraceToMullionJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_StubBraceToMullionJoint, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleStubBraceToPurlinJoint,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_StubBraceToPurlinJoint, ObjectDetailLevel.Summary)
                    );



                    // Per-Component Part Schedules

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleBuildingComponent,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_BuildingComponent, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartSchedulePortalFrameRakingBeamComponent,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_PortalFrameRakingBeamComponent, ObjectDetailLevel.Summary)
                    );


                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleAwningComponent,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_AwningComponent, ObjectDetailLevel.Summary)
                    );


                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleWallSpanComponent,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_WallSpanComponent, ObjectDetailLevel.Summary)
                    );




                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleWindowComponent,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_WindowComponent, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartScheduleRADComponent,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_RADComponent, ObjectDetailLevel.Summary)
                    );

                    item.SetSimplePropertyValue(
                        PROPNAME_PartSchedulePADoorComponent,
                        environment.GetEntity(PartSchedule.EntityType.ENTITYID_PADoorComponent, ObjectDetailLevel.Summary)
                    );

                    // - - - - TEMPLATE - - - - - - 
                    //item.SetSimplePropertyValue(
                    //    XXX,
                    //    environment.GetEntity(PartSchedule.EntityType.XXX, ObjectDetailLevel.Summary)
                    //);

                    

            }


            private static void CreateBaseDataV2_N2(CMFEnvironment environment)
            {
                WindCodeSettings item;

                item = new WindCodeSettings(environment)
                {
                    Id = ENTITYID_N2,
                    InitialState = ObjectInitState.New,
                };

                // Apply default properties
                CreateBaseDataV2_ApplySharedDefaults(environment, item);

                #region Wind Code Data

                // PROPERTY: Column and Rafter Source
                    item.MainBuildingRafterScheduleSource = WindCodeMainBuildingRafterScheduleSource.FromColumnRafterSchedule;

                // PROPERTY: Column and Rafter Schedule
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15015],
                        }, 
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 10000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.LTE, 12000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25015],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Apex Tie Schedule
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 10000),
                            HeightCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z20015],
                        }, 
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.LTE, 12000),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z20019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25015],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Knee Brace Schedule
                    item.MainBuildingKneeBraceSchedule.AppendValue(
                        new BuildingKneeBraceSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Raking Beam Schedule
                    item.MainBuildingRakingBeamSchedule.AppendValue(
                        new BuildingRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25015],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingRakingBeamSchedule.AppendValue(
                        new BuildingRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 12000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingRakingBeamSchedule.AppendValue(
                        new BuildingRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Bay Size Schedule
                    item.MainBuildingBaySizeMaxSchedule.AppendValue(
                        new BuildingBaySizeMaxSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 18000),
                            Value = 4000.0,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingBaySizeMaxSchedule.AppendValue(
                        new BuildingBaySizeMaxSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            Value = 3500.0,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Main Building Girt Purlin Lateral Bracing Schedule
                    item.MainBuildingGirtPurlinLateralBracingSchedule.AppendValue(
                        new BuildingPurlinAndGirtLateralBracingSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.GT, 3500, ComparisonOperator.NONE, 0),
                            LateralBracingRatio = 2
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingGirtPurlinLateralBracingSchedule.AppendValue(
                        new BuildingPurlinAndGirtLateralBracingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.NONE, 0),
                            LateralBracingRatio = 2
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Girt Material
                    item.GirtMaterial = environment.Entities[TopHatSteel.EntityType.ENTITYID_TH64075] as LinearMetal;

                // PROPERTY: Girt Spacing Maximum
                    // IGNORE

                // PROPERTY: Girt Spacing Schedule
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_CustomOrb] as SheetMetal,
                            EndSpanSpacingMax = 1800,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1800,
                            IntermediateSpanSpacingPreferred = 1500,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 5,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue                        
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_MultiClad] as SheetMetal,
                            EndSpanSpacingMax = 1800,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1800,
                            IntermediateSpanSpacingPreferred = 1500,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimDek] as SheetMetal,
                            EndSpanSpacingMax = 1800,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1800,
                            IntermediateSpanSpacingPreferred = 1500,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimWall] as SheetMetal,
                            EndSpanSpacingMax = 1800,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1800,
                            IntermediateSpanSpacingPreferred = 1500,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Purlin Material
                    item.PurlinMaterial = environment.Entities[TopHatSteel.EntityType.ENTITYID_TH64075] as LinearMetal;

                // PROPERTY: Purlin Spacing Maximum
                    // IGNORE

                // PROPERTY: Purlin Spacing Schedule
                    item.PurlinSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_CustomOrb] as SheetMetal,
                            EndSpanSpacingMax = 900,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1200,
                            IntermediateSpanSpacingPreferred = 1200,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 5,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipScrew50)
                        },
                        PropertySetArgs.SystemSpecifiedValue                        
                    );
                    item.PurlinSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimDek] as SheetMetal,
                            EndSpanSpacingMax = 1300,
                            EndSpanSpacingPreferred = 1300,
                            IntermediateSpanSpacingMax = 1500,
                            IntermediateSpanSpacingPreferred = 1500,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipScrew50)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                
                // PROPERTY: MainBuildingFootingPiersSchedule
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            FootingDepth = 650,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 12000),
                            FootingDepth = 750,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            FootingDepth = 850,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            FootingDepth = 900,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            FootingDepth = 1000,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: MainBuildingFootingMassSlabSchedule
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            FootingDepth = 450,
                            FootingLength = 500,
                            FootingWidth = 500,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 12000),
                            FootingDepth = 450,
                            FootingLength = 500,
                            FootingWidth = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            FootingDepth = 550,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            FootingDepth = 600,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            FootingDepth = 700,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Awning Column Rafter Schedule
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 3000),
                            AwningIsEnclosedCondition = false,
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C10012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 4500),
                            AwningIsEnclosedCondition = false,
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C10015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 6000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.LTE, 7500),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7500, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Awning Column/Rafter with Raking Beam Schedule
                    item.AwningColumnRafterScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 6000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );



                // PROPERTY: Awning Purlin Schedule
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 4500),
                            AwningIsEnclosedCondition = false,
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C10012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Awning Purlin with Raking Beam Schedule
                    item.AwningPurlinScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 6000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );




                // PROPERTY: AwningFootingNoSlabSchedule
                    item.AwningFootingNoSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 3000),
                            FootingDiameter = 450,
                            FootingDepth = 500
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingNoSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 6000),
                            FootingDiameter = 450,
                            FootingDepth = 600
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );



                // PROPERTY: AwningFootingSlabSchedule
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 1500),
                            FootingDiameter = 300,
                            FootingDepth = 400
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 1500, ComparisonOperator.LTE, 3000),
                            FootingDiameter = 300,
                            FootingDepth = 450
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 4500),
                            FootingDiameter = 300,
                            FootingDepth = 500 
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.LTE, 6000),
                            FootingDiameter = 300,
                            FootingDepth = 550
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                item.RadWindlocksMandatory = false;

                #endregion // Wind Code Data

                // SAVE Wind Code
                item.Save(new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced});
            }


            private static void CreateBaseDataV2_N3(CMFEnvironment environment)
            {
                WindCodeSettings item;

                item = new WindCodeSettings(environment)
                {
                    Id = ENTITYID_N3,
                    InitialState = ObjectInitState.New,
                };

                // Apply default properties
                CreateBaseDataV2_ApplySharedDefaults(environment, item);

                #region Wind Code Data

                // PROPERTY: Column and Rafter Source
                    item.MainBuildingRafterScheduleSource = WindCodeMainBuildingRafterScheduleSource.FromColumnRafterSchedule;

                // PROPERTY: Column and Rafter Schedule
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15019],
                        }, 
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 10000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.LTE, 12000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_SC30024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Apex Tie Schedule
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 10000),
                            HeightCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z20019],
                        }, 
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.LTE, 12000),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z20024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Knee Brace Schedule
                    item.MainBuildingKneeBraceSchedule.AppendValue(
                        new BuildingKneeBraceSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Raking Beam Schedule
                    item.MainBuildingRakingBeamSchedule.AppendValue(
                        new BuildingRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25015],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingRakingBeamSchedule.AppendValue(
                        new BuildingRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 10000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingRakingBeamSchedule.AppendValue(
                        new BuildingRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Bay Size Schedule
                    item.MainBuildingBaySizeMaxSchedule.AppendValue(
                        new BuildingBaySizeMaxSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 18000),
                            Value = 4000.0,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingBaySizeMaxSchedule.AppendValue(
                        new BuildingBaySizeMaxSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            Value = 3500.0,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Main Building Girt Purlin Lateral Bracing Schedule
                    item.MainBuildingGirtPurlinLateralBracingSchedule.AppendValue(
                        new BuildingPurlinAndGirtLateralBracingSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.GT, 3500, ComparisonOperator.NONE, 0),
                            LateralBracingRatio = 2
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingGirtPurlinLateralBracingSchedule.AppendValue(
                        new BuildingPurlinAndGirtLateralBracingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.NONE, 0),
                            LateralBracingRatio = 2
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Girt Material
                    item.GirtMaterial = environment.Entities[TopHatSteel.EntityType.ENTITYID_TH64075] as LinearMetal;

                // PROPERTY: Girt Spacing Maximum
                    // IGNORE

                // PROPERTY: Girt Spacing Schedule
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_CustomOrb] as SheetMetal,
                            EndSpanSpacingMax = 1800,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1800,
                            IntermediateSpanSpacingPreferred = 1500,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 5,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue                        
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_MultiClad] as SheetMetal,
                            EndSpanSpacingMax = 1800,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1800,
                            IntermediateSpanSpacingPreferred = 1500,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimDek] as SheetMetal,
                            EndSpanSpacingMax = 1800,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1800,
                            IntermediateSpanSpacingPreferred = 1500,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimWall] as SheetMetal,
                            EndSpanSpacingMax = 1800,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1800,
                            IntermediateSpanSpacingPreferred = 1500,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Purlin Material
                    item.PurlinMaterial = environment.Entities[TopHatSteel.EntityType.ENTITYID_TH64075] as LinearMetal;


                // PROPERTY: Purlin Spacing Schedule
                    item.PurlinSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_CustomOrb] as SheetMetal,
                            EndSpanSpacingMax = 900,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1200,
                            IntermediateSpanSpacingPreferred = 1200,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 5,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipScrew50)
                        },
                        PropertySetArgs.SystemSpecifiedValue                        
                    );
                    item.PurlinSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimDek] as SheetMetal,
                            EndSpanSpacingMax = 1300,
                            EndSpanSpacingPreferred = 1300,
                            IntermediateSpanSpacingMax = 1500,
                            IntermediateSpanSpacingPreferred = 1500,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipScrew50)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                
                // PROPERTY: MainBuildingFootingPiersSchedule
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            FootingDepth = 650,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 12000),
                            FootingDepth = 750,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            FootingDepth = 850,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            FootingDepth = 900,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            FootingDepth = 1000,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: MainBuildingFootingMassSlabSchedule
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            FootingDepth = 450,
                            FootingLength = 500,
                            FootingWidth = 500,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 12000),
                            FootingDepth = 450,
                            FootingLength = 500,
                            FootingWidth = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            FootingDepth = 550,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            FootingDepth = 600,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            FootingDepth = 700,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );




                // PROPERTY: Awning Column Rafter Schedule
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 1500),
                            AwningIsEnclosedCondition = false,
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C10012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 1500, ComparisonOperator.LTE, 3000),
                            AwningIsEnclosedCondition = false,
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C10015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 4500),
                            AwningIsEnclosedCondition = false,
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C10019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 6000),       // Note: this overlaps previous ranges due to open-ended "is enclosed" condition.
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.LTE, 7500),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15024]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7500, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Awning Column/Rafter with Raking Beam Schedule
                    item.AwningColumnRafterScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 6000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Awning Purlin Schedule
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 4500),
                            AwningIsEnclosedCondition = false,
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C10012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 7500),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7500, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Awning Purlin with Raking Beam Schedule
                    item.AwningPurlinScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 6000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: AwningFootingNoSlabSchedule
                    item.AwningFootingNoSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 3000),
                            FootingDiameter = 500,
                            FootingDepth = 500
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingNoSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 6000),
                            FootingDiameter = 500,
                            FootingDepth = 600
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );



                // PROPERTY: AwningFootingSlabSchedule
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 1500),
                            FootingDiameter = 350,
                            FootingDepth = 400
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 1500, ComparisonOperator.LTE, 3000),
                            FootingDiameter = 350,
                            FootingDepth = 450
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 4500),
                            FootingDiameter = 350,
                            FootingDepth = 500
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.LTE, 6000),
                            FootingDiameter = 350,
                            FootingDepth = 550
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTIES: RAD Properties
                    item.RadWindlocksMandatory = false;

                #endregion Wind Code Data

                // SAVE Wind Code
                item.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });
            }

            private static void CreateBaseDataV2_N4(CMFEnvironment environment)
            {
                WindCodeSettings item;

                item = new WindCodeSettings(environment)
                {
                    Id = ENTITYID_N4,
                    InitialState = ObjectInitState.New,
                };

                // Apply default properties
                CreateBaseDataV2_ApplySharedDefaults(environment, item);

                #region Wind Code Data

                // PROPERTY: Column and Rafter Source
                    item.MainBuildingRafterScheduleSource = WindCodeMainBuildingRafterScheduleSource.FromColumnRafterSchedule;

                // PROPERTY: Column and Rafter Schedule
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015],
                        }, 
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 10000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.LTE, 12000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_SC30030],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_SC35030],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Apex Tie Schedule
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            HeightCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z20015],
                        }, 
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 10000),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z20024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Knee Brace Schedule
                    item.MainBuildingKneeBraceSchedule.AppendValue(
                        new BuildingKneeBraceSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 10000),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z20024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingKneeBraceSchedule.AppendValue(
                        new BuildingKneeBraceSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Raking Beam Schedule
                    item.MainBuildingRakingBeamSchedule.AppendValue(
                        new BuildingRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            //SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Bay Size Schedule
                    item.MainBuildingBaySizeMaxSchedule.AppendValue(
                        new BuildingBaySizeMaxSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 15000),
                            Value = 4000.0,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingBaySizeMaxSchedule.AppendValue(
                        new BuildingBaySizeMaxSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.NONE, 0),
                            Value = 3500.0,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Main Building Girt Purlin Lateral Bracing Schedule
                    item.MainBuildingGirtPurlinLateralBracingSchedule.AppendValue(
                        new BuildingPurlinAndGirtLateralBracingSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 15000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.GT, 3500, ComparisonOperator.NONE, 0),
                            LateralBracingRatio = 2
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingGirtPurlinLateralBracingSchedule.AppendValue(
                        new BuildingPurlinAndGirtLateralBracingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.NONE, 0),
                            LateralBracingRatio = 2
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Girt Material
                    item.GirtMaterial = environment.Entities[TopHatSteel.EntityType.ENTITYID_TH64100] as LinearMetal;

                // PROPERTY: Girt Spacing Maximum
                    // IGNORE

                // PROPERTY: Girt Spacing Schedule
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_CustomOrb] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 5,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue                        
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_MultiClad] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimDek] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimWall] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Purlin Material
                    item.PurlinMaterial = environment.Entities[TopHatSteel.EntityType.ENTITYID_TH64100] as LinearMetal;


                // PROPERTY: Purlin Spacing Schedule
                    item.PurlinSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_CustomOrb] as SheetMetal,
                            EndSpanSpacingMax = 900,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 5,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipScrew50)
                        },
                        PropertySetArgs.SystemSpecifiedValue                        
                    );
                    item.PurlinSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimDek] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipScrew50)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                
                // PROPERTY: MainBuildingFootingPiersSchedule
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            FootingDepth = 750,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 12000),
                            FootingDepth = 900,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            FootingDepth = 1100,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            FootingDepth = 900,
                            FootingDiameter = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            FootingDepth = 1100,
                            FootingDiameter = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: MainBuildingFootingMassSlabSchedule
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            FootingDepth = 500,
                            FootingLength = 500,
                            FootingWidth = 500,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 12000),
                            FootingDepth = 500,
                            FootingLength = 500,
                            FootingWidth = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            FootingDepth = 600,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            FootingDepth = 650,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            FootingDepth = 750,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );




                // PROPERTY: Awning Column Rafter Schedule
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 1500),
                            AwningIsEnclosedCondition = false,
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C10015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 1500, ComparisonOperator.LTE, 3000),
                            AwningIsEnclosedCondition = false,
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C10019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 4500),       // Note: this overlaps previous ranges due to open-ended "is enclosed" condition.
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.LTE, 6000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.LTE, 7500),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7500, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Awning Column/Rafter with Raking Beam Schedule
                    item.AwningColumnRafterScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 6000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );



                // PROPERTY: Awning Purlin Schedule
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 3000),
                            AwningIsEnclosedCondition = false,
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C10012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 4500),       // Note: this overlaps previous ranges due to open-ended "is enclosed" condition.
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.LTE, 7500),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7500, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Awning Purlin with Raking Beam Schedule
                    item.AwningPurlinScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 6000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );





                // PROPERTY: AwningFootingNoSlabSchedule
                    item.AwningFootingNoSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 1500),
                            FootingDiameter = 500,
                            FootingDepth = 650
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingNoSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 1500, ComparisonOperator.LTE, 3000),
                            FootingDiameter = 500,
                            FootingDepth = 700
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingNoSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 6000),
                            FootingDiameter = 500,
                            FootingDepth = 750
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );



                // PROPERTY: AwningFootingSlabSchedule
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 3000),
                            FootingDiameter = 500,
                            FootingDepth = 500
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 4500),
                            FootingDiameter = 500,
                            FootingDepth = 600
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.LTE, 6000),
                            FootingDiameter = 500,
                            FootingDepth = 650
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTIES: RAD Properties
                    item.RadWindlocksMandatory = false;

                #endregion Wind Code Data

                // SAVE Wind Code
                item.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });
            }


            private static void CreateBaseDataV2_C1(CMFEnvironment environment)
            {
                WindCodeSettings item;

                item = new WindCodeSettings(environment)
                {
                    Id = ENTITYID_C1,
                    InitialState = ObjectInitState.New,
                };

                // Apply default properties
                CreateBaseDataV2_ApplySharedDefaults(environment, item);

                #region Wind Code Data

                // PROPERTY: Column and Rafter Source
                    item.MainBuildingRafterScheduleSource = WindCodeMainBuildingRafterScheduleSource.FromColumnRafterSchedule;

                // PROPERTY: Column and Rafter Schedule
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015],
                        }, 
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 10000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.LTE, 12000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_SC30030],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_SC35030],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Apex Tie Schedule
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            HeightCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z20015],
                        }, 
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 10000),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z20024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Knee Brace Schedule
                    item.MainBuildingKneeBraceSchedule.AppendValue(
                        new BuildingKneeBraceSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 10000),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z20024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingKneeBraceSchedule.AppendValue(
                        new BuildingKneeBraceSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );



                // PROPERTY: Raking Beam Schedule
                    item.MainBuildingRakingBeamSchedule.AppendValue(
                        new BuildingRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25015],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingRakingBeamSchedule.AppendValue(
                        new BuildingRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 10000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingRakingBeamSchedule.AppendValue(
                        new BuildingRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Bay Size Schedule
                    item.MainBuildingBaySizeMaxSchedule.AppendValue(
                        new BuildingBaySizeMaxSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 15000),
                            Value = 4000.0,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingBaySizeMaxSchedule.AppendValue(
                        new BuildingBaySizeMaxSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.NONE, 0),
                            Value = 3500.0,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Main Building Girt Purlin Lateral Bracing Schedule
                    item.MainBuildingGirtPurlinLateralBracingSchedule.AppendValue(
                        new BuildingPurlinAndGirtLateralBracingSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 15000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.GT, 3500, ComparisonOperator.NONE, 0),
                            LateralBracingRatio = 1
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingGirtPurlinLateralBracingSchedule.AppendValue(
                        new BuildingPurlinAndGirtLateralBracingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.NONE, 0),
                            LateralBracingRatio = 1
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Girt Material
                    item.GirtMaterial = environment.Entities[TopHatSteel.EntityType.ENTITYID_TH64100] as LinearMetal;

                // PROPERTY: Girt Spacing Maximum
                    // IGNORE

                // PROPERTY: Girt Spacing Schedule
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_CustomOrb] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 5,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue                        
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_MultiClad] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimDek] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimWall] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Purlin Material
                    item.PurlinMaterial = environment.Entities[TopHatSteel.EntityType.ENTITYID_TH64100] as LinearMetal;


                // PROPERTY: Purlin Spacing Schedule
                    item.PurlinSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_CustomOrb] as SheetMetal,
                            EndSpanSpacingMax = 900,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 5,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipScrew50)
                        },
                        PropertySetArgs.SystemSpecifiedValue                        
                    );
                    item.PurlinSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimDek] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipScrew50)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                
                // PROPERTY: MainBuildingFootingPiersSchedule
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            FootingDepth = 750,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 12000),
                            FootingDepth = 900,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            FootingDepth = 1100,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            FootingDepth = 900,
                            FootingDiameter = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            FootingDepth = 1100,
                            FootingDiameter = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: MainBuildingFootingMassSlabSchedule
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            FootingDepth = 500,
                            FootingLength = 500,
                            FootingWidth = 500,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 12000),
                            FootingDepth = 500,
                            FootingLength = 500,
                            FootingWidth = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            FootingDepth = 600,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            FootingDepth = 650,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            FootingDepth = 750,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );




                // PROPERTY: Awning Column Rafter Schedule
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 1500),
                            AwningIsEnclosedCondition = false,
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C10015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 1500, ComparisonOperator.LTE, 3000),
                            AwningIsEnclosedCondition = false,
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C10019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 4500),       // Note: this overlaps previous ranges due to open-ended "is enclosed" condition.
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.LTE, 6000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.LTE, 7500),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7500, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Awning Column/Rafter Raking Beam Schedule
                    item.AwningColumnRafterScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 6000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );



                // PROPERTY: Awning Purlin Schedule
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 3000),
                            AwningIsEnclosedCondition = false,
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C10012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 4500),       // Note: this overlaps previous ranges due to open-ended "is enclosed" condition.
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.LTE, 7500),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7500, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );



                // PROPERTY: Purlin (with Raking Beam) Schedule
                    item.AwningPurlinScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 6000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );





                // PROPERTY: AwningFootingNoSlabSchedule
                    item.AwningFootingNoSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 1500),
                            FootingDiameter = 450,
                            FootingDepth = 600
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingNoSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 1500, ComparisonOperator.LTE, 3000),
                            FootingDiameter = 500,
                            FootingDepth = 600
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingNoSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 6000),
                            FootingDiameter = 500,
                            FootingDepth = 700
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );



                // PROPERTY: AwningFootingSlabSchedule
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 3000),
                            FootingDiameter = 450,
                            FootingDepth = 500
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 4500),
                            FootingDiameter = 450,
                            FootingDepth = 600
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.LTE, 6000),
                            FootingDiameter = 450,
                            FootingDepth = 650
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTIES: RAD Properties
                    item.RadWindlocksMandatory = true;

                #endregion Wind Code Data


                #region Joint Schedules

                item.SetSimplePropertyValue(
                    PROPNAME_PartScheduleColumnBaseJointStandard,
                    environment.GetEntity(PartSchedule.EntityType.ENTITYID_ColumnBaseJointStandardHighWind, ObjectDetailLevel.Summary)
                );

                item.SetSimplePropertyValue(
                    PROPNAME_PartScheduleAwningColumnBaseJointStandard,
                    environment.GetEntity(PartSchedule.EntityType.ENTITYID_AwningColumnBaseJointStandardHighWind, ObjectDetailLevel.Summary)
                );

                item.SetSimplePropertyValue(
                    PROPNAME_PartScheduleBuildingRafterToPurlinJoint,
                    environment.GetEntity(PartSchedule.EntityType.ENTITYID_BuildingRafterToPurlinJointHighWind, ObjectDetailLevel.Summary)
                );

                item.SetSimplePropertyValue(
                    PROPNAME_PartScheduleMullionToGirtJoint,
                    environment.GetEntity(PartSchedule.EntityType.ENTITYID_MullionToGirtJointHighWind, ObjectDetailLevel.Summary)
                );

                item.SetSimplePropertyValue(
                    PROPNAME_PartScheduleColumnToGirtJoint,
                    environment.GetEntity(PartSchedule.EntityType.ENTITYID_FixedUprightToGirtJointHighWind, ObjectDetailLevel.Summary)
                );

                item.SetSimplePropertyValue(
                    PROPNAME_PartScheduleAwningColumnToGirtJoint,
                    environment.GetEntity(PartSchedule.EntityType.ENTITYID_FixedUprightToGirtJointHighWind, ObjectDetailLevel.Summary)
                );


                #endregion // Joint Schedules


                // SAVE Wind Code
                item.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });
            }

            private static void CreateBaseDataV2_C2(CMFEnvironment environment)
            {
                WindCodeSettings item;

                item = new WindCodeSettings(environment)
                {
                    Id = ENTITYID_C2,
                    InitialState = ObjectInitState.New,
                };

                // Apply default properties
                CreateBaseDataV2_ApplySharedDefaults(environment, item);

                #region Wind Code Data

                // PROPERTY: Column and Rafter Source
                    item.MainBuildingRafterScheduleSource = WindCodeMainBuildingRafterScheduleSource.FromColumnRafterSchedule;

                // PROPERTY: Column and Rafter Schedule
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20019],
                        }, 
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 10000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.LTE, 15000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_SC35030],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_SC40030],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Apex Tie Schedule
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            HeightCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z20015],
                        }, 
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );



                // PROPERTY: Knee Brace Schedule
                    item.MainBuildingKneeBraceSchedule.AppendValue(
                        new BuildingKneeBraceSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );



                // PROPERTY: Raking Beam Schedule
                    item.MainBuildingRakingBeamSchedule.AppendValue(
                        new BuildingRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            //SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25024],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Bay Size Schedule
                    item.MainBuildingBaySizeMaxSchedule.AppendValue(
                        new BuildingBaySizeMaxSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 15000),
                            Value = 4000.0,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingBaySizeMaxSchedule.AppendValue(
                        new BuildingBaySizeMaxSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.NONE, 0),
                            Value = 3500.0,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Main Building Girt Purlin Lateral Bracing Schedule
                    item.MainBuildingGirtPurlinLateralBracingSchedule.AppendValue(
                        new BuildingPurlinAndGirtLateralBracingSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 15000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.GT, 3500, ComparisonOperator.NONE, 0),
                            LateralBracingRatio = 1
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingGirtPurlinLateralBracingSchedule.AppendValue(
                        new BuildingPurlinAndGirtLateralBracingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.NONE, 0),
                            LateralBracingRatio = 1
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Girt Material
                    item.GirtMaterial = environment.Entities[TopHatSteel.EntityType.ENTITYID_TH64100] as LinearMetal;

                // PROPERTY: Girt Spacing Maximum
                    // IGNORE

                // PROPERTY: Girt Spacing Schedule
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_CustomOrb] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 5,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue                        
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_MultiClad] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimDek] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimWall] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Purlin Material
                    item.PurlinMaterial = environment.Entities[TopHatSteel.EntityType.ENTITYID_TH64100] as LinearMetal;


                // PROPERTY: Purlin Spacing Schedule
                    item.PurlinSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_CustomOrb] as SheetMetal,
                            EndSpanSpacingMax = 900,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 5,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipScrew50)
                        },
                        PropertySetArgs.SystemSpecifiedValue                        
                    );
                    item.PurlinSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimDek] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipScrew50)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                
                // PROPERTY: MainBuildingFootingPiersSchedule
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            FootingDepth = 750,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 12000),
                            FootingDepth = 900,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            FootingDepth = 1100,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            FootingDepth = 900,
                            FootingDiameter = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            FootingDepth = 1100,
                            FootingDiameter = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: MainBuildingFootingMassSlabSchedule
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            FootingDepth = 500,
                            FootingLength = 500,
                            FootingWidth = 500,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 12000),
                            FootingDepth = 500,
                            FootingLength = 500,
                            FootingWidth = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            FootingDepth = 600,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            FootingDepth = 650,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            FootingDepth = 750,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );




                // PROPERTY: Awning Column Rafter Schedule
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 1500),
                            AwningIsEnclosedCondition = false,
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C10019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 3000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 4500),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.LTE, 6000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterSchedule.AppendValue(
                        new AwningColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7500, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25024]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );



                // PROPERTY: Awning Column/Rafter with Raking Beam Schedule
                    item.AwningColumnRafterScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 4500),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.LTE, 6000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.LTE, 7500),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningColumnRafterScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7500, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25024]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Awning Purlin Schedule
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 1500),
                            AwningIsEnclosedCondition = false,
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C10012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 3000),   // Note: this overlaps previous ranges due to open-ended "is enclosed" condition.
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15012]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 4500),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinSchedule.AppendValue(
                        new AwningPurlinSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Awning Purlin with Raking Beam Schedule
                    item.AwningPurlinScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 4500),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningPurlinScheduleRakingBeam.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25015]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: AwningFootingNoSlabSchedule
                    item.AwningFootingNoSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 1500),
                            FootingDiameter = 500,
                            FootingDepth = 700
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingNoSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 1500, ComparisonOperator.LTE, 3000),
                            FootingDiameter = 500,
                            FootingDepth = 750
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingNoSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 6000),
                            FootingDiameter = 500,
                            FootingDepth = 800
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );



                // PROPERTY: AwningFootingSlabSchedule
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 1500),
                            FootingDiameter = 450,
                            FootingDepth = 600
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 1500, ComparisonOperator.LTE, 3000),
                            FootingDiameter = 500,
                            FootingDepth = 600
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 4500),
                            FootingDiameter = 500,
                            FootingDepth = 700
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningFootingSlabSchedule.AppendValue(
                        new AwningFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.LTE, 6000),
                            FootingDiameter = 500,
                            FootingDepth = 750
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                

                // PROPERTIES: RAD Properties
                    item.RadWindlocksMandatory = true;

                #endregion Wind Code Data


                #region Joint Schedules

                item.SetSimplePropertyValue(
                    PROPNAME_PartScheduleColumnBaseJointStandard,
                    environment.GetEntity(PartSchedule.EntityType.ENTITYID_ColumnBaseJointStandardHighWind, ObjectDetailLevel.Summary)
                );

                item.SetSimplePropertyValue(
                    PROPNAME_PartScheduleAwningColumnBaseJointStandard,
                    environment.GetEntity(PartSchedule.EntityType.ENTITYID_AwningColumnBaseJointStandardHighWind, ObjectDetailLevel.Summary)
                );

                item.SetSimplePropertyValue(
                    PROPNAME_PartScheduleMullionToGirtJoint,
                    environment.GetEntity(PartSchedule.EntityType.ENTITYID_MullionToGirtJointHighWind, ObjectDetailLevel.Summary)
                );



                item.SetSimplePropertyValue(
                    PROPNAME_PartScheduleBuildingRafterToPurlinJoint,
                    environment.GetEntity(PartSchedule.EntityType.ENTITYID_BuildingRafterToPurlinJointHighWind, ObjectDetailLevel.Summary)
                );



                item.SetSimplePropertyValue(
                    PROPNAME_PartScheduleColumnToGirtJoint,
                    environment.GetEntity(PartSchedule.EntityType.ENTITYID_FixedUprightToGirtJointHighWind, ObjectDetailLevel.Summary)
                );

                item.SetSimplePropertyValue(
                    PROPNAME_PartScheduleAwningColumnToGirtJoint,
                    environment.GetEntity(PartSchedule.EntityType.ENTITYID_FixedUprightToGirtJointHighWind, ObjectDetailLevel.Summary)
                );


                #endregion // Joint Schedules


                // SAVE Wind Code
                item.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });
            }


            private static void CreateBaseDataV2_S1(CMFEnvironment environment)
            {
                WindCodeSettings item;

                item = new WindCodeSettings(environment)
                {
                    Id = ENTITYID_S1,
                    InitialState = ObjectInitState.New,
                };

                // Apply default properties
                CreateBaseDataV2_ApplySharedDefaults(environment, item);

                #region Wind Code Data

                // PROPERTY: Building Constraints
                    item.MainBuildingSpanConstraints = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 15000.0);
                    item.MainBuildingHeightConstraints = new NumericRange(ComparisonOperator.GTE, 1000.0, ComparisonOperator.LTE, 6000.0);
                    item.MainBuildingLengthConstraints = new NumericRange(ComparisonOperator.GTE, 1000.0, ComparisonOperator.LTE, 100000.0);

                // PROPERTY: Column and Rafter Source
                    item.MainBuildingRafterScheduleSource = WindCodeMainBuildingRafterScheduleSource.FromColumnRafterSchedule;

                // PROPERTY: Roof Pitches Available
                    item.RoofPitchesAvailable.Clear(PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                    item.RoofPitchesAvailable.AppendValue(20.0, PropertySetArgs.SystemSpecifiedValue);
                    item.RoofPitchesAvailable.AppendValue(25.0, PropertySetArgs.SystemSpecifiedValue);
                    item.RoofPitchesAvailable.AppendValue(30.0, PropertySetArgs.SystemSpecifiedValue);

                // PROPERTY: Column and Rafter Source
                    item.MainBuildingRafterScheduleSource = WindCodeMainBuildingRafterScheduleSource.FromColumnRafterSchedule;

                // PROPERTY: Column and Rafter Schedule
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_SC20024],                 
                        }, 
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 10000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_SC25024],                  
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 10000, ComparisonOperator.LTE, 15000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_SC30030],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Apex Tie Schedule
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 7600),
                            HeightCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z20015],
                        }, 
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Knee Brace Schedule
                    item.MainBuildingKneeBraceSchedule.AppendValue(
                        new BuildingKneeBraceSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Raking Beam Schedule
                    item.MainBuildingRakingBeamSchedule.AppendValue(
                        new BuildingRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.NONE, 7600),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25024],      // Changed from SC25024
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Bay Size Schedule
                    item.MainBuildingBaySizeMaxSchedule.AppendValue(
                        new BuildingBaySizeMaxSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.NONE, 0),
                            Value = 3500.0,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Main Building Girt Purlin Lateral Bracing Schedule
                    item.MainBuildingGirtPurlinLateralBracingSchedule.AppendValue(
                        new BuildingPurlinAndGirtLateralBracingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            LateralBracingRatio = 1
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                #region Girts and Purlins

                // PROPERTY: Girt Material
                    item.GirtMaterial = environment.Entities[TopHatSteel.EntityType.ENTITYID_TH64100] as LinearMetal;

                // PROPERTY: Girt Spacing Maximum
                    // IGNORE

                // PROPERTY: Girt Spacing Schedule
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_CustomOrb] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 5,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue                        
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_MultiClad] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimDek] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimWall] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Purlin Material
                    item.PurlinMaterial = environment.Entities[TopHatSteel.EntityType.ENTITYID_TH64100] as LinearMetal;


                // PROPERTY: Purlin Spacing Schedule
                    item.PurlinSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_CustomOrb] as SheetMetal,
                            EndSpanSpacingMax = 900,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 5,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipScrew50)
                        },
                        PropertySetArgs.SystemSpecifiedValue                        
                    );
                    item.PurlinSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimDek] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipScrew50)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                #endregion // Girts and Purlins

                #region Footings

                // PROPERTY: MainBuildingFootingPiersSchedule
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            FootingDepth = 750,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 12000),
                            FootingDepth = 900,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            FootingDepth = 1100,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            FootingDepth = 900,
                            FootingDiameter = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            FootingDepth = 1100,
                            FootingDiameter = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: MainBuildingFootingMassSlabSchedule
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            FootingDepth = 500,
                            FootingLength = 500,
                            FootingWidth = 500,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 12000),
                            FootingDepth = 500,
                            FootingLength = 500,
                            FootingWidth = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            FootingDepth = 600,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            FootingDepth = 650,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            FootingDepth = 750,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                #endregion // Footings

                #endregion // Wind Code Data


                    // SAVE Wind Code
                item.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });
            }

            private static void CreateBaseDataV2_S2(CMFEnvironment environment)
            {
                WindCodeSettings item;

                item = new WindCodeSettings(environment)
                {
                    Id = ENTITYID_S2,
                    InitialState = ObjectInitState.New,
                };

                // Apply default properties
                CreateBaseDataV2_ApplySharedDefaults(environment, item);


                #region Wind Code Data

                // PROPERTY: Building Constraints
                    item.MainBuildingSpanConstraints = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 10000.0);
                    item.MainBuildingHeightConstraints = new NumericRange(ComparisonOperator.GTE, 1000.0, ComparisonOperator.LTE, 6000.0);
                    item.MainBuildingLengthConstraints = new NumericRange(ComparisonOperator.GTE, 1000.0, ComparisonOperator.LTE, 100000.0);

                // PROPERTY: Roof Pitches Available
                    item.RoofPitchesAvailable.Clear(PropertySetArgs.SystemSpecifiedValue);
                    item.RoofPitchesAvailable.AppendValue(20.0, PropertySetArgs.SystemSpecifiedValue);
                    item.RoofPitchesAvailable.AppendValue(25.0, PropertySetArgs.SystemSpecifiedValue);
                    item.RoofPitchesAvailable.AppendValue(30.0, PropertySetArgs.SystemSpecifiedValue);

                // PROPERTY: Column and Rafter Source
                    item.MainBuildingRafterScheduleSource = WindCodeMainBuildingRafterScheduleSource.FromColumnRafterSchedule;

                // PROPERTY: Column and Rafter Schedule
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_SC30024],
                        }, 
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingColumnRafterSchedule.AppendValue(
                        new BuildingColumnAndRafterSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 10000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_SC35030],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Apex Tie Schedule
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 7600),
                            HeightCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        }, 
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingApexTieSchedule.AppendValue(
                        new BuildingApexTieSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Knee Brace Schedule
                    item.MainBuildingKneeBraceSchedule.AppendValue(
                        new BuildingKneeBraceSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.NONE, 0),
                            Part = environment.Entities[ZSectionSteel.EntityType.ENTITYID_Z25019],
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Raking Beam Schedule
                    item.MainBuildingRakingBeamSchedule.AppendValue(
                        new BuildingRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.NONE, 7600),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25024],      // Changed from SC25024
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Bay Size Schedule
                    item.MainBuildingBaySizeMaxSchedule.AppendValue(
                        new BuildingBaySizeMaxSchedule(environment) 
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.NONE, 0),
                            Value = 3500.0,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Main Building Girt Purlin Lateral Bracing Schedule
                    item.MainBuildingGirtPurlinLateralBracingSchedule.AppendValue(
                        new BuildingPurlinAndGirtLateralBracingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            LateralBracingRatio = 1
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                #region Girts and Purlins

                // PROPERTY: Girt Material
                    item.GirtMaterial = environment.Entities[TopHatSteel.EntityType.ENTITYID_TH64100] as LinearMetal;

                // PROPERTY: Girt Spacing Maximum
                    // IGNORE

                // PROPERTY: Girt Spacing Schedule
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_CustomOrb] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 5,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue                        
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_MultiClad] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimDek] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.GirtSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimWall] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: Purlin Material
                    item.PurlinMaterial = environment.Entities[TopHatSteel.EntityType.ENTITYID_TH64100] as LinearMetal;


                // PROPERTY: Purlin Spacing Schedule
                    item.PurlinSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_CustomOrb] as SheetMetal,
                            EndSpanSpacingMax = 900,
                            EndSpanSpacingPreferred = 900,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 5,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipScrew50)
                        },
                        PropertySetArgs.SystemSpecifiedValue                        
                    );
                    item.PurlinSpacingSchedule.AppendValue(
                        new SheetMetalEngineeringProfile(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.Entities[SheetMetal.EntityType.ENTITYID_TrimDek] as SheetMetal,
                            EndSpanSpacingMax = 1000,
                            EndSpanSpacingPreferred = 1000,
                            IntermediateSpanSpacingMax = 1000,
                            IntermediateSpanSpacingPreferred = 1000,
                            OverhangMax = 200,
                            OverhangPreferred = 200,

                            ScrewsPerRow = 4,
                            ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipScrew50)
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                #endregion // Girts and Purlins

                #region Footings

                // PROPERTY: MainBuildingFootingPiersSchedule
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            FootingDepth = 750,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 12000),
                            FootingDepth = 900,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            FootingDepth = 1100,
                            FootingDiameter = 450,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            FootingDepth = 900,
                            FootingDiameter = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingPiersSchedule.AppendValue(
                        new BuildingBoredPierFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            FootingDepth = 1100,
                            FootingDiameter = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );


                // PROPERTY: MainBuildingFootingMassSlabSchedule
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 7600),
                            FootingDepth = 500,
                            FootingLength = 500,
                            FootingWidth = 500,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 7600, ComparisonOperator.LTE, 12000),
                            FootingDepth = 500,
                            FootingLength = 500,
                            FootingWidth = 600,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 12000, ComparisonOperator.LTE, 15000),
                            FootingDepth = 600,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 15000, ComparisonOperator.LTE, 18000),
                            FootingDepth = 650,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.MainBuildingFootingMassSlabSchedule.AppendValue(
                        new BuildingMassFootingSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 18000, ComparisonOperator.NONE, 0),
                            FootingDepth = 750,
                            FootingLength = 600,
                            FootingWidth = 700,
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                #endregion // Footings

                #endregion // Wind Code Data

                // SAVE Wind Code
                item.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });
            }


            #endregion // Schema V2 Base Data Initialisation



            #region Schema V4 Base Data Initialisation


            protected void CreateBaseDataV4_ApplySettings_AwningFootings_N2N3(CMFEnvironment environment, WindCodeSettings item)
            {
                // PROPERTY: AwningFootingNoSlabSchedule
                item.AwningFootingNoSlabSchedule.DeleteValues();
                item.AwningFootingNoSlabSchedule.AppendValue(
                    new AwningFootingSchedule(environment)
                    {
                        InitialState = ObjectInitState.New,
                        SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 3000),
                        FootingDiameter = 450,
                        FootingDepth = 400
                    },
                    PropertySetArgs.SystemSpecifiedValue
                );
                item.AwningFootingNoSlabSchedule.AppendValue(
                    new AwningFootingSchedule(environment)
                    {
                        InitialState = ObjectInitState.New,
                        SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 6000),
                        FootingDiameter = 450,
                        FootingDepth = 650
                    },
                    PropertySetArgs.SystemSpecifiedValue
                );
                item.AwningFootingNoSlabSchedule.AppendValue(
                    new AwningFootingSchedule(environment)
                    {
                        InitialState = ObjectInitState.New,
                        SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.NONE, 0),
                        FootingDiameter = 450,
                        FootingDepth = 900
                    },
                    PropertySetArgs.SystemSpecifiedValue
                );



                // PROPERTY: AwningFootingSlabSchedule
                // NOTE: 2017 Engineering no longer contains footing sizes for awnings with slabs, but 
                //            contains two schedules of footings for use without slab: rectangular 
                //            "mass footings" and cylindrical "bored piers". Both seem to specify 
                //            approximately the same volume of concrete, so for now we will ignore 
                //            the AwningFootingSlabSchedule
                //item.AwningFootingSlabSchedule.DeleteValues();
                //item.Save();
                //item.AwningFootingSlabSchedule.AppendValue(
                //    new AwningFootingSchedule(environment)
                //    {
                //        InitialState = ObjectInitState.New,
                //        SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 3000),
                //        FootingDiameter = 400,
                //        FootingDepth = 400,
                //    },
                //    PropertySetArgs.SystemSpecifiedValue
                //);
                //item.AwningFootingSlabSchedule.AppendValue(
                //    new AwningFootingSchedule(environment)
                //    {
                //        InitialState = ObjectInitState.New,
                //        SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 6000),
                //        FootingDiameter = 500,
                //        FootingDepth = 500
                //    },
                //    PropertySetArgs.SystemSpecifiedValue
                //);
                //item.AwningFootingSlabSchedule.AppendValue(
                //    new AwningFootingSchedule(environment)
                //    {
                //        InitialState = ObjectInitState.New,
                //        SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.NONE, 0),
                //        FootingDiameter = 600,
                //        FootingDepth = 600
                //    },
                //    PropertySetArgs.SystemSpecifiedValue
                //);
            }


            protected void CreateBaseDataV4_ApplySettings_AwningFootings_N4C1C2(CMFEnvironment environment, WindCodeSettings item)
            {
                // PROPERTY: AwningFootingNoSlabSchedule
                item.AwningFootingNoSlabSchedule.DeleteValues();
                item.AwningFootingNoSlabSchedule.AppendValue(
                    new AwningFootingSchedule(environment)
                    {
                        InitialState = ObjectInitState.New,
                        SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 3000),
                        FootingDiameter = 450,
                        FootingDepth = 600
                    },
                    PropertySetArgs.SystemSpecifiedValue
                );
                item.AwningFootingNoSlabSchedule.AppendValue(
                    new AwningFootingSchedule(environment)
                    {
                        InitialState = ObjectInitState.New,
                        SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 6000),
                        FootingDiameter = 450,
                        FootingDepth = 850
                    },
                    PropertySetArgs.SystemSpecifiedValue
                );
                item.AwningFootingNoSlabSchedule.AppendValue(
                    new AwningFootingSchedule(environment)
                    {
                        InitialState = ObjectInitState.New,
                        SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.NONE, 0),
                        FootingDiameter = 450,
                        FootingDepth = 1100
                    },
                    PropertySetArgs.SystemSpecifiedValue
                );



                // PROPERTY: AwningFootingSlabSchedule
                // NOTE: 2017 Engineering no longer contains footing sizes for awnings with slabs, but 
                //            contains two schedules of footings for use without slab: rectangular 
                //            "mass footings" and cylindrical "bored piers". Both seem to specify 
                //            approximately the same volume of concrete, so for now we will ignore 
                //            the AwningFootingSlabSchedule
                //item.AwningFootingSlabSchedule.DeleteValues();
                //item.Save();
                    //item.AwningFootingSlabSchedule.AppendValue(
                    //    new AwningFootingSchedule(environment)
                    //    {
                    //        InitialState = ObjectInitState.New,
                    //        SpanCondition = new NumericRange(ComparisonOperator.GT, 0, ComparisonOperator.LTE, 1500),
                    //        FootingDiameter = 450,
                    //        FootingDepth = 600
                    //    },
                    //    PropertySetArgs.SystemSpecifiedValue
                    //);
                    //item.AwningFootingSlabSchedule.AppendValue(
                    //    new AwningFootingSchedule(environment)
                    //    {
                    //        InitialState = ObjectInitState.New,
                    //        SpanCondition = new NumericRange(ComparisonOperator.GT, 1500, ComparisonOperator.LTE, 3000),
                    //        FootingDiameter = 500,
                    //        FootingDepth = 600
                    //    },
                    //    PropertySetArgs.SystemSpecifiedValue
                    //);
                    //item.AwningFootingSlabSchedule.AppendValue(
                    //    new AwningFootingSchedule(environment)
                    //    {
                    //        InitialState = ObjectInitState.New,
                    //        SpanCondition = new NumericRange(ComparisonOperator.GT, 3000, ComparisonOperator.LTE, 4500),
                    //        FootingDiameter = 500,
                    //        FootingDepth = 700
                    //    },
                    //    PropertySetArgs.SystemSpecifiedValue
                    //);
                    //item.AwningFootingSlabSchedule.AppendValue(
                    //    new AwningFootingSchedule(environment)
                    //    {
                    //        InitialState = ObjectInitState.New,
                    //        SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.LTE, 6000),
                    //        FootingDiameter = 500,
                    //        FootingDepth = 750
                    //    },
                    //    PropertySetArgs.SystemSpecifiedValue
                    //);
            }



            protected void CreateBaseDataV4_ApplySettings_N2(CMFEnvironment environment, WindCodeSettings item)
            {
                // PROPERTY: Awning Raking Beam Schedule
                    // New Property
                    item.AwningRakingBeamSchedule.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 6000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningRakingBeamSchedule.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20024]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: AwningFootingNoSlabSchedule + AwningFootingSlabSchedule
                CreateBaseDataV4_ApplySettings_AwningFootings_N2N3(environment, item);
                
                // PROPERTY: Awning Maximum Span
                    item.AwningMaxSpan = 9000.0;
            }



            protected void CreateBaseDataV4_ApplySettings_N3(CMFEnvironment environment, WindCodeSettings item)
            {
                // PROPERTY: Awning Raking Beam Schedule
                    // New Property
                    item.AwningRakingBeamSchedule.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 6000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C15024]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningRakingBeamSchedule.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20024]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: AwningFootingNoSlabSchedule + AwningFootingSlabSchedule
                CreateBaseDataV4_ApplySettings_AwningFootings_N2N3(environment, item);

                // PROPERTY: Maximum Span
                item.AwningMaxSpan = 9000.0;
            }
            protected void CreateBaseDataV4_ApplySettings_N4(CMFEnvironment environment, WindCodeSettings item)
            {
                // PROPERTY: Awning Raking Beam Schedule
                    // New Property
                    item.AwningRakingBeamSchedule.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 6000),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningRakingBeamSchedule.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 6000, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25024]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: AwningFootingNoSlabSchedule + AwningFootingSlabSchedule
                    CreateBaseDataV4_ApplySettings_AwningFootings_N4C1C2(environment, item);

                // PROPERTY: Awning Maximum Span
                item.AwningMaxSpan = 9000.0;
            }

            protected void CreateBaseDataV4_ApplySettings_C1(CMFEnvironment environment, WindCodeSettings item)
            {
                // PROPERTY: Awning Raking Beam Schedule
                    // New Property
                    item.AwningRakingBeamSchedule.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 4500),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20024]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningRakingBeamSchedule.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25019]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Awning Maximum Span
                    item.AwningMaxSpan = 9000.0;
            }

            protected void CreateBaseDataV4_ApplySettings_C2(CMFEnvironment environment, WindCodeSettings item)
            {
                // PROPERTY: Awning Raking Beam Schedule
                    // New Property
                    item.AwningRakingBeamSchedule.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 4500),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C20024]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );
                    item.AwningRakingBeamSchedule.AppendValue(
                        new AwningRakingBeamSchedule(environment)
                        {
                            InitialState = ObjectInitState.New,
                            SpanCondition = new NumericRange(ComparisonOperator.GT, 4500, ComparisonOperator.NONE, 0),
                            BaySizeCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LTE, 8000),
                            Part = environment.Entities[CSectionSteel.EntityType.ENTITYID_C25024]
                        },
                        PropertySetArgs.SystemSpecifiedValue
                    );

                // PROPERTY: Awning Maximum Span
                    item.AwningMaxSpan = 9000.0;
            }

            protected void CreateBaseDataV4_ApplySettings_S1(CMFEnvironment environment, WindCodeSettings item)
            {
                // PROPERTY: Awning Maximum Span
                item.AwningMaxSpan = 0.0;       // Disable Awnings
            }
            protected void CreateBaseDataV4_ApplySettings_S2(CMFEnvironment environment, WindCodeSettings item)
            {
                // PROPERTY: Awning Maximum Span
                item.AwningMaxSpan = 0.0;       // Disable Awnings
            }

            protected void CreateBaseDataV4_ApplySettings_Common(CMFEnvironment environment, WindCodeSettings item)
            {
                item.AwningPurlinsMaxSpacing = 1000.0;
            }

            #endregion


            #endregion

        }

        #endregion // Entity Type Definition

    }
}
