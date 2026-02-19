using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Printing;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Xps;
using System.Windows.Xps.Packaging;
using Microsoft.Win32;
using Resolv.Extensions.System;
using Resolv.WPF.Controls;
using Resolv.WPF.MVVM;

namespace ForeSite.Presentation.Printing
{
    /// <summary>
    /// Represents a set of print sections to be printed as a single unit. This 
    /// may (in future) include routing dissimilar sections to different printers 
    /// (hence this is not a print "job").
    /// </summary>
    public abstract class PrintBatch : ViewModelBase
    {
        private const string C_PROPNAME_DefaultPrintSettings = "DefaultPrintSettings";
        private const string C_PROPNAME_PrintSections = "PrintSections";

        #region Field Declarations

        private ObservableCollection<PrintSection> _printSections;
        private PrintSettings _defaultPrintSettings;

        private bool _isInitialized;

        private string _optionsBaseRegistryKeyPath;

        #endregion // Field Declarations

        /// <summary>
        /// Derived classes must call Initialize last
        /// </summary>
        /// <param name="optionsBaseRegistryKeyPath"></param>
        /// <param name="callInitialize">If derived classes wish to call initialize at the end of 
        /// the chain of constructors then they should pass FALSE for this argument and call 
        /// Initialize in their constructors.</param>
        protected PrintBatch(string optionsBaseRegistryKeyPath, bool callInitialize)
        {
            this.OptionsBaseRegistryKeyPath = optionsBaseRegistryKeyPath;

            if (callInitialize)
            {
                this.Initialize();                
            }
        }



        public PrintSettings DefaultPrintSettings
        {
            get { return _defaultPrintSettings; }
            set
            {
                this.AssignPropertyValue(C_PROPNAME_DefaultPrintSettings, value, ref this._defaultPrintSettings);
            }
        }


        public bool IsInitialized
        {
            get { return _isInitialized; }
            private set
            {
                if (_isInitialized == value)
                    return;

                _isInitialized = value;

                OnPropertyChanged("IsInitialized");
            }
        }


        

        /// <summary>
        /// Gets or sets the path to the base key for storing printer settings
        /// </summary>
        public string OptionsBaseRegistryKeyPath
        {
            get { return _optionsBaseRegistryKeyPath; }
            private set
            {
                if (String.IsNullOrEmpty(value))
                    throw new ArgumentNullException("value", "OptionsBaseRegistryKeyPath must be a valid registry key path in PrintBatch");

                var registryKey = RegistryExtensions.OpenKey(
                    keyName:                value,
                    autoCreate:             true,
                    requiredPermissions:    RegistryKeyPermissionCheck.ReadWriteSubTree,
                    raiseExceptions:        false
                );

                if (registryKey == null) 
                    throw new ArgumentException(String.Format("Cannot open or create registry key for print settings ({0})", value), "value");

                _optionsBaseRegistryKeyPath = registryKey.Name;
            }
        }

        /// <summary>
        /// Opens and returns the base key for storing printer settings
        /// </summary>
        public RegistryKey OptionsBaseRegistryKey
        {
            get
            {
                var registryKey = RegistryExtensions.OpenKey(
                                    keyName:                this._optionsBaseRegistryKeyPath,
                                    autoCreate:             true,
                                    requiredPermissions:    RegistryKeyPermissionCheck.ReadWriteSubTree,
                                    raiseExceptions:        false
                                );

                if (registryKey == null)
                    throw new InvalidOperationException(String.Format("PrintBatch: Cannot open or create registry key for print settings ({0})", this._optionsBaseRegistryKeyPath));

                return registryKey;
            }
        }



        /// <summary>
        /// Opens and returns the base key for storing default printer settings
        /// </summary>
        public RegistryKey DefaultPrintSettingsBaseRegistryKey
        {
            get
            {
                using (var baseKey = this.OptionsBaseRegistryKey)
                {
                    var result = baseKey.CreateSubKey("PrintSettings", RegistryKeyPermissionCheck.ReadWriteSubTree);
                    if (result == null)
                        throw new Exception("PrintBatch: Can not get valid value for Default Print Settings Base Registry Key");

                    return result;
                }
            }
        }


        /// <summary>
        /// Opens and returns the base key for storing print section settings
        /// </summary>
        public RegistryKey PrintSectionsOptionsBaseRegistryKey
        {
            get
            {
                using (var baseKey = this.OptionsBaseRegistryKey)
                {
                    var result = baseKey.CreateSubKey("PrintSections", RegistryKeyPermissionCheck.ReadWriteSubTree);
                    if (result == null)
                        throw new Exception("PrintBatch: Can not get valid value for Print Sections Base Registry Key");

                    return result;
                }
            }
        }

        public ObservableCollection<PrintSection> PrintSections
        {
            get { return _printSections; }
            private set
            {
                AssignPropertyValue(C_PROPNAME_PrintSections, value, ref _printSections);
            }
        }





