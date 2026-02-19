using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;

using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{

    #region Supporting Types

    public class GirtPositionCandidateCollection : PositionCandidateCollection<GirtPositionCandidate>
    {
        #region Constructors

        public GirtPositionCandidateCollection(Building building)
            : base(building)
        {
        }

        public GirtPositionCandidateCollection(Building building, int initialCapacity)
            : base(building, initialCapacity)
        {
        }

        #endregion // Constructors


        protected override GirtPositionCandidate DoNewIntermediatePosition(double positionCoordinate, ModelSpan positionRangeConstraint)
        {
            return new GirtPositionCandidate(this.Building)
                       {
                           PositionCoordinate = positionCoordinate,
                           PositionIsMovable = true,
                           PositionIsOptional = false,
                           PositionRangeConstraint = positionRangeConstraint
                       };
        }


        #region Public Methods

        public override ModelAxis PositionAxis
        {
            get { return ModelAxis.Y; }
            protected set
            {
                throw new NotSupportedException("GirtPositionCandidateCollection.PositionAxis is read only");
            }
        }

        public void RefreshPositionRangesAllowable(SheetMetalEngineeringProfile sheetMetalEngineering)
        {
            this.RefreshPositionRangesAllowable(
                maximumIntermediateSpacing:sheetMetalEngineering.IntermediateSpanSpacingMax, 
                minimumIntermediateSpacing: double.NaN,
                maximumEndSpacing:sheetMetalEngineering.EndSpanSpacingMax,
                minimumEndSpacing:double.NaN
            );
        }

        #endregion // Public Methods
    }

    public class GirtPositionCandidate : PositionCandidate
    {
        #region Constructors

        public GirtPositionCandidate(Building building)
            : base(building, ModelAxis.Y)
        {
            // Default candidate span values
            double halfGirtBreadth = building.GirtBreadth / 2.0;
            this.PositionSpanLowerPadding = halfGirtBreadth;
            this.PositionSpanUpperPadding = halfGirtBreadth;
        }

        #endregion // Constructors


        #region Instance Members

        ///// <summary>
        ///// This property is set where a GirtPositionCandidate is being used to model 
        ///// proposed girt locations in an individual wall. It specifies that the girt 
        ///// is linked to one of the default (building-wide) girt positions.
        ///// </summary>
        //public GirtPosition GirtPosition { get; set; }

        #endregion // Instance Members
    }

    #endregion // Supporting Types




    public sealed class GirtPosition : Entity
    {
        #region Static Members

        public static double GetCenterYCoordinate(SimplePropertyValue girtPositionYValue, WallSpan wallSpan)
        {
            double girtPositionY = Converters.ToDouble(girtPositionYValue.Value);
            return GetCenterYCoordinate(girtPositionY, wallSpan.GirtPositionsOffset);
        }

        public static double GetCenterYCoordinate(double girtPositionY, double girtPositionOffset)
        {
            return girtPositionY + girtPositionOffset;
        }

        #endregion // Static Members



        #region Instance Members

        private double _centerY;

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
        public GirtPosition(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        public ModelSpan GetYSpan(WallSpan wallSpan, double girtBreadth)
        {
            double y = this.GetCenterYCoordinate(wallSpan);
            double girtHalfBreadth = girtBreadth/2.0;
            return new ModelSpan(ModelAxis.Y, y-girtHalfBreadth, y+girtHalfBreadth );
        }

        public double GetBottomYCoordinate(WallSpan wallSpan, double girtBreadth)
        {
            return this.GetCenterYCoordinate(wallSpan) - (girtBreadth / 2.0);
        }
        public double GetTopYCoordinate(WallSpan wallSpan, double girtBreadth)
        {
            return this.GetCenterYCoordinate(wallSpan) + (girtBreadth / 2.0);
        }

        public double GetCenterYCoordinate(WallSpan wallSpan)
        {
            return GetCenterYCoordinate(
                girtPositionY:this.CenterYCoordinate, 
                girtPositionOffset: (wallSpan != null) ? wallSpan.GirtPositionsOffset : 0.0
            );
        }

        #region CMF Properties

        public double CenterYCoordinate
        {
            get { return _centerY; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Y, value, PropertySetArgs.UserSpecifiedValue); }
        }

        #endregion


        #region CMF Methods

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "CenterYCoordinate":
                    value = this.CenterYCoordinate;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "CenterYCoordinate":
                    this._centerY = Converters.ToDouble(value);
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        #endregion


        #endregion // Instance Members



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("F30BCB6B-00E4-49CE-9016-72D4EBF3810A");
            public static readonly Guid CMF_SCHEMAID = new Guid("B185A59F-5F50-4EF3-A66F-4A36B863B268");

            public const string CMF_CLASSNAME = "GirtPosition";

            public const string PROPNAME_Y = "GirtPosition.CenterYCoordinate";
            public static readonly Guid PROPID_Y = new Guid("E64B32A0-BDBF-4A00-A86B-A41A9DB59221");

            #endregion



            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }



			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new GirtPosition(environment, args);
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

            #endregion EntityType Implementation
        }

        #endregion // Entity Type Definition
    }
}
