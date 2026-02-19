using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Printing;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using ForeSite.CMF.AccessControl;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using Microsoft.Win32;
using Resolv.CMF;

//TODO: Move to a final/ correct/ preferred namespace
namespace ForeSite.Presentation.Printing
{
    public enum DrawingOutputScaleMode : int
    {
        UseFriendlyScale = 1,
        UseLargestScale = 2
    }

    /*
    public sealed class ShedDesignerPrintSettings : PrintSettings
    {
        public static string RegistryKey = "Software\\YLSM\\ForeSite\\ShedDesignerPrintSettings";
        public static string LayoutKeyName = "Layout";
        public static string ShowNotForSubmissionWatermarkKeyName = "ShowNotForSubmission";
        public static string ShowColorElevationsKeyName = "ShowColorElevations";
        public static string DrawingOutputScaleModeKeyName = "DrawingOutputScaleMode";
        //public new static bool LandscapeKeyDefault = true;

        #region Field Declarations

        private ObservableCollection<Layout> _layoutsAvailable;
        private Layout _layout;


        #endregion // Field Declarations


        #region Constructors

        public ShedDesignerPrintSettings()
            : base(RegistryKey)
        {
            Initialize();
        }

        #endregion // Constructors




        #region Public Properties

        private bool _showNotForSubmissionWatermark;
        private bool _showColorElevations;
        private string _layoutName;

        private bool _showNotForSubmissionWatermarkIsUserEditable;


        /// <summary>
        /// FALSE if the Show Not for Submission Watermark option is not user editable and is forced on
        /// </summary>
        public bool ShowNotForSubmissionWatermarkIsUserEditable
        {
            get { return _showNotForSubmissionWatermarkIsUserEditable; }
            set
            {
                bool changed = (_showNotForSubmissionWatermarkIsUserEditable != value);

                _showNotForSubmissionWatermarkIsUserEditable = value;

                if (!_showNotForSubmissionWatermarkIsUserEditable)
                {
                    this.ShowNotForSubmissionWatermark = true;
                }

                if (changed)
                {
                    OnPropertyChanged("ShowNotForSubmissionWatermarkIsUserEditable");
                }
            }
        }

        public bool ShowNotForSubmissionWatermark
        {
            get { return _showNotForSubmissionWatermark; }
            set
            {
                if (_showNotForSubmissionWatermark == value)
                    return;

                _showNotForSubmissionWatermark = value;

                if (_showNotForSubmissionWatermark)
                    this.PlanWatermarkText = "Not for Council Submission";
                else
                    this.PlanWatermarkText = this.PlanWatermarkTextCustom;

                this.OnPropertyChanged("ShowNotForSubmissionWatermark");
            }
        }


        public string PlanWatermarkText { get; set; }

        public string PlanWatermarkTextCustom { get; set; }


        
        public bool ShowColorElevations
        {
            get { return _showColorElevations; }
            set
            {
                if (_showColorElevations == value)
                    return;

                _showColorElevations = value;

                this.OnPropertyChanged("ShowColorElevations");
            }
        }


        public bool ScaleModeIsFriendlyScale
        {
            get { return this.ScaleMode == DrawingOutputScaleMode.UseFriendlyScale; }
            set
            {
                this.ScaleMode = (value) ? DrawingOutputScaleMode.UseFriendlyScale : DrawingOutputScaleMode.UseLargestScale;
            }
        }

        public bool ScaleModeIsLargestScale
        {
            get { return this.ScaleMode == DrawingOutputScaleMode.UseLargestScale; }
            set
            {
                this.ScaleMode = (value) ? DrawingOutputScaleMode.UseLargestScale : DrawingOutputScaleMode.UseFriendlyScale;
            }
        }


        private DrawingOutputScaleMode _scaleMode;
        public DrawingOutputScaleMode ScaleMode
        {
            get { return _scaleMode; }
            set
            {
                if (_scaleMode == value)
                    return;

                _scaleMode = value;

                OnPropertyChanged("ScaleMode");
                OnPropertyChanged("ScaleModeIsLargestScale");
                OnPropertyChanged("ScaleModeIsFriendlyScale");
            }
        }





        public ObservableCollection<Layout> LayoutsAvailable
        {
            get
            {
                // STEP 1: Initialise layouts available
                    if (_layoutsAvailable == null)
                    {
                        // Initialise Variables
                            _layoutsAvailable = new ObservableCollection<Layout>();
                            Type layoutType = typeof(Layout);
                            Assembly asm = Assembly.GetExecutingAssembly();

                        // 1a) Get all defined layout classes, by using .net reflection. Place 
                        //     found layouts into  sorted-list, sorted by number of pages and 
                        //     then name.
                            SortedList<string, Layout> layouts = new SortedList<string, Layout>();
                            foreach (Type type in asm.GetTypes())
                            {
                                if (type.IsSubclassOf(layoutType))
                                {
                                    Layout layout = (Layout)Activator.CreateInstance(type);
                                    layouts.Add(String.Format("{0:00000}", layout.PageCount) + "_" + layout.Name, layout);
                                }
                            }

                        // 1b) THROW an error if there are no layout templates
                            if (layouts.Count == 0)
                                throw new Exception("No layout templates found!");

                        // 1c) Populate LayoutStyles collection, in order
                            foreach (Layout layout in layouts.Values)
                            {
                                _layoutsAvailable.Add(layout);
                            }

                        //CurrentLayout = _layoutStyles[0];
                    }
                
                return _layoutsAvailable;
            }
        }

        #endregion // Public Properties


        protected override void DoLoadSettings(RegistryKey key)
        {
            base.DoLoadSettings(key);

            // PROPERTY: LayoutName
            this.LayoutName = (string) (key.GetValue(LayoutKeyName, ""));

            // PROPERTY: ShowNotForSubmissionWatermark
            this.ShowNotForSubmissionWatermark = Resolv.Extensions.System.Converters.ToBool(key.GetValue(ShowNotForSubmissionWatermarkKeyName, true));

            // PROPERTY: ShowColorElevations
            this.ShowColorElevations = Resolv.Extensions.System.Converters.ToBool(key.GetValue(ShowColorElevationsKeyName, true));

            // PROPERTY: DrawingOutputScaleMode
            this.ScaleMode = (DrawingOutputScaleMode)Resolv.Extensions.System.Converters.ToInt32(key.GetValue(DrawingOutputScaleModeKeyName, DrawingOutputScaleMode.UseFriendlyScale));
        }


        // TODO: Replace this with public SaveSettings and protected SaveSettings(RegistryKey)
        public void SaveRegistrySettings()
        {
            RegistryKey key;
            try
            {
                key = Registry.CurrentUser.CreateSubKey(ShedDesignerPrintSettings.RegistryKey, RegistryKeyPermissionCheck.ReadWriteSubTree);
            }
            catch (Exception)
            {
                throw new Exception("Can not get valid value for Registry Key");
            }

            base.DoSaveSettings(key);
            if (key != null)
            {
                // PROPERTY: LayoutName
                //key.SetValue(LayoutKeyName, this.Layout.Name);

                // PROPERTY: ShowNotForSubmissionWatermark
                key.SetValue(ShowNotForSubmissionWatermarkKeyName, this.ShowNotForSubmissionWatermark);

                // PROPERTY: ShowColorElevations
                key.SetValue(ShowColorElevationsKeyName, this.ShowColorElevations);

                // PROPERTY: DrawingOutputScaleMode
                key.SetValue(DrawingOutputScaleModeKeyName, (int)this.ScaleMode);

                key.Close();
            }
            else
            {
                throw new Exception("Can not get valid value for Registry Key");
            }
        }

        //public override void Print()
        //{
        //    PrintDialog dialog = new PrintDialog();
        //    if (dialog != null)
        //    {
        //        dialog.PrintQueue = Printer;
        //        dialog.PrintDocument(this.OutputDocument.DocumentPaginator, "ForeSite Building Drawing");
        //    }
        //}

        public void PrepareForPrinting(BuildingDesignEnvironment environment)
        {

            //Printer.UserPrintTicket.PageMediaSize = PageMediaDescription.Size;
            //Printer.UserPrintTicket.PageOrientation = this.PageOrientation;

            //Printer.UserPrintTicket.CopyCount = Copies;
            //if (Copies > 1)
            //{
            //    if (Collate)
            //        Printer.UserPrintTicket.Collation = Collation.Collated;
            //    else
            //        Printer.UserPrintTicket.Collation = Collation.Uncollated;
            //}

            Double pageW;
            Double pageH;
            if (Printer.UserPrintTicket.PageOrientation == System.Printing.PageOrientation.Portrait)
            {
                pageW = (double)(PageMediaDescription.Size.Width);
                pageH = (double)(PageMediaDescription.Size.Height);
            }
            else
            {
                pageW = (double)(PageMediaDescription.Size.Height);
                pageH = (double)(PageMediaDescription.Size.Width);
            }

            // Prevent strangeness when previewing several times with different page 
            // sizes by instantiating fresh FixedDocument template object
            //Layout.TemplateLoad();
            Layout.SetPageSize(pageW, pageH);

            // Apply user-selected options to layout
            Layout.PlanWatermarkText = this.PlanWatermarkText;
            Layout.ElevationDrawingMode = this.ShowColorElevations ? DrawingMode.FilledDrawing : DrawingMode.LineDrawing;
            Layout.ScaleMode = this.ScaleMode;

            // Connect layout to building design
            Layout.SetEnvironment(environment);

            this._outputDocument = null;
            AppendDocument(ref this._outputDocument, Layout.Template);
            //this.GetWallFramingDiagrams();

        }


        public void RefreshSettingsFromUserSession(BuildingDesignEnvironment environment)
        {
            bool watermarkOverrideAllowed = false;

            // STEP 1: Get building domain
                if (environment != null && environment.Building != null && environment.Building.Domain != null)
                {
                    watermarkOverrideAllowed = (environment.CurrentUser.HasPermission(environment.Building.Domain, Permissions.UiOverrideNotForSubmissionWatermark));
                }

            // STEP 2: Apply options
                this.ShowNotForSubmissionWatermarkIsUserEditable = watermarkOverrideAllowed;
        }




        #region Test Code

        public void GetWallFramingDiagrams()
        {
            Double pageW;
            Double pageH;
            //if (Printer.UserPrintTicket.PageOrientation == System.Printing.PageOrientation.Portrait)
            //{
            //    pageW = (double)(PageMediaDescription.Size.Width);
            //    pageH = (double)(PageMediaDescription.Size.Height);
            //}
            //else
            //{
            //    pageW = (double)(PageMediaDescription.Size.Height);
            //    pageH = (double)(PageMediaDescription.Size.Width);
            //}
            pageW = 8.27 * 96;
            pageH = 11.69 * 96;

            FixedDocument result = new FixedDocument();
            result.DocumentPaginator.PageSize = new Size(pageW, pageH);

            for (int i = 0; i < 3; i++)
            {
                PageContent template = (PageContent)Layout.LoadTemplate("/Resources/Printing/Layout_WallDiagram.xaml");


            //PageWidth = width;
            //PageHeight = height;
            //_printableWidth = width - _pageMargin.Left - _pageMargin.Right;
            //_printableHeight = height - _pageMargin.Top - _pageMargin.Bottom;

                AppendPage(ref result, template);
            }

            InitializePages(result, pageW, pageH);
            AppendDocument(ref _outputDocument, result);
        }


        public void InitializePages(FixedDocument document, double pageWidth, double pageHeight)
        {
            Thickness pageMargin = new Thickness(20);



            //PageWidth = width;
            //PageHeight = height;
            double printableWidth = pageWidth - pageMargin.Left - pageMargin.Right;
            double printableHeight = pageHeight - pageMargin.Top - pageMargin.Bottom;

            foreach (PageContent pc in document.Pages)
            {
                FixedPage page = pc.GetPageRoot(false);

                foreach (UIElement el in page.Children)
                {
                    if (el is FrameworkElement)
                    {
                        FrameworkElement fel = (FrameworkElement)el;

                        if ((fel.Tag != null) && (fel.Tag.ToString().ToLower() == "printablearea"))
                        {
                            FixedPage.SetTop(fel, 0);
                            FixedPage.SetLeft(fel, 0);

                            //FixedPage.SetBottom(el, 0);
                            //FixedPage.SetRight(el, 0);

                            fel.Width = printableWidth;
                            fel.Height = printableHeight;

                            fel.InvalidateMeasure();
                            //fel.UpdateLayout();
                        }
                    }

                }

                // Update layout of page
                page.Width = pageWidth;
                page.Height = pageHeight;
                page.Margin = pageMargin;

                Size pageSize = new Size(page.Width, page.Height);

                page.Measure(pageSize);
                page.Arrange(new Rect(new Point(), pageSize));
                page.UpdateLayout();
            }
        }



        private FixedDocumentSequence _outputDocument;
        public FixedDocumentSequence OutputDocument
        {
            get { return _outputDocument; }
            private set { _outputDocument = value; }
        }


        public static void AppendDocument(ref FixedDocumentSequence target, FixedDocument document)
        {
            if (target == null)
            {
                target = new FixedDocumentSequence();
            }

            if (document == null)
                return;

            var reference = new DocumentReference();
            reference.SetDocument(document);
            target.References.Add(reference);
        }

        public static void AppendPage(ref FixedDocument target, PageContent page)
        {
            if (target == null)
            {
                target = new FixedDocument();
            }

            target.Pages.Add(page);
        }

        #endregion // Test Code
    }

    */
}
