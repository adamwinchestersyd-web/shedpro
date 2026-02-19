using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;
using Resolv.CMF.Storage;


namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// <para>Represents an extension to one end of a portal frame, to support an awning.</para>
    /// <para><see cref="Parent"/> property for this class is a reference to the containing <see cref="ForeSite.Designer.BuildingModel.Awning">Awning</see> object.</para>
    /// </summary>
    public sealed class BarnAwningFrame : AwningFrame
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
        public BarnAwningFrame(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region AwningFrame Implementation

        protected override string TitleBase
        {
            get { return "Barn Awning Frame"; }
        }

        #endregion // AwningFrame Implementation


        #region Derived Properties


        public override ModelPoint ApexBracketOrigin
        {
            get
            {
                var rafterProfile = this.RafterMaterial;
                double apexBracketLength = this.ApexBracketLength;
                double apexBracketProfileSize = this.ApexBracketProfileSize;
                
                // Calculate center point of bracket so that it will align (at edge) with closed face of rafter
                double x = this.RafterCenterXCoordinate - ((((RafterMaterial.ProfileBreadth - this.ApexBracketProfileSize) / 2) - BRACKET_DRAWING_OFFSET) * (int)this.RafterOpenFaceDirection.GetAxisIncrement());

                // Calculate bottom point of bracket so that bracket will be centered vertically inside rafter profile
                double roofPitchRadians = ParentAwning.RoofPitchRadians;
                double rafterYHeight = rafterProfile.ProfileDepth * Math.Cos(roofPitchRadians);
                double y = this.ParentAwning.RoofApexHeight - ((rafterYHeight - apexBracketLength) / 2) - apexBracketLength;


                double z = ((Building.Width/2) - Building.GirtDepth + (apexBracketProfileSize/2) + BRACKET_DRAWING_OFFSET)*(int) this.Orientation.GetAxisIncrement();

                return new ModelPoint(x, y, z);
            }
        }







        #endregion



        #region ViewModel Generation

        //Base calss handles this

        #endregion



        #region Validation

        public override void Validate(Validator Validator, ValidationMessageCollection Messages)
        {
            Validator.ValidateAwningFrame(this, Messages);
        }

        #endregion
        

        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("CD6E7DBF-8735-42DE-9A5C-1601B9AB6845");
            public static readonly Guid CMF_SCHEMAID = new Guid("D6D28C9B-59AA-415D-9B79-7A8EDFDDB28D");

            public const string CMF_CLASSNAME = "BarnAwningFramet"; //"DimensionedComponent.AwningFrame.BarnAwningFrame"

            #endregion


            public EntityType(CMFSystem system)
                : base(system)
            {
            }


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new BarnAwningFrame(environment, args);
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