        /// <summary>
        /// Begins a print operation
        /// </summary>
        public void Print()
        {
            // TEMP CODE: So far attempts to print a single job on multiple page sizes has failed
            this.QueuePrintJobs();
            return;


            //var document = this.GetOutputDocument();


            //PrintDialog dialog = new PrintDialog
            //                         {
            //                             PrintQueue = this.DefaultPrintSettings.Printer,
            //                             PrintTicket = this.DefaultPrintSettings.PrintTicket
            //                         };

            //dialog.PrintDocument(document.DocumentPaginator, this.DoGetPrintBatchTitle());

            //PrintSystemJobInfo job = this.DefaultPrintSettings.Printer.AddJob("Test");
            //var stream = job.JobStream;
            //stream.Close();
            //job.

            var printQueue = this.DefaultPrintSettings.Printer;
            if (printQueue == null)
            {
                MessageBox.Show("There is no printer selected. You must select a printer before trying to print.", "No Printer Selected", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }


            //var printDocument = this.GetOutputDocument();



            //var printJob = printQueue.AddJob(this.DoGetPrintBatchTitle());
            //this.GenerateXps(printJob.JobStream);
            //printJob.JobStream.Close();

            //var xpsWriter = PrintQueue.CreateXpsDocumentWriter(printQueue);
            //xpsWriter.Write(printDocument);


            string xpsPath = this.GenerateXps();

            var printJob = printQueue.AddJob(this.DoGetPrintBatchTitle(), xpsPath, false);


            // EXAMPLE CODE
            //// Create the printer server and print queue objects
            //LocalPrintServer localPrintServer = new LocalPrintServer();
            //PrintQueue defaultPrintQueue = LocalPrintServer.GetDefaultPrintQueue();

            //// Call AddJob
            //PrintSystemJobInfo myPrintJob = defaultPrintQueue.AddJob();

            //// Write a Byte buffer to the JobStream and close the stream
            //Stream myStream = myPrintJob.JobStream;
            //Byte[] myByteBuffer = UnicodeEncoding.Unicode.GetBytes("This is a test string for the print job stream.");
            //myStream.Write(myByteBuffer, 0, myByteBuffer.Length);
            //myStream.Close();


        }


        public int QueuePrintJobs()
        {
            var printQueue = this.DefaultPrintSettings.Printer;
            if (printQueue == null)
            {
                MessageBox.Show("There is no printer selected. You must select a printer before trying to print.", "No Printer Selected", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return 0;
            }


            var documentsInfo = this.GetOutputDocuments(includePrintTickets: true);
            int result = 0;
            foreach (var documentInfo in documentsInfo)
            {
                //PrintSystemJobInfo myPrintJob = printQueue.AddJob(String.Format("{0} - Part {1}", this.DoGetPrintBatchTitle(), result + 1));
                
                //var xpsWriter = PrintQueue.CreateXpsDocumentWriter(printQueue);
                //PrintTicket printTicket = (PrintTicket)document.PrintTicket;
                //printQueue.CurrentJobSettings.Description = String.Format("{0} - Part {1}", this.DoGetPrintBatchTitle(), result + 1);
                //xpsWriter.Write(document, printTicket);

                //string jobTitle = String.Format("{0} - Part {1}", this.DoGetPrintBatchTitle(), result + 1);
                
                PrintDialog dialog = new PrintDialog
                                                     {
                                                         PrintQueue = this.DefaultPrintSettings.Printer,
                                                         PrintTicket = documentInfo.PrintTicket
                                                     };

                dialog.PrintDocument(documentInfo.OutputDocument.DocumentPaginator, documentInfo.Title);

                result++;
            }

            return result;

        }

        public string GenerateXps(string filePath = null)
        {
            // STEP 1: Establish a temp file name
            if (String.IsNullOrEmpty(filePath))
            {
                filePath = Path.GetTempFileName();
            }

            string fileDirectory = Path.GetDirectoryName(filePath);
            if (String.IsNullOrEmpty(fileDirectory))
                throw new ArgumentException("Invalid path for output XPS. Cannot determine directory to write into");

            if (!Directory.Exists(fileDirectory))
            {
                throw new ArgumentException("Invalid directory in output XPS path. Directory does not exist");
            }

            using (var fileStream = File.Open(filePath, FileMode.OpenOrCreate))
            {
                this.GenerateXps(fileStream);
            }

            return filePath;
        }

        public void GenerateXps(Stream outputStream)
        {
            using (var package = Package.Open(outputStream, FileMode.OpenOrCreate))
            {
                using (var xpsDoc = new XpsDocument(package, CompressionOption.Normal))
                {
                    XpsDocumentWriter xpsWriter = XpsDocument.CreateXpsDocumentWriter(xpsDoc);

                    // xps documents are built using fixed document sequences
                    //var fixedDocSeq = new FixedDocumentSequence();
                    //var docRef = new DocumentReference();
                    //docRef.BeginInit();
                    //docRef.SetDocument(fixedDoc);
                    //docRef.EndInit();
                    //((IAddChild)fixedDocSeq).AddChild(docRef);

                    // write out our fixed document to xps
                    xpsWriter.Write(this.GetOutputDocument().DocumentPaginator);

                    xpsDoc.Close();
                    package.Close();
                }                
            }
        }


        public PrintSectionOutputDocumentInfo[] GetOutputDocuments(bool includePrintTickets = false)
        {
            List<PrintSection> printSections = this.PrintSections.Where(section => section.IsIncluded).ToList();
            PrintSectionOutputDocumentInfo[] result = new PrintSectionOutputDocumentInfo[printSections.Count];

            for (int i = 0; i < printSections.Count; i++)
            {
                var section = printSections[i];
                var document = section.GetOutputDocument();
                if (includePrintTickets)
                {
                    document.PrintTicket = section.GetPrintTicket();
                }

                result[i] = new PrintSectionOutputDocumentInfo(section, section.GetOutputDocument());
            }

            return result;
        }


        public FixedDocumentSequence GetOutputDocument(bool includePrintTickets = false)
        {
            var result = new FixedDocumentSequence();

            var documentsInfo = this.GetOutputDocuments(includePrintTickets);
            foreach (var documentInfo in documentsInfo)
            {
                var reference = new DocumentReference();
                reference.SetDocument(documentInfo.OutputDocument);
                result.References.Add(reference);
            }


            return result;
        }


        protected void Initialize()
        {
            // STEP 1: Initialise default printer settings
            this.DefaultPrintSettings = this.DoNewDefaultPrintSettings();

            // STEP 2: Initialise Print Sections
                var sections = new ObservableCollection<PrintSection>();
                this.DoInitializeSections(sections);
                foreach (var section in sections)
                {
                    if (section.PrintSettings == null)
                    {
                        section.PrintSettings = this.DefaultPrintSettings;    
                    }
                }

            // STEP 3: Further initialisation of default print settings 
            // (using sections if necessary)
                this.DoInitializeDefaultPrintSettings(sections);

            // STEP 4: Set public collection
                this.PrintSections = sections;

            // FLAG: Initialised
            this.IsInitialized = true;
        }

        protected abstract void DoInitializeSections(ObservableCollection<PrintSection> sections);

        
        /// <summary>
        /// Initialise PrinterSettings object to be used as Batch Default printer settings
        /// </summary>
        /// <returns></returns>
        protected virtual PrintSettings DoNewDefaultPrintSettings()
        {
            var result = new PrintSettings(this.DefaultPrintSettingsBaseRegistryKey);
            result.LoadSettings();

            return result;
        }

        /// <summary>
        /// Derived classes may use this method to further initialise  
        /// </summary>
        /// <param name="sections"></param>
        protected virtual void DoInitializeDefaultPrintSettings(ObservableCollection<PrintSection> sections)
        {
            // Default Implementation: Do nothing
        }


        public string Title
        {
            get
            {
                var result = this.DoGetPrintBatchTitle();
                if (!String.IsNullOrEmpty(result))
                    return result;

                string appName = Resolv.Extensions.System.AssemblyInfo.Product;
                if (string.IsNullOrEmpty(appName))
                {
                    appName = Assembly.GetEntryAssembly().GetName().FullName;
                }

                return String.Concat(appName, " - Untitled Print Batch");
            }
        }


        /// <summary>
        /// Returns the appropriate title for the print job
        /// </summary>
        /// <returns></returns>
        protected abstract string DoGetPrintBatchTitle();

        /// <summary>
        /// Returns a 
        /// </summary>
        /// <returns></returns>
        protected abstract Control DoGetSettingsControl(bool newInstance);


        protected abstract string DoGetSettingsDialogKey();

        protected virtual string DoGetSettingsDialogTitle()
        {
            return "Print Settings";
        }

        public virtual Control GetSettingsControl()
        {
            return this.DoGetSettingsControl(false);
        }

        public virtual Window GetSettingsDialog()
        {
            var control = this.DoGetSettingsControl(false);

            var window = control as Window;
            if (window != null)
                return window;

            string settingsWindowKey = this.DoGetSettingsDialogKey();


            ContainerWindow containerWindow;
            if (ContainerWindow.TryGetInstance(settingsWindowKey, out containerWindow))
            {
                return containerWindow;
            }


            return ContainerWindow.Show(
                key: settingsWindowKey,
                title: this.DoGetSettingsDialogTitle(),
                editMode: ContainerWindowEditMode.ReadWrite, 
                viewer: this.DoGetSettingsControl(newInstance: true),
                singleInstanceOnly: true, 
                showWindow: false
            ); 
        }


        #region Settings Load and Save

        public void LoadSettings()
        {
            this.DefaultPrintSettings.LoadSettings();
            foreach (var section in this.PrintSections)
            {
                section.LoadSettings();
            }
        }

        public void SaveSettings()
        {
            this.DefaultPrintSettings.SaveSettings();
            foreach (var section in this.PrintSections)
            {
                section.SaveSettings();
            }
        }

        #endregion // Settings Load and Save
    }
}
