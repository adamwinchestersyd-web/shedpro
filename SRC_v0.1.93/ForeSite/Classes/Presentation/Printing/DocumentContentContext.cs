using System;
using System.Collections.Generic;
using System.Linq;
using System.Printing;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Threading;
using Resolv.WPF.MVVM;

namespace ForeSite.Presentation.Printing
{
    public interface IDocumentContentContext
    {
        DependencyObject Content { get; }
        PrintLayout PrintLayout { get; }

        double PageWidth { get; }
        double PageHeight { get; }

        double PrintableWidth { get; }
        double PrintableHeight { get; }

        Thickness PageMargin { get; }
        Size PageDimensions  { get; }

        bool IsInitialized { get; }


        void Initialize(DependencyObject content, PrintSection printSection = null, PrintLayout printLayout = null, bool forceReinitialize = false);
        void FillContent();
        void RefreshBindings();
    }


    /// <summary>
    /// This class is used for implementations of OutputDocument generation. Implementations that use XAML 
    /// page templates can bind those templates (or rather, the documents created by instantiating those 
    /// templates) to a DocumentContext implementation.
    /// </summary>
    public abstract class DocumentContentContext<TModel> : ViewModel<TModel>, IDocumentContentContext 
        where TModel : class
    {
        public readonly string TitlePropertyName = "Title";

        public readonly string PageWidthPropertyName = "PageWidth";
        public readonly string PageHeightPropertyName = "PageHeight";
        public readonly string PageMarginPropertyName = "PageMargin";

        public readonly string PrintableWidthPropertyName = "PrintableWidth";
        public readonly string PrintableHeightPropertyName = "PrintableHeight";


        private DependencyObject _content;
        private PrintLayout _printLayout;
        //private PrintSection _printSection;

        private double _pageWidth;
        private double _pageHeight;
        private double _printableWidth;
        private double _printableHeight;
        private Thickness _pageMargin;

        private string _title;

        private bool _isInitialized;


        #region Constructors

        protected DocumentContentContext(TModel model, DependencyObject content, PrintSection printSection = null, PrintLayout printLayout = null, bool initializeContext = false, bool fillContent = false) 
            : base(model)
        {
            if (initializeContext)
            {
                this.Initialize(content, printSection, printLayout);
            }

            if (fillContent)
            {
                this.FillContent();
            }
        }

        #endregion // Constructors



        #region Public Methods


        /// <summary>
        /// Refresh WPF data bindings in the specified document
        /// </summary>
        public abstract void RefreshBindings();


        public void FillContent()
        {
            // STEP 1: Check State
                // 1a) DocumentContext initialised?
                    if (!this._isInitialized)
                        throw new InvalidOperationException("Cannot call DocumentContext.FillDocument() until the DocumentContext is initialised.");

                // 1b) Ensure we have required references            
                    if (this.PageWidth <= 0.0 || this.PageHeight <= 0.0)
                    {
                        throw new InvalidOperationException("Print DocumentContentContext does not have a valid page size");
                    }

            // STEP 2: Call implementation-specific code
                this.DoFillContent();
        }

        public void Initialize(DependencyObject content, PrintSection printSection = null, PrintLayout printLayout = null, bool forceReinitialize = false)
        {
            // STEP 1: Do not re-initialise
                if (this._isInitialized && !forceReinitialize)
                    return;

            // STEP 2: Validate arguments
                if (printSection == null && this.IsPrintSectionRequired)
                    throw new ArgumentNullException("printSection", String.Format("{0} requires a PrintSection passed to Initialize(...) in order to set up a document context", this.GetType().Name));

            // STEP 3: Set bound document
                this.Content = content;

            // STEP 4: Set print layout
                if (printLayout == null)
                    printLayout = (printSection != null) ? printSection.Layout : null;

                this.PrintLayout = printLayout; // Exception will be raised if print layout is required and argument is null

            // STEP 5: Call implementation-specific code
                this.OnInitialize(printSection);

            // FLAG: Initialised
            this._isInitialized = true;
        }


        public void SetPageProperties(PageMediaSize pageSize, Thickness? pageMargin)
        {
            double width = pageSize.Width != null ? pageSize.Width.Value : 0.0;
            double height = pageSize.Height != null ? pageSize.Height.Value : 0.0;

            this.SetPageProperties(width, height, pageMargin ?? new Thickness(0));
        }

        public void SetPageProperties(double pageWidth, double pageHeight, Thickness pageMargin)
        {
            this.PageWidth = pageWidth;
            this.PageHeight = pageHeight;
            this.PrintableWidth = pageWidth - pageMargin.Left - pageMargin.Right;
            this.PrintableHeight = pageHeight - pageMargin.Top - pageMargin.Bottom;

            this.PageMargin = pageMargin;
        }

        #endregion // Public Methods



        #region Runtime Proprties

        public bool IsInitialized
        {
            get { return _isInitialized; }
            protected set
            {
                _isInitialized = value;

                this.OnPropertyChanged("IsInitialized");
            }
        }

        
        

        /// <summary>
        /// Gets or sets a title that may be used for the content 
        /// (document/page) depending on the implementation
        /// </summary>
        public string Title
        {
            get { return _title; }
            set { this.AssignPropertyValue(TitlePropertyName, value, ref _title); }
        }


        public Size PageDimensions 
        { 
            get { return new Size(this.PageWidth, this.PageHeight);}
        }

        
        public double PageWidth
        {
            get { return _pageWidth; }
            private set { this.AssignPropertyValue(PageWidthPropertyName, value, ref _pageWidth); }
        }

       
        public double PageHeight
        {
            get { return _pageHeight; }
            private set { this.AssignPropertyValue(PageHeightPropertyName, value, ref _pageHeight); }
        }

        
        public double PrintableWidth
        {
            get { return _printableWidth; }
            private set { this.AssignPropertyValue(PrintableWidthPropertyName, value, ref _printableWidth); }
        }

        
        public double PrintableHeight
        {
            get { return _printableHeight; }
            private set { this.AssignPropertyValue(PrintableHeightPropertyName, value, ref _printableHeight); }
        }

        
        public Thickness PageMargin
        {
            get { return _pageMargin; }
            private set { this.AssignPropertyValue(PageMarginPropertyName, value, ref _pageMargin); }
        }


        /// <summary>
        /// Gets the document that this DocumentContext controls
        /// </summary>
        public virtual DependencyObject Content
        {
            get { return _content; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("content", "ContentContext.Content cannot be null");

                if (this._content == value)
                    return;

                this.OnContentSetting(this._content, value);

                var oldContent = this._content;
                this._content = value;

                this.OnContentSet(oldContent, this._content);


                this.OnPropertyChanged("Content");
            }
        }


        /// <summary>
        /// Layout used to fill the specified FixedDocument
        /// </summary>
        public PrintLayout PrintLayout
        {
            get { return _printLayout; }
            private set
            {
                if (value == null && this.IsPrintLayoutRequired)
                    throw new ArgumentException("PrintSection has no layout selected. Cannot initialise document context");

                if (this._printLayout == value)
                    return;

                this.OnPrintLayoutSetting(this._printLayout, value);

                var oldPrintLayout = this._printLayout;
                this._printLayout = value;

                this.OnPrintLayoutSet(oldPrintLayout, this._printLayout);


                this.OnPropertyChanged("PrintLayout");
            }
        }

        #endregion // Runtime Properties



        #region Overrides of ViewModelBase

        public override string[] ViewModelPropertyNames
        {
            get { return null; }
        }

        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            propertyIsValid = true;
            return true;
        }

