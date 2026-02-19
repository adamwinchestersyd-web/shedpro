using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel
{
    public sealed class EndWallSpan : WallSpan
    {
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
        public EndWallSpan(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors



        #region WallSpan Implementation

        public override string TitlePrefix
        {
            get { return "End Wall"; }
        }

        public override ModelAxis Axis 
        { 
            get { return ModelAxis.Z; } 
        }


        #region DISCARDS

        protected override void RefreshSupports_ReconcileIntermediateMullions_BetweenFixedSupports(IWallSupport fixedSupport1, IWallSupport fixedSupport2, ModelVerticalRect[] fixedOpeningsBounds, List<Mullion> intermediateMullions, ref int intermediateMullionCount)
        {
            //double mullionBreadth = Building.MullionProfileBreadth;
            //double maxSpacing = Building.WindCodeMaxWidthBetweenSupports;

            //// For end walls across the full width of the shed, add an extra mullion "early" (at 11,000 width rather than 12,000).
            //var column1 = fixedSupport1 as Column;
            //var column2 = fixedSupport2 as Column;
            //if (column1 != null && column2 != null && column1.SupportPosition != column2.SupportPosition)
            //{
            //    // We have an end wall between the two ends of a portal frame
            //    if (this.Building != null && this.Building.Width >= 11000.0 && this.Building.Width <= 12000.0)
            //    {
            //        maxSpacing = Building.Width/4.0;
            //    }
            //}



            //PortalFrame portalFrame = PortalFrame.FindPortalFrameUsingGridlineX(this.AxisGridline);

            //// STEP 1: Get coordinates of fixed support pair
            //    double rearCoord = fixedSupport1.GetAxisCoordinate(this.Axis);
            //    double frontCoord = fixedSupport2.GetAxisCoordinate(this.Axis);

            //// STEP 2: Determine the number of intermediate supports required
            //    double gap = frontCoord - rearCoord;
            //    var numRequired = (int)Math.Truncate(gap / maxSpacing);
            //    if ((gap % maxSpacing).IsEqualToModelDimension(0.0) && numRequired > 0)
            //        numRequired -= 1;

            //    if (numRequired == 0) return;

            //// STEP 3: Distribute intermediate mullions along gap - avoiding openings where necessary
            //    var spacing = gap / (numRequired + 1);
            //    double prevCoord = rearCoord;
            //    double coord = rearCoord + spacing;

            //    // Bottom height threshhold determines the maximum bottom height that will require a 
            //    // mullion. Currently hard-coded at 2/3rds shed height.
            //        double bottomHeightThreshhold = (this.Building.Height * 2/3);

            //// STEP 4: Add (or relocate current) intermediate mullion(s) between fixed supports
            //    while (coord < frontCoord)
            //    {
            //        bool mullionWillFit = false;

            //        // 4a) TEMP CODE: Check that we should be adding a mullion
            //        // Note: A better approach would be to filter out non-applicable horizontal 
            //        // ranges before entering this method, by only attempting to place mullions
            //            var walls = this.GetWallsAt(coord, WallBoundsType.Sheeting);
            //            foreach (var wall in walls)
            //            {
            //                if (wall.BottomHeightCoordinate < bottomHeightThreshhold)
            //                {
            //                    mullionWillFit = true;
            //                    break;
            //                }
            //            }

            //        // 4b) Check that mullion will not interfere with openings in the wall. 
            //        //     Adjust the position if possible to avoid openings.
            //            if (mullionWillFit)
            //            {
            //                foreach (var opening in fixedOpeningsBounds)
            //                {
            //                    double coordFront = coord + (mullionBreadth / 2.0);
            //                    double coordRear = coord - (mullionBreadth / 2.0);

            //                    if (!coordFront.IsBetween(opening.HMin, opening.HMax) && !coordRear.IsBetween(opening.HMin, opening.HMax))
            //                    {
            //                        // Coordinate OK
            //                        continue;
            //                    }

            //                    if (((opening.HMax + (mullionBreadth / 2.0)) - prevCoord) <= maxSpacing)
            //                    {
            //                        // Coordinate can be safely moved to "far" side of opening
            //                        coord = opening.HMax + (mullionBreadth / 2.0);
            //                        continue;
            //                    }

            //                    if ((opening.HMin - (mullionBreadth / 2.0)) > (prevCoord + (mullionBreadth / 2.0)))
            //                    {
            //                        // Coordinate can be placed on "near" side of opening
            //                        coord = opening.HMin - (mullionBreadth / 2.0);
            //                        continue;
            //                    }

            //                    // It is not possible to place an intermediate mullion where it is needed. Skip 
            //                    // and allow it to be flagged as a validation error
            //                    mullionWillFit = false;
            //                    break;
            //                }                        
            //            }

            //        // 4c) Create or move an existing mullion to the specified coordinate
            //            if (mullionWillFit)
            //            {
            //                ReconcileIntermediateMullion(intermediateMullions, ref intermediateMullionCount, portalFrame, coord);
            //            }

            //        // Move to next increment
            //        prevCoord = coord;
            //        coord += spacing;
            //    }
        }


        #endregion // DISCARDS


        #endregion // WallSpan Implementation



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public const string CMF_CLASSNAME = "EndWallSpan";

            public static readonly Guid CMF_CLASSID = new Guid("262EF858-81D2-40FC-BC4E-D22064DFDDB7");

            #endregion


            public EntityType(CMFSystem system)
                : base(system)
            {
            }



			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new EndWallSpan(environment, args);
			}

			protected override string DoGetDefaultClassName()
			{
				return CMF_CLASSNAME;
			}


			#region Entity Storage Initialisation

			protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//new Property(environment)
					//{
					//    Id = PROPID_MyFloatProperty,
					//    Domain = environment.Root,
					//    Name = PROPNAME_MyFloatProperty,
					//    InitialState = ObjectInitState.New,

					//    Type = SimplePropertyType.Instance,
					//    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
					//    StorageType = PropertyStorageType.CMFStorage,
					//}.Save();

					//new Property(environment)
					//{
					//    Id = PROPID_MyEntityProperty,
					//    Domain = environment.Root,
					//    Name = PROPNAME_MyEntityProperty,
					//    InitialState = ObjectInitState.New,

					//    Type = OrderedChildEntityPropertyType.Instance,
					//    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityLink,
					//    StorageType = PropertyStorageType.CMFStorage,
					//}.Save();

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//new Resolv.CMF.Schema.Schema(environment)
					//{
					//    Id = CMF_SchemaId,
					//    Domain = environment.Root,
					//    Name = CMF_SchemaName,
					//    InitialState = ObjectInitState.New,

					//    Title = "xxx_Title_xxx",
					//    Description = "",

					//    PropertiesList = new[] 
					//                    {
					//                        environment.Properties[PROPID_MyFloatProperty],
					//                        environment.Properties[PROPID_MyEntityProperty],
					//                    }
					//}.Save();

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//new Class(environment)
					//{
					//    Id = CMF_ClassId,
					//    Domain = environment.Root,
					//    Name = CMF_ClassName,
					//    InitialState = ObjectInitState.New,

					//    BaseId = Entity.EntityType.CMF_CLASSID,

					//    Title = schema.Title,
					//    Description = schema.Description,
					//    EntityTypeClass = typeof(MyEntity.EntityType),

					//    SchemataList = new[]
					//                    {
					//                        environment.Schemata[CMF_SchemaId],
					//                    }
					//}.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//PropertySettings.SetDefaultPropertySettings(
					//    PROPID_MyFloatProperty,
					//    new SimplePropertySettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        Title = "xxx_Title_xxx",
					//        Description = "xxx_Description_xxx",
					//        IsUserVisible = true,
					//        IsUserEditable = true,
					//        IsReadOnly = false,
					//        IsGroupSettable = true,
					//        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
					//        //DefaultValue = null,
					//    }
					//);

					//PropertySettings.SetDefaultPropertySettings(
					//    PROPID_MyEntityProperty,
					//    new CollectionPropertySettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        Title = "xxx_Title_xxx",
					//        Description = "xxx_Description_xxx",
					//        IsUserVisible = true,
					//        IsUserEditable = true,
					//        IsReadOnly = false,
					//        IsGroupSettable = false,
					//        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
					//        MinimumItems = 1,
					//        MaximumItems = 10,
					//        //DefaultValue = null,
					//    }
					//);

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//ValueSettings.SetDefaultValueSettings(
					//    PROPID_MyEntityProperty,
					//    new NumericValueSettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 100000, "xxx_Label_OPTIONAL_xxx")
					//    }
					//);

					//ValueSettings.SetDefaultValueSettings(
					//    PROPID_MyEntityProperty,
					//    new EntityValueSettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        AllowedClassNamesList = new[]
					//                {
					//                    MyOtherEntity.EntityType.CMF_CLASSNAME
					//                }
					//    }
					//);

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			#endregion // Entity Storage Initialisation
        }

        #endregion
    }
}
