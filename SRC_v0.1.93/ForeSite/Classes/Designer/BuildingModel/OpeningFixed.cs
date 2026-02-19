using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// Defines behaviour for fixed-size openings
    /// </summary>
    public abstract class OpeningFixed : Opening
    {
        protected delegate ModelPlane[] OpeningDefinitionModelGetter(Opening opening, DrawingLayer layer, DrawingController controller);


        #region Constructors

        /// <summary>
        /// Constructor for use by sub-classes. Sub-classes must specify a 
        /// default domain and CMF Entity Class name for use if no class is 
        /// specified (via the args) by the caller.
        /// </summary>
        /// <param name="environment">Environment to instantiate the new Entity within</param>
        /// <param name="defaultDomainId">Domain element of the class name, for use if no other class is named in the InitArgs (or they are absent)</param>
        /// <param name="defaultClassName">Name element of the class name, for use if no other class is named in the InitArgs (or they are absent)</param>
        /// <param name="args">Optional EntityInitArgs containing specific initialisation instructions</param>
        protected OpeningFixed(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        public override void FormatOpeningMullions()
        {
            // Do nothing
        }

        public override void FormatFlashings()
        {
            // Do nothing
        }

        public FixedOpeningSupplierPart FixedDefinition
        {
            get
            {
                return Converters.CastTo<FixedOpeningSupplierPart>(
                    this.Definition,
                    String.Concat("Invalid Opening Definition (of type {1}) specified in ", this.Name, ". Fixed openings must use an Opening Definition derived from {0}.")
                );
            }
        }


        #region CMF Properties

        public override bool IsFixedSize
        {
            get { return true; }
        }

        public override double Height
        {
            get
            {
                return this.FixedDefinition.Height;

                //return (this.FixedDefinition != null)
                //    ? this.FixedDefinition.Height 
                //    : 0.0; 
            }
            set { throw new ReadOnlyException(); }   
        }
        public override double Width
        {
            get
            {
                var result = this.FixedDefinition.Width;
                Debug.Assert(result > 0.0, "Fixed Opening has zero width!");
                return result;

                //return (this.FixedDefinition != null)
                //    ? this.FixedDefinition.Width
                //    : 0.0;
            }
            set { throw new ReadOnlyException(); }
        }

        #endregion


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Perform base actions
                base.OnEntityPropertyChanged(e);

            // STEP 2: If definition has changed, notify listeners that the 
            //         linked width/height has changed
                if (e.Property.Name == Opening.EntityType.PROPNAME_Definition)
                {
                    var args = e as SimplePropertyChangedArgs;
                    if (args != null)
                    {
                        var oldDefinition = args.PreviousValueContents as FixedOpeningSupplierPart;
                        var newDefinition = args.NewValueContents as FixedOpeningSupplierPart;

                        if (newDefinition != null && (oldDefinition == null || !oldDefinition.Width.IsEqualToModelDimension(newDefinition.Width)))
                        {
                            var widthProperty = this.Class.GetProperty(Opening.EntityType.PROPNAME_Width);
                            var oldWidth = oldDefinition != null ? oldDefinition.Width : double.NaN;
                            this.OnEntityPropertyChanged(new SimplePropertyChangedArgs(this, Opening.EntityType.PROPNAME_Definition, oldWidth, newDefinition.Width));
                        }

                        if (newDefinition != null && (oldDefinition == null || !oldDefinition.Height.IsEqualToModelDimension(newDefinition.Width)))
                        {
                            var heightProperty = this.Class.GetProperty(Opening.EntityType.PROPNAME_Height);
                            var oldHeight = oldDefinition != null ? oldDefinition.Width : double.NaN;
                            this.OnEntityPropertyChanged(new SimplePropertyChangedArgs(this, Opening.EntityType.PROPNAME_Height, oldHeight, newDefinition.Height));
                        }
                    }
                }
        }


        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "Width":
                    if (!this.IsReading)
                        throw new ReadOnlyException("Width property is read-only in fixed size openings");
                    return true;

                case "Height":
                    if (!this.IsReading)
                        throw new ReadOnlyException("Height property is read-only in fixed size openings");
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }


        #region ViewModel Generation


        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            // STEP 1: Call on Opening definition to render itself, and if successful RETURN
            if ((this.Definition != null) && AppendModelPlanes_OpeningDefinition(GeometryType.AsConstructed, planes, drawingController, this.Definition.GetModelPlanesForPlan))
            {
                return;
            }

            // STEP 2: If we reach this point, then the opening definition was not rendered. Delegate to base functionality
            base.AppendModelPlanesForPlan(planes, drawingController);
        }


        //public override void AppendModelPlanesForOrtho(ref ModelPlaneCollection planes, DrawingController drawingController)
        //{
        //    // STEP 1: Call on Opening definition to render itself, and if successful, add flashings
        //        if (this.Definition != null)
        //        {
        //            // 1a) Attempt to render opening definition
        //            if (AppendDefinitionModelPlanes(planes, drawingController, this.Definition.GetModelPlanesForOrtho))
        //            {
        //                // 1b) Add flashings
        //                AppendModelPlanesForOrtho_Flashings(planes, drawingController);                        
        //            }

        //            // 1c) Render Jambs
        //            planes.Add(GetJambModelPlanes(drawingController.DrawingLayers[DrawingLayer.OpeningsLayerName]));

        //            return;
        //        }

        //    // STEP 2: If we reach this point, then the opening definition was not rendered. Delegate to base functionality
        //        base.AppendModelPlanesForOrtho(ref planes, drawingController);
        //}

        public ModelPoint GetJambOrigin(OpeningSide side, GeometryType geometryType)
        {
            // Calculate H Coordinate
            double hCoordinate = this.GetJambOriginHCoordinate(side, geometryType);

            // Calculate Inset for Perpendicular Horizontal Coordinate
            var wallFaceDirection = this.ParentWallSpan.WallFaceDirection;
            var wallInnerFaceDirectionAxisIncrement = wallFaceDirection.ToInverse().GetAxisIncrement();
            var jambInset = (2.0 * (double)wallInnerFaceDirectionAxisIncrement);

            // Calculate Vertical Coordinate
            double bottomCoordinate = this.GetJambBottomCoordinate(side, geometryType);

            // RETURN: Origin Point
            return new ModelPoint(this.ParentWallSpan.Axis, hCoordinate, bottomCoordinate, this.ParentWallSpan.InnerCoordinate + jambInset);
        }

        public double GetJambOriginHCoordinate(OpeningSide side, GeometryType geometryType)
        {
            ModelAxisDirection sideDirection = side.GetDirection(this.FaceDirection);
            ModelAxisIncrement sideDirectionIncrement = sideDirection.GetAxisIncrement();

            // Calculate H Coordinate
            ModelVerticalRect bounds = this.GetBounds(WallBoundsType.OpeningPart);

            return bounds.GetH(sideDirectionIncrement);
        }



        protected override void AppendModelPlanesForOrtho_SupportVerticalFraming(GeometryType geometryType, ModelPlaneCollection planes, DrawingController drawingController, DrawingLayer layer)
        {
            // STEP 1: Call on base functionality
                base.AppendModelPlanesForOrtho_SupportVerticalFraming(geometryType, planes, drawingController, layer);

            // STEP 2: Initialise working vars
                var jambMaterial = this.JambMaterial;

            // STEP 3: Build Jambs
                foreach (OpeningSide side in new OpeningSide[] {OpeningSide.Left, OpeningSide.Right,})
                {
                    double jambTop = this.GetJambTopCoordinate(side, geometryType);
                    ModelPoint jambOrigin = this.GetJambOrigin(side, geometryType);
                    if (double.IsNaN(jambTop) || double.IsNaN(jambOrigin.Y))
                    {
                        continue;
                    }

                    WallFlashingOrientation jambOrientation = (side == OpeningSide.Right) 
                            ? WallFlashingOrientation.LeftHand 
                            : WallFlashingOrientation.RightHand;

                    var jambPlanes = ModelShapes.BuildLFlashing(component: this, layer: layer, origin: jambOrigin,
                                                                    height: Math.Abs(jambTop - jambOrigin.Y),
                                                                    direction: this.ParentWallSpan.WallFaceDirection.ToInverse(),
                                                                    orientation: jambOrientation,
                                                                    breadth: jambMaterial.ProfileOverallBreadth.Value,
                                                                    depth: jambMaterial.ProfileOverallDepth.Value,
                                                                    color: Colors.LightGray
                                                               );
                    planes.Add(jambPlanes);
                }
                
        }



        protected override void AppendModelPlanesForOrtho_OpeningPart(GeometryType geometryType, ModelPlaneCollection planes, DrawingController drawingController, DrawingLayer layer)
        {
            this.AppendModelPlanes_OpeningDefinition(geometryType, planes, drawingController, this.Definition.GetModelPlanesForOrtho);
        }


        private bool AppendModelPlanes_OpeningDefinition(GeometryType geometryType, ModelPlaneCollection planes, DrawingController drawingController, OpeningDefinitionModelGetter getter)
        {
            // STEP 1: ABORT if nothing to do
                if (getter == null) return false;

            // STEP 2: Init working variables
                var layer = drawingController.DrawingLayers["openings"];

            // STEP 3: Generate planes for opening part, with an anchor point at 0,0,0.
                var objectPlanes = getter(this, layer, drawingController);
                if (objectPlanes == null || objectPlanes.Length == 0)
                    return false;

            // STEP 4: Calculate target anchor position of opening part
                var wallOuterCoordinate = this.ParentWall.OuterCoordinate + (Building.FlashingOffset * ((double)this.ParentWall.WallFaceDirection.GetAxisIncrement()));
                var wallFaceDirection = this.ParentWall.WallFaceDirection;
                var bounds = this.GetBounds(WallBoundsType.OpeningPart);

                ModelPoint originPoint = (wallFaceDirection == ModelAxisDirection.Right || wallFaceDirection == ModelAxisDirection.Rear)
                                             ? bounds.GetBottomRightPoint(wallOuterCoordinate)
                                             : bounds.GetBottomLeftPoint(wallOuterCoordinate);

            // STEP 5: Move opening into place (from anchor at 0,0,0)
                ModelPlane.Move(objectPlanes, originPoint.X, originPoint.Y, originPoint.Z);

            // STEP 6: Rotate opening part into place
                int angle = ModelAxisDirection.Front.GetHorizontalClockwiseAngleTo(wallFaceDirection);
                if (angle != 0)
                {
                    ModelPlane.Rotate(objectPlanes, originPoint, 0.0, (double)angle, 0.0);
                }

            // STEP 7: Append opening part planes
                planes.Add(objectPlanes);

            // RETURN: SUCCESS (Got some valid planes)
            return true;
        }


        public virtual LinearMetal JambMaterial
        {
            get { return this.Environment.GetEntityAs<LinearMetal>(LFlashing.EntityType.ENTITYID_TrimAngle); }
        }


        public override Flashing HeadFlashingType
        {
            get
            {
                // Fixed openings always use "HE/H" head flashings
                return this.Environment.GetEntityAs<Flashing>(CFlashing.EntityType.ENTITYID_YLSM_HEH);
            }
        }

        /// <summary>
        /// Specifies how much overlap between the opening bounds and the next girt 
        /// above/below the opening is allowed before jambs will extend to the next available girt.
        /// </summary>
        private const double C_JAMB_BOUNDING_GIRT_TOLERANCE = 5.0;

        public virtual double GetJambTopCoordinate(OpeningSide end, GeometryType geometryType)
        {
            double result = double.NaN;

            // STEP 1: Abort if we cannot continue
                if (this.ParentWallSpan == null)
                    return result;

            // STEP 2: Search upwards for girt
                Girt girt = this.FindNextGirt(this.GetBoundingCoordinate(ModelAxisDirection.Top, ComponentBoundsType.OverallBounds) - C_JAMB_BOUNDING_GIRT_TOLERANCE, ModelAxisIncrement.Up);
                WallSectionCollection wallBounds = this.ParentWallSpan.GetWallBounds(WallBoundsType.FramingInline, GeometryType.AsConstructed);
            
                result = (girt != null) 
                    ? girt.PositionMaxCoordinate 
                    : wallBounds.YMax;

            // STEP 3: Ensure jamb conforms to top edge of wall
                if (geometryType == GeometryType.AsConstructed)
                {
                    double jambH = this.GetJambOriginHCoordinate(end, geometryType);
                    ModelSpan jambSpan = wallBounds.GetYSpanAt(jambH);

                    result = Math.Min(jambSpan.Max, result);
                }

            // RETURN: Top coordinate for specified jamb
            return result;
        }

        public virtual double GetJambBottomCoordinate(OpeningSide end, GeometryType geometryType)
        {
            if (this.ParentWallSpan == null)
                return double.NaN;

            // Search downwards for girt
            Girt girt = this.FindNextGirt(this.GetBoundingCoordinate(ModelAxisDirection.Bottom, ComponentBoundsType.OverallBounds) + C_JAMB_BOUNDING_GIRT_TOLERANCE, ModelAxisIncrement.Down);
            return (girt != null) 
                ? girt.PositionMinCoordinate 
                : this.ParentWallSpan.GetWallBounds(WallBoundsType.FramingInline, GeometryType.AsConstructed).YMin;
        }

        public Girt FindNextGirt(double startCoordinate, ModelAxisIncrement yDirection)
        {
            if (yDirection != ModelAxisIncrement.Up && yDirection != ModelAxisIncrement.Down)
            {
                throw new ArgumentOutOfRangeException("yDirection");
            }

            if (this.ParentWallSpan == null)
                return null;


            int idx = (yDirection == ModelAxisIncrement.Up) ? 0 : this.ParentWallSpan.Girts.Count - 1;
            int searchIncrement = (int) yDirection;


            for (int i = 0; i < this.ParentWallSpan.Girts.Count; i++ )
            {
                var girt = this.ParentWallSpan.Girts.GetValueAs<Girt>(idx);
                
                switch (yDirection)
                {
                    case ModelAxisIncrement.Up:
                        if (girt.PositionMinCoordinate >= startCoordinate)
                        {
                            return girt;
                        }
                        break;

                    //case ModelAxisIncrement.Down:
                    default:
                        if (girt.PositionMaxCoordinate <= startCoordinate)
                        {
                            return girt;
                        }
                        break;
                }

                idx += searchIncrement;
            }

            return null;
        }


        #endregion



        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            

            switch (name)
            {
                case C_DimensionName_Width:
                case C_DimensionName_Height:
                    var result = base.GetDimensionInstance(name, controller);
                    result.SizingMode = DimensionSizingMode.NONE;
                    result.InteractiveRegions = DimensionRegion.NONE;
                    return result;

                default:
                    return base.GetDimensionInstance(name, controller);
            }
        }



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("132653D2-FDE4-4D5E-88E2-67BD7CA19757");
            public static readonly Guid CMF_SCHEMAID = new Guid("06514864-C718-41F5-AF32-DC8186269C7C");

            public const string CMF_CLASSNAME = "Opening.OpeningFixed";


            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                string className = (args != null && args.Class != null) ? args.Class.Name : CMF_CLASSNAME;
                throw new InvalidOperationException(String.Format("Cannot create a new entity of the type \"{0}\", because the class is abstract!", className));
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