        protected override bool DoTryCommitPropertyValue(string propertyName)
        {
            return true;
        }

        #endregion



        #region DocumentContext Implementation

        protected virtual void OnContentSetting(DependencyObject currentContent, DependencyObject proposedContent)
        {
            // Default implementation: Do nothing
        }

        protected virtual void OnContentSet(DependencyObject oldContent, DependencyObject newContent)
        {
            // Default implementation: Do nothing
        }


        protected virtual void OnPrintLayoutSetting(PrintLayout currentPrintLayout, PrintLayout proposedPrintLayout)
        {
            // Default implementation: Do nothing
        }

        protected virtual void OnPrintLayoutSet(PrintLayout oldPrintLayout, PrintLayout newPrintLayout)
        {
            // Default implementation: Do nothing
        }

        protected virtual void OnInitialize(PrintSection printSection)
        {
            // Set page sizes if available
            if (printSection != null)
            {
                var pageSize = printSection.PageDimensions;
                var pageMargin = printSection.PageMargins;

                this.SetPageProperties(pageSize.Width, pageSize.Height, pageMargin);

                this.Title = printSection.Title;
            }
        }


        protected abstract void DoFillContent();

        public abstract bool IsPrintSectionRequired { get; }

        public abstract bool IsPrintLayoutRequired { get; }


        #endregion // DocumentContext Implementation


    }
}
