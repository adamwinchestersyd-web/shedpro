using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Drawing;

namespace ForeSite.Presentation.Printing.WallDiagrams
{
    public abstract class WallDiagramsPageContext : PageContext<WallSpan>
    {
        private const string DefaultViewInfoPropertyName = "DefaultViewInfo";
        private const string ParentContextPropertyName = "ParentContext";

        private DrawingInfo _defaultViewInfo;
        private WallDiagramsDocumentContext _parentContext;



        protected WallDiagramsPageContext(WallSpan wallSpan, FixedPage page, WallDiagramsDocumentContext parentContext, PageInfo pageInfo = null)
            : base(wallSpan, page, null, parentContext.PrintLayout, false, false)
        {
            this.PageInfo = pageInfo;
            this.ParentContext = parentContext;

            this.SetPageProperties(parentContext.PageWidth, parentContext.PageHeight, parentContext.PageMargin);

            this.Initialize(page, null, parentContext.PrintLayout, forceReinitialize: false);
        }


        
        public WallDiagramsDocumentContext ParentContext
        {
            get { return _parentContext; }
            private set { AssignPropertyValue(ParentContextPropertyName, value, ref _parentContext); }
        }


        public DrawingInfo DefaultViewInfo
        {
            get { return this._defaultViewInfo; }
            set
            {
                if (this._defaultViewInfo == value)
                    return;

                this._defaultViewInfo = value;

                OnPropertyChanged(DefaultViewInfoPropertyName);
            }
        }


        #region Overrides of DocumentContentContext<Building>

        protected override void DoFillContent()
        {
            var page = this.Page;

            // STEP 1: Assign page sizes and refresh bindings
                this.SetDocumentPageProperties();

            // STEP 1: Get reference to key canvas
                DrawingCanvas keyDrawingCanvas = page.FindName("keyDrawingCanvas") as DrawingCanvas;
                if (keyDrawingCanvas != null)
                {
                    var keyController = this.ParentContext.GetKeyDrawingController(keyDrawingCanvas);
                    if (keyController != null)
                    {
                        keyController.DrawingCanvas = keyDrawingCanvas;
                        keyController.Refresh(true);                        // Force a refresh of 2d elements, populating canvas visual children. Drawing Controller can then be detached
                    }

                    keyDrawingCanvas.Draw();
                }

            // STEP 2: Initialise main canvas
                DrawingCanvas mainDrawingCanvas = page.FindName("mainDrawingCanvas") as DrawingCanvas;
                if (mainDrawingCanvas != null)
                {
                    var mainController = this.DoInitializeMainController(mainDrawingCanvas);
                    mainController.Refresh(true);

                    this.DefaultViewInfo = new DrawingInfo(mainDrawingCanvas, this.PageInfo);
                }
                else
                {
                    this.DefaultViewInfo = this.ParentContext.DefaultViewInfo;    
                }

            // STEP 4: Refresh bindings again to get title block and other data bound items connected
                this.RefreshBindings();
        }

        public override bool IsPrintSectionRequired
        {
            get { return false; }
        }

        public override bool IsPrintLayoutRequired
        {
            get { return true; }
        }


        protected abstract DrawingController DoInitializeMainController(DrawingCanvas canvas);
         

        #endregion
    }
}
