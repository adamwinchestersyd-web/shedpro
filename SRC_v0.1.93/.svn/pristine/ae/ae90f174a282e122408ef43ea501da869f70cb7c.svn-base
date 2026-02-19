using System;
using System.Globalization;
using System.Printing;
using System.Linq;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Printing.Interop;
using System.Windows;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using Microsoft.Win32;
using System.Diagnostics;
using Resolv.Extensions.System;
using Resolv.WPF;
using Resolv.WPF.MVVM;
using Resolv.WPF.Printing;

//TODO: Move to a final/ correct/ preferred namespace
namespace ForeSite.Presentation.Printing
{
    #region Supporting Types




    #endregion // Supporting Types


    /// <summary>
    /// Base class for Application print settings. Contains functionality to save and 
    /// restore print settings to persistent storage (the registry).
    /// </summary>
    public class PrintSettings : ViewModelBase
    {
        #region static fields

        private const string C_PROPNAME_Printer = "Printer";

        private const string C_PROPNAME_PrintersAvailable = "PrintersAvailable";
        private const string C_PROPNAME_PageOrientation = "PageOrientation";
        private const string C_PROPNAME_PageMediaSize = "PageMediaSize";
        private const string C_PROPNAME_CopyCount = "CopyCount";
        private const string C_PROPNAME_Collation = "Collation";
        private const string C_PROPNAME_OutputColor = "OutputColor";

        private const string C_PROPNAME_PrinterName = "PrinterName";
        private const string C_PROPNAME_PageMediaSizeName = "PageMediaSizeName";
        
        // Derived Properties
        private const string C_PROPNAME_PageMediaDescription = "PageMediaDescription";
        private const string C_PROPNAME_IsCollated = "IsCollated";
        private const string C_PROPNAME_IsLandscapeOrientation = "IsLandscapeOrientation";
        private const string C_PROPNAME_IsPortraitOrientation = "IsPortraitOrientation";

        private const int CopiesKeyDefault = 1;
        private const bool CollateKeyDefault = false;
        private const PageMediaSizeName MediaSizeKeyDefault = PageMediaSizeName.Unknown;
        private const PageOrientation PageOrientationKeyDefault = System.Printing.PageOrientation.Unknown;

        //private PrintBatch _parentBatch;

        #endregion

        #region fields

        
        private PrintQueueCollection _printersAvailable;
        private PrintQueue _printer;
        private ObservableCollection<PageMediaDescription> _mediaDescriptionsAvailable;

        private string _settingsBaseRegistryKeyPath;
        //private PrinterSettings _winFormPrinterSettings = new PrinterSettings();

        #endregion


        #region Constructors

        public PrintSettings(RegistryKey settingsBaseRegistryKey)
        {
            // STEP 1: Ensure base registry key exists
                this.SettingsBaseRegistryKey = settingsBaseRegistryKey;

            // STEP 2: Initialise available media sizes
                _mediaDescriptionsAvailable = new ObservableCollection<PageMediaDescription>();

            // STEP 3: Initialise list of printers
                this.RefreshPrintersAvailable();
        }

        #endregion // Constructors



        #region Properties

        ///// <summary>
        ///// Backpointer to parent print batch
        ///// </summary>
        //public PrintBatch ParentBatch
        //{
        //    get { return _parentBatch; }
        //    private set
        //    {
        //        if (value == null)
        //            throw new ArgumentNullException("value", "PrintSettings.ParentBatch cannot be null");
                
        //        _parentBatch = value;
        //    }
        //}

        /// <summary>
        /// Opens and returns a RegistryKey object used to store 
        /// settings for this PrintSection
        /// </summary>
        public RegistryKey SettingsBaseRegistryKey
        {
            get
            {
                return RegistryExtensions.OpenKey(
                    keyName:                this._settingsBaseRegistryKeyPath, 
                    autoCreate:             true,
                    requiredPermissions:    RegistryKeyPermissionCheck.ReadWriteSubTree,
                    raiseExceptions:        true
                );
            }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "PrintSettings.SettingsBaseRegistryKey cannot be null");

