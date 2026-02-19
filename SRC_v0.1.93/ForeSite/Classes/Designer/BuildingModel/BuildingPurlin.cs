using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{
    public sealed class BuildingPurlin : LinearRunComponent
    {
        #region Static Helper Methods

        /// <summary>
        /// Returns a vertical rectangle representing the 2d bounds of 
        /// the specified girt run within a proposed girt.
        /// </summary>
        /// <param name="building"> </param>
        /// <param name="girtY">Y coordinate of girt (i.e. centre coordinate)</param>
        /// <param name="axis">Axis of the horizontal coordinates along the girt (i.e. X axis for side wall girt, or Z axis for end wall girt)</param>
        /// <param name="run">A numeric range describing the Horizontal range of coordinates for the girt run (within the hypothetical girt)</param>
        /// <returns></returns>
        public static ModelVerticalRect GetRunBounds(Building building, double offset, ModelAxis axis, NumericRange run)
        {
            return new ModelVerticalRect(
                axis,
                run.LowerBoundValue,
                offset - building.PurlinBreadth / 2.0,
                run.UpperBoundValue - run.LowerBoundValue,
                building.GirtBreadth
            );
        }

        #endregion // Static Helper Methods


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
        public BuildingPurlin(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region LinearRunComponent Implementation

        public override ModelAxis RunsAxis
        {
            get { return ModelAxis.X; }
        }


        public override ModelAxis PositionAxis
        {
            get { return ModelAxis.Y | ModelAxis.Z; }
        }


        public double PositionMaxOffset
        {
            get { return ((this.PositionCenterOffset != null) ? this.PositionCenterOffset.Value : 0.0) + (this.MaterialBreadth / 2.0); }
        }

        public double PositionMinOffset
        {
            get { return ((this.PositionCenterOffset != null) ? this.PositionCenterOffset.Value : 0.0) - (this.MaterialBreadth / 2.0); }
        }


        public override double PositionMaxCoordinate
        {
            get { throw new NotSupportedException(); }
        }

        public override double PositionMinCoordinate
        {
            get { throw new NotSupportedException(); }
        }


        public override ModelAxis FaceAxis
        {
            get
            {
                throw new NotSupportedException();
            }
        }

        public override double FaceMinCoordinate
        {
            get
            {
                throw new NotSupportedException();
            }
        }

        public override double FaceMaxCoordinate
        {
            get
            {
                throw new NotSupportedException();
            }
        }

        #endregion // LinearRunComponent Implementation




        #region CMF Properties


        #endregion


        public override double MaterialBreadth
        {
            get
            {
                var material = this.Material as TopHatSteel;
                return (material != null)
                           ? material.ProfileBreadthBase
                           : 0.0;
            }
        }


        public override Part Material
        {
            get
            {
                var result = base.Material;
                if (result != null)
                    return result;

                return (this.Building != null)
                    ? this.Building.GirtMaterial
                    : null;
            }
        }


        #region Derived Properties

        /// <summary>
        /// Gets the Y coordinate at the centre of the Girt.
        /// </summary>
        public override double PositionCenterCoordinate
        {
            get
            {
                throw new NotSupportedException();
            }
        }

        #endregion



        #region Helper methods

        /*protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Refresh name when parent changes
            if ((e.Entity == this) && (String.Compare(e.Property.Name, Component.PROP_Parent, true) == 0))
                RefreshName();

            // STEP 2: Call base method to raise events
            base.OnEntityPropertyChanged(e);
        }

        /// <summary>
        /// Updates the name property, based on the current index value
        /// </summary>
        public override void RefreshName()
        {
            SetSimplePropertyValue(Entity.EntityType.PROPNAME_Name, GetNameForIndex(Parent, _index), PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
        }

        public static string GetNameForIndex(Component parent, int index)
        {
            // STEP 1: Generate a name
            string name = "NEW";

            if (parent != null)
                name = parent.Name;

            name += "_Girt";
            name += index.ToString();

            return name;
        }*/

        #endregion



        #region ViewModel Generation

        public override void AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController)
        {
            // Do Nothing
        }


        //private ModelPlane[] GetModelPlanesForRun(NumericRange run, WallSpan parent, DrawingLayer layer, DrawingController drawingController, Component planeComponent = null)
        //{
        //    //// Framing Steel Properties
        //    double girtProfileDepth = Building.GirtDepth;

        //    // Origin Point
        //    var origin = new ModelPoint(0.0, this.PositionCenterCoordinate, 0.0);

        //    bool isMirrored = false;

        //    if (parent.Axis == ModelAxis.X)
        //    {
        //        double dir = (parent.WallFaceDirection == ModelAxisDirection.Front) ? -1 : 1;

        //        origin.X = run.LowerBoundValue;
        //        origin.Z = parent.OuterCoordinate + ((girtProfileDepth / 2 - 1) * dir);

        //        isMirrored = (parent.WallFaceDirection == ModelAxisDirection.Rear);
        //    }
        //    else if (parent.Axis == ModelAxis.Z)
        //    {
        //        double dir = (parent.WallFaceDirection == ModelAxisDirection.Right) ? -1 : 1;

        //        origin.Z = run.LowerBoundValue;
        //        origin.X = parent.OuterCoordinate + ((girtProfileDepth / 2 - 1) * dir);

        //        isMirrored = (parent.WallFaceDirection == ModelAxisDirection.Right);
        //    }

        //    double length = run.UpperBoundValue - run.LowerBoundValue;

        //    ModelPlane[] girtPlanes = ModelShapes.BuildTopHatSection(planeComponent, layer, origin, length, this.Building.GirtMaterial, Colors.LightGray);

        //    if (isMirrored)
        //        ModelPlane.Rotate(girtPlanes, origin, 180, 0, 0);

        //    if (parent.Axis == ModelAxis.X)
        //        ModelPlane.Rotate(girtPlanes, origin, 0, 270, 0);

        //    return girtPlanes;
        //}

        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            // Do nothing
        }

        #endregion



        #region Dimensioning Methods

        public override string[] GetAvailableDimensionNames()
        {
            throw new NotImplementedException();
        }


        internal const string C_DIMENSIONNAME_OffsetToPreviousPurlin = "OffsetToPreviousPurlin";
        internal const string C_DIMENSIONNAME_OffsetToRoofOrigin = "OffsetToRoofOrigin";
        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            switch (name)
            {
                //case C_DIMENSIONNAME_OffsetToPreviousPurlin:
                //    {
                //        if (this.Index == 0)
                //        {
                //            return this.GetDimensionInstance(C_DIMENSIONNAME_OffsetToRoofOrigin, controller);
                //        }

                //        GetDimensionInstance_ValidateState(name, controller);

                //        var previousGirt = this.ParentWallSpan.Girts.GetValueAs<Girt>(this.Index - 1);

                //        var dim = new Dimension(previousGirt.PositionMaxCoordinate, this.PositionMinCoordinate, ModelAxis.Y, name, this)
                //        {
                //            LengthMaximum = this.ParentWallSpan.GetBoundingCoordinate(ModelAxisDirection.Top, ComponentBoundsType.OverallBounds) - this.MaterialBreadth - previousGirt.PositionMaxCoordinate,
                //            LengthMinimum = 0,
                //            SizingMode = DimensionSizingMode.FullyFlexible
                //        };
                //        return dim;
                //    }


                //case C_DIMENSIONNAME_OffsetToRoofOrigin:
                //    {
                //        GetDimensionInstance_ValidateState(name, controller);

                //        double y = this.ParentWallSpan.GetBoundingCoordinate(ModelAxisDirection.Bottom, ComponentBoundsType.OverallBounds);
                //        var dim = new Dimension(y, this.PositionMinCoordinate, ModelAxis.Y, name, this)
                //        {
                //            LengthMaximum = this.ParentWallSpan.GetBoundingCoordinate(ModelAxisDirection.Top, ComponentBoundsType.OverallBounds) - y - this.MaterialBreadth,
                //            LengthMinimum = 0,
                //            SizingMode = DimensionSizingMode.FullyFlexible
                //        };
                //        return dim;
                //    }

                default:
                    return base.GetDimensionInstance(name, controller);
            }
        }

        //private void GetDimensionInstance_ValidateState(string name, DrawingController controller)
        //{
        //    if (this.ParentWallSpan == null)
        //        throw new InvalidOperationException("Cannot get {0} dimension instance for Girt that is not joined to a Wall Section");
        //}

        public override string[] GetLinkedDimensionIds(string name)
        {
            return base.GetLinkedDimensionIds(name);
        }

        /*public override PropertySetResult SetDimensionLength(string name, double length, PropertySetArgs propertySetArgs)
        {
            throw new NotImplementedException();
        }*/

        public override void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e)
        {
            // TODO: Implement This
        }

        #endregion



        #region Validation

        public override void Validate(Validator Validator, ValidationMessageCollection Messages)
        {
            // TODO: Implement this
            //Validator.ValidateGirt(this, Messages);
        }

        #endregion


        #region CMF Methods

        //protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        //{
        //    // STEP 1: Delegate to base functionality and ABORT if unsuccessful
        //        var result = base.DoInitializeNew(args);
        //        if (!result.IsSuccess())
        //            return result;

        //    // STEP 2: Perform class-specific initialisation
        //        //this.Runs = new OrderedCollectionPropertyValue(this, this.GetProperty(EntityType.PROPNAME_Runs));

        //    // RETURN: Union of base result and this result
        //    return result | OperationResult.DataChanged;
        //}

        #endregion



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("01BEAE07-BC9F-4298-98C0-E69CF3D389B2");
            public static readonly Guid CMF_SCHEMAID = new Guid("EF643BD6-5320-4E33-B68F-F98F7254E393");

            public const string CMF_CLASSNAME = "BuildingPurlin"; //"DimensionedComponent.Girt"

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }





            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingPurlin(environment, args);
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
