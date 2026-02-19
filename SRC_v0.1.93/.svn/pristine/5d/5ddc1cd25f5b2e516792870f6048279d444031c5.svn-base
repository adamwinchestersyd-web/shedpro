using System;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Openings;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    /// <summary>
    /// Base class for an opening definition object. Opening definitions describe a 
    /// particular "class" of opening, with various attributes.
    /// </summary>
    public abstract class FixedOpeningSupplierPart : OpeningSupplierPart
    {
        #region Field Declarations

        private EntityPropertyValueStatus _widthStatus;
        private double _width;

        private EntityPropertyValueStatus _heightStatus;
        private double _height;

        #endregion // Field Declarations


        #region Constructors

        protected FixedOpeningSupplierPart(CMFEnvironment environment, Guid domainId, string className, EntityInitArgs args)
            : base(environment, domainId, className, args)
        {
        }

        #endregion


        #region CMF Properties

        public double Width
        {
            get { return GetValue(FixedOpeningPart.EntityType.PROPNAME_Width, this._widthStatus, ref this._width); }
            set { SetSimplePropertyValue(FixedOpeningPart.EntityType.PROPNAME_Width, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double Height
        {
            get { return GetValue(FixedOpeningPart.EntityType.PROPNAME_Height, this._heightStatus, ref this._height); }
            set { SetSimplePropertyValue(FixedOpeningPart.EntityType.PROPNAME_Height, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion


        #region CMF Methods

        #region Custom Properties

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case FixedOpeningPart.C_PROPNAME_Width:
                    return SetSimpleValue(ref this._width, property, propertyValue, previousPropertyValue, 0.0);

                case FixedOpeningPart.C_PROPNAME_Height:
                    return SetSimpleValue(ref this._height, property, propertyValue, previousPropertyValue, 0.0);

            }

            // DEFAULT
            return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
        }

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case FixedOpeningPart.C_PROPNAME_Width:
                    return new SimplePropertyValue(this, property, this._width);

                case FixedOpeningPart.C_PROPNAME_Height:
                    return new SimplePropertyValue(this, property, this._height);

            }

            // DEFAULT
            return base.DoGetCustomPropertyValue(property);
        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case FixedOpeningPart.C_PROPNAME_Width:
                    return _widthStatus;

                case FixedOpeningPart.C_PROPNAME_Height:
                    return _heightStatus;

            }

            // DEFAULT
            return base.DoGetCustomPropertyValueStatus(property);
        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case FixedOpeningPart.C_PROPNAME_Width:
                    _widthStatus = status;
                    return true;

                case FixedOpeningPart.C_PROPNAME_Height:
                    _heightStatus = status;
                    return true;

            }

            // DEFAULT
            return base.DoSetCustomPropertyValueStatus(property, status);
        }

        #endregion

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            base.OnEntityPropertyChanged(e);

            switch (e.Property.Name)
            {
                case C_PROPNAME_Part:
                    SimplePropertyChangedArgs eNative = (SimplePropertyChangedArgs)e;
                    FixedOpeningPart previousPart = eNative.PreviousValueContents as FixedOpeningPart;
                    FixedOpeningPart newPart = eNative.NewValueContents as FixedOpeningPart;

                    OnFixedOpeningPartChanged(previousPart, newPart);
                    break;
            }
        }

        protected virtual void OnFixedOpeningPartChanged(FixedOpeningPart previousPart, FixedOpeningPart newPart)
        {
            // STEP 1: ABORT if nothing to do
                if (newPart == null)
                    return;

            // STEP 2: Sync Width with new part if it has not been modified from the default
                if (
                    (previousPart != null && this.Width.IsEQ(previousPart.Width, ModelPoint.Precision))
                    ||
                    (this.Width.IsEQ(0, ModelPoint.Precision))
                )
                {
                    this.Width = newPart.Width;
                }

            // STEP 3: Sync Height with new part if it has not been modified from the default
                if (
                    (previousPart != null && this.Height.IsEQ(previousPart.Height, ModelPoint.Precision))
                    ||
                    (this.Height.IsEQ(0, ModelPoint.Precision))
                )
                {
                    this.Height = newPart.Height;
                }
        }

        

        #endregion // CMF Methods



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("C2CE3E61-1399-48A2-9E31-3F03E173F4D0");

            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.FixedOpeningSupplierPart";

            

            // TODO: Add other properties, such as min/max height & width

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
				// RETURN: SUCCESS
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
                // RETURN: SUCCESS
                return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = OpeningSupplierPart.EntityType.CMF_CLASSID,

                        Title = "Fixed Opening Supplier Part",
                        Description = "Base Entity Type for Fixed Opening Definitions (such as PA Doors, Windows and Sliding Glass Doors)",
                        EntityTypeClass = typeof(EntityType),

                        IsAbstract = true,

                        SchemataList = new[]
					    {
					        environment.Schemata[FixedOpeningPart.EntityType.CMF_SCHEMAID],
					    }
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

				// RETURN: SUCCESS
				return OperationResult.Success | OperationResult.DataChanged;
			}

			protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// RETURN: SUCCESS
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
                // RETURN: SUCCESS
                return OperationResult.Success;
			}

			#endregion // Entity Storage Initialisation
        }

        #endregion



    }
}
