using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.ViewModel;
using Resolv.Extensions.System;

namespace ForeSite.Designer.Tools
{
    #region Supporting Types

    #endregion Supporting Types

    public abstract class AddOpeningResizableTool : AddOpeningTool
    {
        internal const string C_PROPNAME_OpeningSizeMode = "OpeningSizeMode";


        #region Field Declarations

        //private OpeningSizeMode _openingSizeMode;
        private OpeningSizeMode _openingWidthMode;
        private OpeningSizeMode _openingHeightMode;

        #endregion // Field Declarations


        #region Constructors

        protected AddOpeningResizableTool() : base()
        {
            this._openingHeightMode = OpeningSizeMode.BuildingDefault;
            this._openingWidthMode = OpeningSizeMode.ToFit;
        }

        #endregion // Constructors


        #region Public Properties and Methods



        public bool OpeningSizeModeIsManual
        {
            get
            {
                return (this.OpeningHeightMode == OpeningSizeMode.SpecifiedSize || this.OpeningHeightMode == OpeningSizeMode.BuildingDefault)
                    && (this.OpeningWidthMode == OpeningSizeMode.SpecifiedSize);
            }
        }


        public OpeningSizeMode OpeningWidthMode
        {
            get { return _openingWidthMode; }
            set
            {
                if (_openingWidthMode == value)
                    return;

                _openingWidthMode = value;

                OnPropertyChanged("OpeningWidthMode");
                OnOpeningAttributeChanged();
            }
        }

        
        public OpeningSizeMode OpeningHeightMode
        {
            get { return _openingHeightMode; }
            set
            {
                if (_openingHeightMode == value)
                    return;

                _openingHeightMode = value;

                OnPropertyChanged("OpeningHeightMode");
                OnOpeningAttributeChanged();
            }
        }


        //public OpeningSizeMode OpeningSizeMode
        //{
        //    get { return _openingSizeMode; }
        //    set
        //    {
        //        if (_openingSizeMode == value) 
        //            return;

        //        _openingSizeMode = value;

        //        OnPropertyChanged(C_PROPNAME_OpeningSizeMode);
        //        OnOpeningAttributeChanged();
        //    }
        //}

        #endregion // Public Properties and Methods


        protected override void DoFillOpeningCreateCommandArgs(OpeningArgs args, Wall wall, IAnchor end1Anchor, IAnchor end2Anchor, Opening previousOpening, Opening nextOpening, double? openingWidth, double? openingHeight, double? openingY, ISupport supportToRemove = null, double end1AnchorOffset = 0, bool end1AnchorOffsetIsLocked = false, double end2AnchorOffset = 0, bool end2AnchorOffsetIsLocked = false)
        {
            // STEP 1: Add basic properties
                base.DoFillOpeningCreateCommandArgs(args, wall, end1Anchor, end2Anchor, previousOpening, nextOpening, openingWidth, openingHeight, openingY, supportToRemove, end1AnchorOffset, end1AnchorOffsetIsLocked, end2AnchorOffset, end2AnchorOffsetIsLocked);

            // STEP 2: Resizable Opening properties
                var argsNative = Converters.CastTo<OpeningResizableArgs>(args, ensureNonNull:true);
                this.DoFillOpeningResizableCreateCommandArgs(argsNative, wall, end1Anchor, end2Anchor, previousOpening, nextOpening, openingWidth, openingHeight, openingY, supportToRemove, end1AnchorOffset, end1AnchorOffsetIsLocked, end2AnchorOffset, end2AnchorOffsetIsLocked);


        

                //if (this.OpeningSizeMode == OpeningSizeMode.Manual)
                //{
                //    args.Width = this.OpeningWidth;
                    
                //}
                //else
                //{
                //    // Call on implementation-specific method of determining most suitable opening
                //    var argsNative = Converters.CastTo<OpeningResizableCreateCommandArgs>(args);
                //    argsNative.DoRefreshDimensions();
                //}
        }

        protected virtual void DoFillOpeningResizableCreateCommandArgs(OpeningResizableArgs args, Wall wall, IAnchor end1Anchor, IAnchor end2Anchor, Opening previousOpening, Opening nextOpening, double? openingWidth, double? openingHeight, double? openingY, ISupport supportToRemove = null, double end1AnchorOffset = 0, bool end1AnchorOffsetIsLocked = false, double end2AnchorOffset = 0, bool end2AnchorOffsetIsLocked = false)
        {
            // STEP 3: Get opening width / height
            args.WidthMode = this.OpeningWidthMode;
            args.HeightMode = this.OpeningHeightMode;

            switch (this.OpeningWidthMode)
            {
                case OpeningSizeMode.SpecifiedSize:
                    args.Width = this.OpeningWidth;
                    break;
                case OpeningSizeMode.ToFit:
                    // Nothing to do at this stage
                    break;
                default:
                    throw new InvalidOperationException(String.Format("Invalid RAD width mode \"{0}\"", this.OpeningWidthMode));
            }


            switch (this.OpeningHeightMode)
            {
                case OpeningSizeMode.SpecifiedSize:
                    args.Height = this.OpeningHeight;
                    break;

                case OpeningSizeMode.BuildingDefault:
                case OpeningSizeMode.ToFit:
                    // Nothing to do at this stage
                    break;

                default:
                    throw new InvalidOperationException(String.Format("Invalid RAD width mode \"{0}\"", this.OpeningWidthMode));
            }

            // Set Width/Height (for auto size doors), plus applicable door definition and other properties
            args.RefreshWidth();

            // TODO: Refresh group position
            //args.RefreshHPosition();
            
            args.RefreshHeight();
        }

        protected virtual double GetOpeningMaxWidth(OpeningArgs args)
        {
            // Default Implementation: No Limit
            return double.MaxValue;
        }

        protected virtual double GetOpeningMaxHeight(OpeningArgs args)
        {
            // Default Implementation: No Limit
            return double.MaxValue;
        }
    }
}