                this.SettingsBaseRegistryKeyPath = value.Name;
            }
        }

        /// <summary>
        /// Gets or sets the fully qualified name of the registry key used to 
        /// store these settings
        /// </summary>
        public string SettingsBaseRegistryKeyPath
        {
            get { return this._settingsBaseRegistryKeyPath; }
            set
            {
                if (String.Equals(this._settingsBaseRegistryKeyPath, value))
                    return;

                this._settingsBaseRegistryKeyPath = value;

                OnPropertyChanged("OptionsBaseRegistryKeyPath");
            }
        }


        public int CopyCount
        {
            get
            {
                return (this.PrintTicket != null && this.PrintTicket.CopyCount != null) 
                    ? this.PrintTicket.CopyCount.Value 
                    : 0;
            }
            set
            {
                if (this.PrintTicket == null)
                    return;


                if (value < 1)
                    value = 1;
                else if (value > 999)
                    value = 999;

                this.PrintTicket.CopyCount = value;

                OnPropertyChanged("CopyCount");
            }
        }

        public Collation Collation
        {
            get
            {
                return (this.PrintTicket != null && this.PrintTicket.Collation != null)
                    ? this.PrintTicket.Collation.Value
                    : Collation.Collated;
            }
            set
            {
                if (this.PrintTicket == null)
                    return;

                this.PrintTicket.Collation = value;

                OnPropertyChanged("Collation");
                OnPropertyChanged("IsCollated");
            }
        }

        public PageMediaSize PageMediaSize
        {
            get
            {
                return (this.PrintTicket != null)
                    ? this.PrintTicket.PageMediaSize
                    : null;
            }
            set
            {
                if (this.PrintTicket == null)
                    return;

                this.PrintTicket.PageMediaSize = value;
            }
        }


        public OutputColor OutputColor
        {
            get
            {
                return (this.PrintTicket != null && this.PrintTicket.OutputColor != null)
                    ? this.PrintTicket.OutputColor.Value
                    : OutputColor.Unknown;
            }
            set
            {
                if (this.PrintTicket == null)
                    return;

                this.PrintTicket.OutputColor = value;
            }
        }


        public bool IsCollated
        {
            get { return (this.Collation == Collation.Collated); }
            set { this.Collation = (value) ? Collation.Collated : Collation.Uncollated; }
        }






        public PrintQueueCollection PrintersAvailable
        {
            get
            {
                if (this._printersAvailable == null)
                {
                    this.RefreshPrintersAvailable();
                }
                
                return _printersAvailable;
            }
            set
            {
                if (_printersAvailable == value)
                    return;

                this._printersAvailable = value;

                OnPropertyChanged(C_PROPNAME_PrintersAvailable);
            }
        }

        protected void RefreshPrintersAvailable()
        {
            this.PrintersAvailable = new PrintServer().GetPrintQueues(
                                new[] { EnumeratedPrintQueueTypes.Local, EnumeratedPrintQueueTypes.Connections }
                            );
        }


        /// <summary>
        /// Gets / Sets the printer to use for the print job
        /// </summary>
        public virtual PrintQueue Printer
        {
            get { return _printer; }
            set
            {
                if (_printer == value)
                    return;

                var oldPrinter = _printer;
                _printer = value;

                OnPrinterChanged(oldPrinter, _printer);

                OnPropertyChanged(C_PROPNAME_Printer);
            }
        }


        public virtual PrintTicket PrintTicket
        {
            get { return (this.Printer != null) ? this.Printer.UserPrintTicket : null; }
        }



        protected virtual void OnPrinterChanged(PrintQueue oldPrinter, PrintQueue printer)
        {
            // Initialise working variables
                var oldPrintTicket = (oldPrinter != null) ? oldPrinter.UserPrintTicket : null;
                var newPrintTicket = (printer != null) ? printer.UserPrintTicket : null;

                // Temporary holding variables for settings that should 
                // persist across changes of printer
                PageMediaSize prevMediaSize = null;
                PageOrientation? prevOrientation = null;
                int? prevCopyCount = null;
                Collation? prevCollation = null;
                OutputColor? outputColor = null;

            // STEP 1: Get settings from previous printer (if possible)
                if (oldPrintTicket != null)
                {
                    prevMediaSize = oldPrintTicket.PageMediaSize;
                    prevOrientation = oldPrintTicket.PageOrientation;
                    prevCopyCount = oldPrintTicket.CopyCount;
                    prevCollation = oldPrintTicket.Collation;
                    outputColor = oldPrintTicket.OutputColor;
                }

            // STEP 2: Apply "persisted" settings from previous printer
                // 2a) Refresh list of available page sizes, and attempt to persist media size selection
                    this.RefreshMediaTypes(null, null, prevMediaSize);

                // 2b) Persist other settings ...
                    if (prevMediaSize != null)
                        this.PageMediaSize = prevMediaSize;

                    if (prevOrientation != null)
                        this.PageOrientation = prevOrientation;

                    if (prevCopyCount != null)
                        this.CopyCount = prevCopyCount.Value;

                    if (prevCollation != null)
                        this.Collation = prevCollation.Value;

                    if (outputColor != null)
                        this.OutputColor = outputColor.Value;

            // STEP 3: Broadcast wholesale changes to all PrintTicket-dependent properties (to 
            //         notify bound UI controls to update)
                OnPrintTicketChanged(oldPrintTicket, newPrintTicket);
        }



        /// <summary>
        /// Called when all properties change, or the Printer.UserPrintTicket property is re-assigned
        /// </summary>
        void OnPrintTicketChanged(PrintTicket oldTicket, PrintTicket ticket)
        {
            // STEP 1: Subscribe / Unsubscribe to events from previous and new 
            //         ("active") print tickets.
                if (oldTicket != null)
                    oldTicket.PropertyChanged -= this.OnPrintTicketPropertyChanged;

                if (ticket != null)
                    ticket.PropertyChanged += this.OnPrintTicketPropertyChanged;

            // STEP 2: Broadcast property change notifications for all 
            //         PrintTicket-sourced properties.
                OnPrintTicketPropertyChanged(ticket, new PropertyChangedEventArgs("PageMediaSize"));
                OnPrintTicketPropertyChanged(ticket, new PropertyChangedEventArgs("PageOrientation"));
                OnPrintTicketPropertyChanged(ticket, new PropertyChangedEventArgs("Collation"));
                OnPrintTicketPropertyChanged(ticket, new PropertyChangedEventArgs("CopyCount"));
                OnPrintTicketPropertyChanged(ticket, new PropertyChangedEventArgs("OutputColor"));
        }

        /// <summary>
        /// "Bubble" property change notifications from underlying print ticket
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnPrintTicketPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "PageOrientation":
                    OnPropertyChanged(e.PropertyName);
                    OnPropertyChanged(C_PROPNAME_IsLandscapeOrientation);
                    OnPropertyChanged(C_PROPNAME_IsPortraitOrientation);
                    break;

                case "PageMediaSize":
                    OnPropertyChanged(e.PropertyName);
                    OnPropertyChanged(C_PROPNAME_PageMediaSizeName);
                    OnPropertyChanged(C_PROPNAME_PageMediaDescription);
                    break;

                case "Collation":
                    OnPropertyChanged(e.PropertyName);
                    OnPropertyChanged(C_PROPNAME_IsCollated);
                    break;

                case "CopyCount":
                case "OutputColor":
                    OnPropertyChanged(e.PropertyName);
                    break;

            }
        }






        /// <summary>
        /// Page Sizes available (with descriptive wrappers)
        /// </summary>
        public ObservableCollection<PageMediaDescription> PageMediaDescriptionsAvailable
        {
            get { return this._mediaDescriptionsAvailable; }
        }




        /// <summary>
        /// Returns information about the selected media type (size and it's friendly 
        /// description)
        /// </summary>
        public PageMediaDescription PageMediaDescription
        {
            get
            {
                if (this.PrintTicket == null)
                    return null;

                var mediaSize = this.PrintTicket.PageMediaSize;
                return this.PageMediaDescriptionsAvailable.FirstOrDefault(item => item.Equals(mediaSize));
            }
            set
            {
                if (this.PrintTicket == null)
                    return;

                this.PrintTicket.PageMediaSize = (value != null) ? value.Size : null;
            }
        }


        public PageMediaSizeName PageMediaSizeName
        {
            get
            {
                if (this.PrintTicket == null)
                    return PageMediaSizeName.Unknown;

                var mediaSize = this.PrintTicket.PageMediaSize;
                return (mediaSize != null && (mediaSize.PageMediaSizeName != null))
                           ? mediaSize.PageMediaSizeName.Value
                           : PageMediaSizeName.Unknown;
            }
            set
            {
                PageMediaDescription pageMediaDescription = PageMediaDescriptionsAvailable.FirstOrDefault(item => item.Size.PageMediaSizeName == value);
                this.PageMediaDescription = pageMediaDescription;

            }
        }


        public PageOrientation? PageOrientation
        {
            get { return this.PrintTicket.PageOrientation; }
            set
            {

                if (this.PrintTicket.PageOrientation == value)
                    return;

                this.PrintTicket.PageOrientation = value;

                this.OnPropertyChanged(C_PROPNAME_PageOrientation);
                this.OnPropertyChanged(C_PROPNAME_IsLandscapeOrientation);
                this.OnPropertyChanged(C_PROPNAME_IsPortraitOrientation);
            }
        }



        #endregion


        public void LoadSettings()
        {
            using (var registryKey = this.SettingsBaseRegistryKey)
            {
                this.LoadSettings(registryKey);
            }
        }
        public void LoadSettings(RegistryKey settingsBaseRegistryKey)
        {
            if (settingsBaseRegistryKey == null)
                throw new ArgumentNullException("settingsBaseRegistryKey");

            this.DoLoadSettings(settingsBaseRegistryKey);
        }

        public void SaveSettings(RegistryKey settingsBaseRegistryKey)
        {
            if (settingsBaseRegistryKey == null)
                throw new ArgumentNullException("settingsBaseRegistryKey");

            this.DoSaveSettings(settingsBaseRegistryKey);
        }

        public void SaveSettings()
        {
            using (var registryKey = this.SettingsBaseRegistryKey)
            {
                this.SaveSettings(registryKey);
                registryKey.Close();
            }
        }




        /// <summary>
        /// Refreshes the list of available media types, filtering out any that fall outside the 
        /// minimum/maximum sizes allowed for the layout being printed. Also ensures that a media 
        /// type is selected, if possible maintaining the previously selected media type.
        /// </summary>
        /// <param name="minSize"></param>
        /// <param name="maxSize"></param>
        /// <param name="prevMediaSize">
        /// Previously selected media size (e.g. from previous printer). Used to try to preserve 
        /// media size between changes of printer
        /// </param>
        protected void RefreshMediaTypes(Size? minSize, Size? maxSize, PageMediaSize prevMediaSize)
        {
            PageMediaSize newMediaSize = null;
            PageMediaDescription prevMediaDescription = (prevMediaSize != null) ?
                new PageMediaDescription(prevMediaSize)
                : null;

            PageMediaDescriptionsAvailable.Clear();

            if (Printer == null)
                return;

            foreach (PageMediaSize pageMediaSize in Printer.GetPrintCapabilities().PageMediaSizeCapability)
            {
                if ((minSize.HasValue) && (pageMediaSize.Width < minSize.Value.Width || pageMediaSize.Height < minSize.Value.Height))
                    continue;

                if ((maxSize.HasValue) && (pageMediaSize.Width > maxSize.Value.Width || pageMediaSize.Height > maxSize.Value.Height))
                    continue;

                var item = new PageMediaDescription(pageMediaSize);
                PageMediaDescriptionsAvailable.Add(item);

                // If the current layout accepts the previously selected media size, then 
                // select it for this layout too.
                if (
                        (prevMediaDescription != null) &&
                        prevMediaDescription.Equals(pageMediaSize)
                    )
                    newMediaSize = pageMediaSize;
            }

            if (PageMediaDescriptionsAvailable.Count == 0)
                throw new Exception("No valid media size found!"); //TODO - changed to a warning popup

            // If the current-selected media type is no longer a valid choice, select the 
            // first media type from the list of valid items.
            if ((newMediaSize == null) && (this.PageMediaDescriptionsAvailable.Count > 0))
            {
                newMediaSize = PageMediaDescriptionsAvailable[0].Size;
            }

            this.PageMediaSize = newMediaSize;
        }



        protected virtual void DoLoadSettings(RegistryKey key)
        {
            // PROPERTY: Printer
                var printerName = (string) (key.GetValue(C_PROPNAME_PrinterName, null));
                foreach (PrintQueue printer in this.PrintersAvailable)
                {
                    if (String.Compare(printerName, printer.FullName, StringComparison.InvariantCultureIgnoreCase) == 0)
                    {
                        Printer = printer;
                        break;
                    }
                }

                if (Printer == null)
                {
                    //No saved  or default settings, or saved settings are no longer valid due to printers being removed etc.
                    Printer = this.PrintersAvailable.ElementAt(0);
                }

            // PROPERTY: Page Size
                var mediaSizeName = (PageMediaSizeName) (key.GetValue(C_PROPNAME_PageMediaSizeName, MediaSizeKeyDefault));
                //this.PageMediaSize = mediaSizeName;
                this.PageMediaSizeName = mediaSizeName;

            // PROPERTY: Page Orientation
                var pageOrientation = (PageOrientation)key.GetValue(C_PROPNAME_PageOrientation, (int)System.Printing.PageOrientation.Unknown);
                if (pageOrientation != System.Printing.PageOrientation.Unknown)
                {
                    this.PageOrientation = pageOrientation;
                }

            // PROPERTY: Copies
                // Number of copies
                this.CopyCount = (int)(key.GetValue(C_PROPNAME_CopyCount, CopiesKeyDefault));

            // PROPERTY: Collation
                // Collate the pages - does not need check for invalid values because it can only be true or false
                this.Collation = (Collation)Converters.ToInt32(
                    value:          key.GetValue(C_PROPNAME_Collation, CollateKeyDefault), 
                    nullValue:      (int)Collation.Uncollated,
                    failureValue:   (int)Collation.Uncollated
                );

            // PROPERTY: Colour
                this.OutputColor = (System.Printing.OutputColor)Convert.ToInt32(key.GetValue(C_PROPNAME_OutputColor, (int)System.Printing.OutputColor.Color));

            #region Discard
            //if (PageMediaDescriptionsAvailable.Count > 0)
            //{
            //    foreach (PageMediaDescription dictionaryItem in PageMediaDescriptionsAvailable)
            //    {
            //        if (mediaSizeName == dictionaryItem.Size.PageMediaSizeName)
            //        {
            //            this.PageMediaDescription = dictionaryItem;
            //            break;
            //        }
            //    }

            //    if (this.PageMediaDescription == null)
            //    {
            //        this.PageMediaDescription = PageMediaDescriptionsAvailable.ElementAt(0);
            //    }
            //}
            #endregion // Discard
        }

        protected virtual void DoSaveSettings(RegistryKey key)
        {
            if (key == null)
                throw new Exception("Can not get valid value for Registry Key");

            // PROPERTY: Printer
                key.SetValue(C_PROPNAME_PrinterName, this.Printer.FullName);

            // PROPERTY: Page Size
                key.SetValue(C_PROPNAME_PageMediaSizeName, (int)this.PageMediaSizeName);

            // PROPERTY: Page Orientation
                PageOrientation pageOrientation = this.PageOrientation.HasValue
                                                      ? this.PageOrientation.Value
                                                      : System.Printing.PageOrientation.Unknown;
                key.SetValue(C_PROPNAME_PageOrientation, (int)pageOrientation);

            // PROPERTY: Copies
                key.SetValue(C_PROPNAME_CopyCount, this.CopyCount);

            // PROPERTY: Collation
                key.SetValue(C_PROPNAME_Collation, (int)this.Collation);

            // PROPERTY: Colour
                key.SetValue(C_PROPNAME_OutputColor, (int)this.OutputColor);
        }


        #region ViewModelBase Implementation

        protected override bool DoTryCommitPropertyValue(string propertyName)
        {
            // All properties are instantly committed
            return true;
        }

        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            switch (propertyName)
            {
                case C_PROPNAME_PrintersAvailable:
                    propertyIsValid = !this.PrintersAvailable.Any();
                    if (!propertyIsValid)
                    {
                        this.ValidationErrors.AddError(C_PROPNAME_PrintersAvailable, "ERR_NOPRINTERSAVAILABLE", "There are no printers configured on your system.");
                    }
                    return true;


                case C_PROPNAME_Printer:
                    propertyIsValid = this.Printer != null;
                    if (!propertyIsValid)
                    {
                        this.ValidationErrors.AddError(C_PROPNAME_Printer, "ERR_NOPRINTERSELECTED", "You must select a printer");
                    }
                    return true;


                case C_PROPNAME_PageMediaSize:
                case C_PROPNAME_PageOrientation:
                case C_PROPNAME_CopyCount:
                case C_PROPNAME_Collation:
                case C_PROPNAME_IsLandscapeOrientation:
                case C_PROPNAME_IsPortraitOrientation:
                case C_PROPNAME_OutputColor:
                    propertyIsValid = true;
                    return true;

                default:
                    propertyIsValid = true;
                    return true;
            }
        }

        public override string[] ViewModelPropertyNames
        {
            get
            {
                return new string[]
                           {
                               C_PROPNAME_PrintersAvailable,
                               C_PROPNAME_Printer,

                               C_PROPNAME_PageMediaSize,
                               C_PROPNAME_PageOrientation,
                               C_PROPNAME_CopyCount,
                               C_PROPNAME_Collation,
                               C_PROPNAME_IsLandscapeOrientation,
                               C_PROPNAME_IsPortraitOrientation,
                               C_PROPNAME_OutputColor
                           };


            }
        }

        #endregion // ViewModelBase Implementation



        #region Advanced Properties Dialog Display

        [DllImport(
            "winspool.Drv",
            EntryPoint = "DocumentPropertiesW",
            SetLastError = true,
            ExactSpelling = true,
            CallingConvention = CallingConvention.StdCall
        )]
        static extern int DocumentProperties(
            IntPtr hwnd,
            IntPtr hPrinter,
            [MarshalAs(UnmanagedType.LPWStr)] string pDeviceName,
            IntPtr pDevModeOutput,
            IntPtr pDevModeInput,
            int fMode
        );


        public void ShowPrinterConfigDialog(Window window)
        {
            // NOTE: Solution from:
            // http://social.msdn.microsoft.com/Forums/vstudio/en-US/0dc695c1-578d-4da5-8f68-b2a257846c02/advanced-printer-properties-dialog-in-wpf

            if (this.Printer == null)
                return;

            // Get currently selected printer
            var printQueue = this.Printer;
            var oldPrintTicket = this.PrintTicket;

            PrintTicketConverter ptc = new PrintTicketConverter(printQueue.FullName, printQueue.ClientPrintSchemaVersion);

            // Get HWnd for owner window
            IntPtr mainWindowPtr = new WindowInteropHelper(window).Handle;


            byte[] myDevMode = ptc.ConvertPrintTicketToDevMode(printQueue.UserPrintTicket, BaseDevModeType.UserDefault);
            GCHandle pinnedDevMode = GCHandle.Alloc(myDevMode, GCHandleType.Pinned);
            IntPtr pDevMode = pinnedDevMode.AddrOfPinnedObject();

            // Display Print Settings Dialogue
            DocumentProperties(mainWindowPtr, IntPtr.Zero, printQueue.FullName, pDevMode, pDevMode, 14);

            printQueue.UserPrintTicket = ptc.ConvertDevModeToPrintTicket(myDevMode);

            // Cause a refresh of all bound properties on the form by sending 
            // out property change notifications for all properties.
            OnPrintTicketChanged(oldPrintTicket, printQueue.UserPrintTicket);

            pinnedDevMode.Free();
        }


        #endregion // Advanced Properties Dialog Display








        #region DISCARDED CODE

        //protected virtual void AdjustForCompatibleWinFormOrientation()
        //{
        //    if (this.Printer.UserPrintTicket.PageOrientation == PageOrientation.Landscape)
        //    {
        //        Printer.UserPrintTicket.PageOrientation = PageOrientation.Landscape;
        //        this.IsLandscapeOrientation = true;
        //        this.IsPortraitOrientation = false;
        //    }
        //    else
        //    {
        //        Printer.UserPrintTicket.PageOrientation = PageOrientation.Portrait;
        //        this.IsLandscapeOrientation = false;
        //        this.IsPortraitOrientation = true;
        //    }

        //}


        //protected void AdjustForCompatibleWinFormMediaSize()
        //{
        //    PageMediaSizeName name = PrintingEnumMapper.ConvertPaperKindEnumToPaperMediaSizeNameEnum(_winFormPrinterSettings.DefaultPageSettings.PaperSize.Kind);
        //    foreach (PrintMediaSizeDictionaryItem item in MediaSizeDictionary)
        //    {
        //        if (name == item.MediaSize.PageMediaSizeName)
        //        {
        //            this.MediaSize = item;
        //            return;
        //        }
        //    }


        //    if (MediaSize == null)
        //    {
        //        if (MediaSizeDictionary.Count > 0)
        //            this.MediaSize = MediaSizeDictionary[0];
        //    }
        //}

        //private void ConvertPrintQueueSettingsToWinFormPrinterSettings()
        //{
        //    _winFormPrinterSettings.Collate = this.Collate;
        //    _winFormPrinterSettings.Copies = (short)this.Copies; //Gladly we capped the max num copies at 999
        //    switch (Printer.UserPrintTicket.Duplexing)
        //    {
        //        case Duplexing.OneSided:
        //            _winFormPrinterSettings.Duplex = System.Drawing.Printing.Duplex.Simplex;
        //            break;
        //        case Duplexing.Unknown:
        //            _winFormPrinterSettings.Duplex = System.Drawing.Printing.Duplex.Default;
        //            break;
        //        case Duplexing.TwoSidedShortEdge:
        //            _winFormPrinterSettings.Duplex = System.Drawing.Printing.Duplex.Horizontal;
        //            break;
        //        case Duplexing.TwoSidedLongEdge:
        //            _winFormPrinterSettings.Duplex = System.Drawing.Printing.Duplex.Vertical;
        //            break;
        //    }
        //    _winFormPrinterSettings.DefaultPageSettings.Landscape = this.LandscapeOrientation;
        //    //No Color settings in our dialog
        //    PaperKind kind = PrintingEnumMapper.ConvertPaperMediaSizeNameEnumToPaperKindEnum((PageMediaSizeName)MediaSize.MediaSize.PageMediaSizeName);
        //    PaperSize size = new PaperSize();
        //    for (int i = 0; i < _winFormPrinterSettings.PaperSizes.Count; i++)
        //    {
        //        if (kind == _winFormPrinterSettings.PaperSizes[i].Kind)
        //        {
        //            size = _winFormPrinterSettings.PaperSizes[i];
        //            break;
        //        }
        //    }
        //    _winFormPrinterSettings.DefaultPageSettings.PaperSize = size;
        //}

        //YingZ: Because Windows.Forms.PrintDialog.PrinterSettings (System.Drawing.Printing) is 
        //incompatible with System.Printing.PrintDialog properties, we have to do it the hard way
        //by converting the settings ourselves...
        //We probably can't cover all the settings, but I'll make a start on the most basic stuff
        //private void ConvertWinFormPrinterSettingsToPrintQueueSettings()
        //{
        //    this.Collate = _winFormPrinterSettings.Collate;
        //    this.Copies = _winFormPrinterSettings.Copies;

        //    switch (_winFormPrinterSettings.Duplex)
        //    {
        //        case Duplex.Default:
        //        case Duplex.Simplex:
        //            Printer.UserPrintTicket.Duplexing = System.Printing.Duplexing.OneSided;
        //            break;
        //        case Duplex.Horizontal:
        //            Printer.UserPrintTicket.Duplexing = System.Printing.Duplexing.TwoSidedShortEdge;
        //            break;
        //        case Duplex.Vertical:
        //            Printer.UserPrintTicket.Duplexing = System.Printing.Duplexing.TwoSidedLongEdge;
        //            break;
        //    }
        //    if (_winFormPrinterSettings.DefaultPageSettings.Color == true)
        //        Printer.UserPrintTicket.OutputColor = System.Printing.OutputColor.Color;
        //    else
        //        Printer.UserPrintTicket.OutputColor = System.Printing.OutputColor.Monochrome;
        //    //Ignor the PrinterResolution setting for now
        //    //Ignor HardMarginX for now
        //    //Ignor HardMarginY for now

        //    AdjustForCompatibleWinFormOrientation();

        //    //Ignor the landscape angle for now - doesn't seem to be set by the driver and always returns 90 degress.
        //    /*switch (currentPrinterSettings.LandscapeAngle)
        //    {
        //        case 0:
        //            CurrentPrinter.UserPrintTicket.PageOrientation = PageOrientation.Portrait;
        //            _PortraitRadio.IsChecked = true;
        //            _LandscapeRadio.IsChecked = false;
        //            break;

        //        case 90:
        //            CurrentPrinter.UserPrintTicket.PageOrientation = PageOrientation.Landscape;
        //            _PortraitRadio.IsChecked = false;
        //            _LandscapeRadio.IsChecked = true;
        //            break;

        //        case 270:
        //            CurrentPrinter.UserPrintTicket.PageOrientation = PageOrientation.ReverseLandscape;
        //            _PortraitRadio.IsChecked = false;
        //            _LandscapeRadio.IsChecked = true;
        //            break;
        //    }*/
        //    //Ignor Margins for now

        //    //if(CurrentMediaSize == null)
        //    AdjustForCompatibleWinFormMediaSize();

        //    //Ignor PrintableArea for now but this one could be important
        //    //MaximumCopies, some printers like the PDF printer only allows 1 copy max, need to 
        //    //think of a way to convey this to the user.
        //}

        #endregion // DISCARDED CODE


    }

}
