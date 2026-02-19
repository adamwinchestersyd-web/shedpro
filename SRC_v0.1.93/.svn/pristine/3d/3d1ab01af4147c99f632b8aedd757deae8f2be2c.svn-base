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
    public interface IDocumentContext : IDocumentContentContext
    {
        FixedDocument Document { get; }
    }


    /// <summary>
    /// This class is used for implementations of OutputDocument generation. Implementations that use XAML 
    /// page templates can bind those templates (or rather, the documents created by instantiating those 
    /// templates) to a DocumentContext implementation.
    /// </summary>
    public abstract class DocumentContext<TModel> : DocumentContentContext<TModel>, IDocumentContext 
        where TModel : class
    {
        #region Constructors

        protected DocumentContext(TModel model, FixedDocument document, PrintSection printSection = null, PrintLayout printLayout = null, bool initializeContext = false, bool fillContent = false) 
            : base(model, document, printSection, printLayout, initializeContext, fillContent)
        {
        }

        #endregion // Constructors



        #region Public Methods


        /// <summary>
        /// Refresh WPF data bindings in the specified document
        /// </summary>
        public override void RefreshBindings()
        {
            // NOTE: This code taken from
            // http://www.bradcurtis.com/document-and-report-generation-using-xaml-wpf-data-binding-and-xps/

            // Set data context to this DocumentContext object
            this.Document.DataContext = this;

            // We need to give the binding infrastructure a push as we
            // are operating outside of the intended use of WPF
            var dispatcher = Dispatcher.CurrentDispatcher;
            dispatcher.Invoke(DispatcherPriority.SystemIdle,
                               new DispatcherOperationCallback(delegate { return null; }),
                               null);
        }

        #endregion // Public Methods


        #region Runtime Proprties

        


        /// <summary>
        /// Gets the document that this DocumentContext controls
        /// </summary>
        public FixedDocument Document
        {
            get { return Resolv.Extensions.System.Converters.CastTo<FixedDocument>(this.Content); }
        }


        #endregion // Runtime Properties




        #region DocumentContext Implementation

        protected override void OnContentSetting(DependencyObject currentContent, DependencyObject proposedContent)
        {
            // STEP 1: Validate argument
                FixedDocument document = proposedContent as FixedDocument;
                if (document == null && proposedContent != null)
                {
                    throw new ArgumentException("DocumentContext.Content must be a FixedDocument");
                }

            // STEP 2: Delegate to base functionality
                base.OnContentSetting(currentContent, proposedContent);

            // STEP 3: Call document specific overload
                var currentDocument = Resolv.Extensions.System.Converters.CastTo<FixedDocument>(currentContent, ensureNonNull: false);
                this.OnDocumentSetting(currentDocument, document);
        }

        protected override void OnContentSet(DependencyObject oldContent, DependencyObject newContent)
        {
            // STEP 1: Call base functionality
            base.OnContentSet(oldContent, newContent);

            // STEP 2: Call document-specific overload
                var oldDocument = Resolv.Extensions.System.Converters.CastTo<FixedDocument>(oldContent, ensureNonNull: false);
                var newDocument = Resolv.Extensions.System.Converters.CastTo<FixedDocument>(newContent, ensureNonNull: false);

                this.OnDocumentSet(oldDocument, newDocument);
        }


        protected virtual void OnDocumentSetting(FixedDocument currentDocument, FixedDocument proposedDocument)
        {
            // Default implementation: Do nothing
        }

        protected virtual void OnDocumentSet(FixedDocument oldDocument, FixedDocument newDocument)
        {
            // Default implementation: Do nothing
        }

        #endregion // DocumentContext Implementation




        protected void SetDocumentPagesProperties()
        {
            // STEP 1: Ensure all pages' data bindings are up to date. This may be important 
            //         if the page content (from the template) uses bindings to position 
            //         controls
                this.OnPropertyChanged(PageHeightPropertyName);
                this.OnPropertyChanged(PageWidthPropertyName);
                this.OnPropertyChanged(PageMarginPropertyName);
                this.OnPropertyChanged(PrintableHeightPropertyName);
                this.OnPropertyChanged(PrintableWidthPropertyName);
                this.RefreshBindings();

            // STEP 2: Apply page sizes to pages in document and refresh bindings so that 
            //         controls bound to PageWidth/PrintableWidth/PageHeight/PrintableHeight 
            //         etc will resize
                foreach (PageContent pc in this.Document.Pages)
                {
                    this.SetDocumentPageProperties(pc);
                }
        }

        protected void SetDocumentPageProperties(PageContent pageContent)
        {
            FixedPage page = pageContent.GetPageRoot(false);
            this.SetDocumentPageProperties(page);
        }


        protected void SetDocumentPageProperties(FixedPage page)
        {
            if (page == null)
                return;

            foreach (UIElement el in page.Children)
            {
                if (el is FrameworkElement)
                {
                    FrameworkElement fel = (FrameworkElement)el;

                    if ((fel.Tag != null) && (fel.Tag.ToString().ToLower() == "pagesize"))
                    {
                        FixedPage.SetTop(fel, 0);
                        FixedPage.SetLeft(fel, 0);
                        /*
                        FixedPage.SetBottom(el, 0);
                        FixedPage.SetRight(el, 0);
                         */
                        fel.Width = this.PrintableWidth;
                        fel.Height = this.PrintableHeight;

                        fel.InvalidateMeasure();
                        //fel.UpdateLayout();
                    }
                }

            }

            // Update layout of page
            page.Width = this.PageWidth;
            page.Height = this.PageHeight;
            page.Margin = this.PageMargin;

            //Size pageSize = this.Document.DocumentPaginator.PageSize;
            Size pageSize = new Size(this.PageWidth, this.PageHeight);

            page.Measure(pageSize);
            page.Arrange(new Rect(new Point(), pageSize));
            page.UpdateLayout();
        }
    }
}
