using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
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
using Resolv.Extensions.System.NumberSystems;


namespace ForeSite.Designer.BuildingModel
{
    public sealed class WallSheet : LinearRunComponent
    {
        #region Static Helper Methods

        ///// <summary>
        ///// Returns a vertical rectangle representing the 2d bounds of 
        ///// the specified girt run within a proposed girt.
        ///// </summary>
        ///// <param name="building"> </param>
        ///// <param name="girtY">Y coordinate of girt (i.e. centre coordinate)</param>
        ///// <param name="axis">Axis of the horizontal coordinates along the girt (i.e. X axis for side wall girt, or Z axis for end wall girt)</param>
        ///// <param name="run">A numeric range describing the Horizontal range of coordinates for the girt run (within the hypothetical girt)</param>
        ///// <returns></returns>
        //public static ModelVerticalRect GetRunBounds(Building building, double centerCoordinate, ModelAxis axis, NumericRange run)
        //{
        //    return new ModelVerticalRect(axis, run.LowerBoundValue, girtY, run.UpperBoundValue - run.LowerBoundValue, building.GirtBreadth);
        //}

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
        public WallSheet(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors



        public override Part Material
        {
            get
            {
                var result = base.Material;
                if (result != null)
                    return result;

                return (this.Building != null)
                    ? this.Building.WallSheetingProfile
                    : null;
            }
        }


        public override double MaterialBreadth
        {
            get
            {
                var sheetingMaterial = this.Material as SheetMetal;
                return (sheetingMaterial != null) 
                    ? sheetingMaterial.SheetWidth 
                    : 0.0;
            }
        }

        /// <summary>
        /// Gets the sheeting runs as model vertical rectangles
        /// </summary>
        public ModelVerticalRect[] RunsRectangles
        {
            get
            {
                var runs = this.Runs.ToArray<NumericRange>();
                var result = new ModelVerticalRect[runs.Length];

                for (int i = 0; i < runs.Length; i++ )
                {
                    result[i] = this.GetBounds(runs[i]);
                }

                return result;
            }
        }


        #region LinearRunComponent Implementation

        public override ModelAxis RunsAxis
        {
            get { return ModelAxis.Y; }
        }


        public override ModelAxis PositionAxis
        {
            get
            {
                var parentWallSpan = this.ParentWallSpan;
                return (parentWallSpan != null)
                           ? parentWallSpan.Axis
                           : ModelAxis.NONE;
            }
        }

        public override double PositionMaxCoordinate
        {
            get { return this.PositionCenterCoordinate + (this.MaterialBreadth / 2.0); }
        }

        public override double PositionMinCoordinate
        {
            get { return this.PositionCenterCoordinate - (this.MaterialBreadth / 2.0); }
        }


        public override ModelAxis FaceAxis
        {
            get 
            {
                var parentWallSpan = this.ParentWallSpan;
                return (parentWallSpan != null)
                           ? parentWallSpan.WallFaceDirection.GetAxis()
                           : ModelAxis.NONE;
            }
        }

        public override double FaceMinCoordinate
        {
            get
            {
                var parentWallSpan = this.ParentWallSpan;
                return (parentWallSpan != null)
                    ? (parentWallSpan.WallFaceDirection.GetAxisIncrement() == ModelAxisIncrement.Down) ? parentWallSpan.SheetingOuterCoordinate : parentWallSpan.OuterCoordinate 
                    : double.NaN;
            }
        }

        public override double FaceMaxCoordinate
        {
            get
            {
                var parentWallSpan = this.ParentWallSpan;
                return (parentWallSpan != null)
                    ? (parentWallSpan.WallFaceDirection.GetAxisIncrement() == ModelAxisIncrement.Up) ? parentWallSpan.SheetingOuterCoordinate : parentWallSpan.OuterCoordinate 
                    : double.NaN;                
            }
        }

        #endregion // LinearRunComponent Implementation



        #region Derived Properties

        public WallSpan ParentWallSpan
        {
            get
            {
                var result = this.Parent as WallSpan;
                if ((result == null) && (this.Parent != null))
                    throw new Exception("Cannot get parent wall span. Wall Girt not initialised correctly. Girt parent is a component other than a Wall Span!");

                return result;
            }
        }


        /// <summary>
        /// Returns a vertical rectangle representing the 2d bounds of 
        /// this component
        /// </summary>
        /// <param name="run"></param>
        /// <returns></returns>
        public ModelVerticalRect GetBounds(NumericRange run)
        {
            if ((this.Building == null) || (this.ParentWallSpan == null))
                throw new InvalidOperationException("Cannot get girt run bounds until girt is joined to building");

            return new ModelVerticalRect(this.PositionAxis, this.PositionMinCoordinate, run.LowerBoundValue, this.PositionMaxCoordinate - this.PositionMinCoordinate, run.UpperBoundValue - run.LowerBoundValue);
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
            // Do nothing
        }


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

        public override DimensionBase GetDimensionInstance(string Name, DrawingController controller)
        {
            throw new NotImplementedException();
        }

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
            // Nothing to do
        }

        #endregion




        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("7E335239-5B3E-4E1E-9CE1-EA579E935BAE");

            public const string CMF_CLASSNAME = "WallSheet"; //"DimensionedComponent.Girt"

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }





            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new WallSheet(environment, args);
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
                // STEP 1: Get references to dependencies
                    //var firstSchema = environment.Schemata[CMF_SCHEMAID_First];
                    //var secondSchema = environment.Schemata[CMF_SCHEMAID_Second];

                // STEP 2: Create new objects
                new Class(environment)
                {
                    Id = CMF_CLASSID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    BaseId = LinearRunComponent.EntityType.CMF_CLASSID,

                    Title = "Wall Sheet",
                    Description = "Individual run of wall sheeting, with breaks for any wall openings found.",
                    EntityTypeClass = typeof(LinearRunComponent.EntityType),

                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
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
