using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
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
    public sealed class Gutter : LinearRunComponent
    {
        #region Static Helper Methods

        #endregion // Static Helper Methods

        #region Constant Declarations

        // Specifies area of catchment that requires one downpipe (i.e. 1 downpipe per Xm2 of catchment). Expressed in square millimetres
        internal const double C_DOWNPIPE_CATCHMENT_FREQUENCY = 45.0 * 1000.0 * 1000.0;
        internal const double C_GUTTER_OVERLAP_MM = 50.0;
        internal const double C_GUTTER_TOLERANCE_MM = 100.0;

        #endregion // Constant Declarations

        #region Field Declarations

        private LinearRunComponent _gutterSections;
        private double _gutterLength;
        private ModelPoint _gutterOrigin;

        #endregion // Field Declarations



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
        public Gutter(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region Gutter-Specific Members


        

        public Gutter(Component component, ModelAxis gutterAxis, ModelAxisDirection gutterFaceDirection, ModelPoint gutterOrigin, double gutterLength, Guttering gutterProfile, MetalFinish gutterFinish, ModelRect catchmentArea)
            : base(component.Environment, component.DomainId, EntityType.CMF_CLASSNAME, new EntityInitArgs(ObjectInitState.Virtual))
        {
            this.Component = component;

            // TODO: This is a hack, fix it
            this.Namespace = (component is Building) ? (Building) component : component.Building;

            this.GutterAxis = gutterAxis;
            this.GutterFaceDirection = gutterFaceDirection;
            this.GutterOrigin = gutterOrigin;
            this.GutterLength = gutterLength;

            this.GutterProfile = gutterProfile;
            this.GutterFinish = gutterFinish;

            this.CatchmentArea = catchmentArea;
        }

        public Component Component { get; private set; }


        public double GutterLength
        {
            get { return _gutterLength; }
            private set
            {
                _gutterLength = value;
                base.Runs.Clear(PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
            }
        }

        public Guttering GutterProfile { get; private set; }
        public MetalFinish GutterFinish { get; private set; }

        public ModelAxisDirection GutterFaceDirection { get; private set; }
        public ModelAxis GutterAxis { get; private set; }
        
        public ModelPoint GutterOrigin
        {
            get { return _gutterOrigin; }
            private set
            {
                _gutterOrigin = value;
                base.Runs.Clear(PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
            }
        }

        /// <summary>
        /// Area of roof upstream, projected to a horizontal surface. This determines the catchment 
        /// </summary>
        public ModelRect CatchmentArea { get; private set; }

        /// <summary>
        /// Collection of downpipes
        /// </summary>
        public IList<DownpipeInfo> DownpipesInfo { get; set; }



        public override OrderedCollectionPropertyValue Runs
        {
            get
            {
                if (base.Runs.Count == 0)
                {
                    this.RefreshRuns();
                }

                return base.Runs;
            }
            set
            {
                base.Runs = value;
            }
        }



        private void RefreshRuns()
        {
            if (this.GutterLength.IsEQ(0.0, ModelPoint.EqualityTolerance))
                return;

            double maxMemberLength = this.GutterProfile.LengthMax;
            double hOrigin = this.GutterOrigin.GetCoordinate(this.RunsAxis);

            List<NumericRange> runs = GetRunsDistributed(
                overallSpan: new NumericBounds(
                    lowerValue: hOrigin,
                    upperValue: hOrigin + this.GutterLength, 
                    precision: ModelPoint.Precision
                ),
                maxMemberLength: maxMemberLength,
                overlap: C_GUTTER_OVERLAP_MM,
                spanCuttingTolerance: C_GUTTER_TOLERANCE_MM 
            );

            base.Runs.AppendValues<NumericRange>(runs, PropertySetArgs.SystemSpecifiedValue);
        }

        /// <summary>
        /// Gets the number of downpipes required
        /// </summary>
        public int DownpipesRequiredCount 
        { 
            get { return (int)Math.Ceiling(this.CatchmentArea.Area / C_DOWNPIPE_CATCHMENT_FREQUENCY); }
        }

        #endregion // Gutter-Specific Members




        #region LinearRunComponent Implementation

        public override Part Material
        {
            get
            {
                var result = base.Material;
                if (result != null)
                    return result;
                
                return this.GutterProfile;
            }
        }


        public override double MaterialBreadth
        {
            get
            {
                var profile = this.GutterProfile;
                return (profile != null)
                    ? profile.ProfileBreadth
                    : 0.0;
            }
        }


        public override ModelAxis RunsAxis
        {
            get { return this.GutterAxis; }
        }


        public override ModelAxis PositionAxis
        {
            get
            {
                return ModelAxis.Y;
            }
        }

        public override double PositionMaxCoordinate
        {
            get { throw new NotSupportedException("Gutter LinearRunComponent does not support a position"); }
        }

        public override double PositionMinCoordinate
        {
            get { throw new NotSupportedException("Gutter LinearRunComponent does not support a position"); }
        }


        public override ModelAxis FaceAxis
        {
            get
            {
                return (this.RunsAxis == ModelAxis.X) ? ModelAxis.Z : ModelAxis.X;
            }
        }

        public override double FaceMinCoordinate
        {
            get { throw new NotSupportedException("Gutter LinearRunComponent does not support a face coordinate"); }
        }

        public override double FaceMaxCoordinate
        {
            get { throw new NotSupportedException("Gutter LinearRunComponent does not support a face coordinate"); }
        }

        #endregion // LinearRunComponent Implementation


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

            public static readonly Guid CMF_CLASSID = new Guid("DC6F42C4-6E86-490D-94BC-8E939A197BAA");

            public const string CMF_CLASSNAME = "Gutter"; //"DimensionedComponent.Girt"

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }





            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new Gutter(environment, args);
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

                    Title = "Gutter",
                    Description = "Individual run of guttering.",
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
