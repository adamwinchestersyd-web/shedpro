using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Storage;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel.CMFSchema
{
    public enum WallSupportCapType : int
    {
        [Description("None (Open)")]
        None = 0,

        [Description("Capped (Open side covered by flashing")]
        Capped = 1,

        [Description("Encased (Both sides covered by flashing)")]
        Encased = 2,
    }

    public class EnclosableWallSupportSchema : StorageInitializer
    {
        #region Global Instance

        private static EnclosableWallSupportSchema _initializer;
        public static EnclosableWallSupportSchema Initializer
        {
            get { return _initializer ?? (_initializer = new EnclosableWallSupportSchema()); }
        }

        #endregion // Global Instance



        #region CMF Constants

        internal const string C_PROPNAME_CapType = "VerticalSupport.CapType";
        internal const string C_PROPNAME_CapFinish = "VerticalSupport.CapFinish";


        public static readonly string CMF_SchemaName = "ForeSite.Designer.BuildingModel.EnclosableWallSupport";
        public static readonly Guid CMF_SchemaId = new Guid("4974AF7F-457F-46C4-849F-28DCF1F01DCB");

        public static readonly string PROPNAME_CapType = C_PROPNAME_CapType;
        public static readonly Guid PROPID_CapType = new Guid("4BA70FD1-1ECE-4C3C-BE08-EF5872E66C4E");

        public static readonly string PROPNAME_CapFinish = C_PROPNAME_CapFinish;
        public static readonly Guid PROPID_CapFinish = new Guid("ACFBBD0D-626D-4A79-8E0E-B1873E293C7B");

        #endregion // CMF Constants



        #region Instance Members

        #region StorageInitializer Implementation

        protected override OperationResult DoInitializeProperties(StorageSchemaIdentifier version, CMFEnvironment environment)
        {
            // STEP 1: Create Objects
            Property.NewProperty(
                environment,
                PROPID_CapType,
                environment.Root, PROPNAME_CapType,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "CapType",
                null,
                true
            );

            Property.NewProperty(
                environment,
                PROPID_CapFinish,
                environment.Root, PROPNAME_CapFinish,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "CapFinish",
                null,
                true
            );


            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }

        protected override OperationResult DoInitializeSchemata(StorageSchemaIdentifier version, CMFEnvironment environment)
        {
            // STEP 1: Create Objects
            new Schema(environment)
            {
                Id = CMF_SchemaId,
                Domain = environment.Root,
                Name = CMF_SchemaName,
                InitialState = ObjectInitState.New,

                Title = "Encasable Wall Support",
                Description = "Properties describing column caps or encasements with flashing",

                PropertiesList = new[] 
                    {
                        environment.Properties[PROPID_CapType],
                        environment.Properties[PROPID_CapFinish],
                    }
            }.Save();

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }

        protected override OperationResult DoInitializeClasses(StorageSchemaIdentifier version, CMFEnvironment environment)
        {
            // RETURN: Nothing to do
            return OperationResult.Success;
        }

        protected override OperationResult DoInitializePropertySettings(StorageSchemaIdentifier version, CMFEnvironment environment)
        {
            // STEP 1: Create Objects
            //PropertySettings.SetDefaultPropertySettings(
            //    PROPID_IntersectingFloorSections,
            //    new CollectionPropertySettings(environment)
            //    {
            //        InitialState = ObjectInitState.New,

            //        Title = "Intersecting Floor Sections",
            //        Description = "Collection of floor sections that the support intersects with",
            //        IsUserVisible = true,
            //        IsUserEditable = false,
            //        IsReadOnly = false,
            //        IsGroupSettable = false,
            //    }
            //);


            PropertySettings.SetDefaultPropertySettings(
                PROPID_CapType,
                new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,

                    Title = "Column Cap Type",
                    Description = "Specifies the floor section that is located under this column",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                }
            );

            PropertySettings.SetDefaultPropertySettings(
                PROPID_CapFinish,
                new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,

                    Title = "Column Cap Finish",
                    Description = "Specifies the finish for this column's column cap or encasement.",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                }
            );

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }

        protected override OperationResult DoInitializeValueSettings(StorageSchemaIdentifier version, CMFEnvironment environment)
        {
            // STEP 1: Create Objects
            ValueSettings.SetDefaultValueSettings(
                PROPID_CapType,
                new EnumValueSettings(environment, typeof(WallSupportCapType))
            );

            ValueSettings.SetDefaultValueSettings(
                PROPID_CapFinish,
                new EntityValueSettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    AllowedClassName = MetalFinish.EntityType.CMF_CLASSNAME,
                    DefaultValueNative = null
                }
            );

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion // StorageInitializer Implementation

        #endregion // Instance Members
    }
}
