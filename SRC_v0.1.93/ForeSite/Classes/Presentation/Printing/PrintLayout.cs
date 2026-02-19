using System;
using System.Collections.Generic;
using System.Linq;
using System.Printing;
using System.Text;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Resources;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Xml;
using ForeSite.CMF.Entities;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Tools;
using ForeSite.Designer.Dimensioning;
using ForeSite.Presentation.Printing.BuildingDrawings;
using Resolv.WPF.MVVM;
using Resolv.Extensions.System;

namespace ForeSite.Presentation.Printing
{
    #region Supporting Types

    [Flags]
    public enum LayoutPageOrientation : int
    {

        Portrait = 1,
        Landscape = 2
    }

    #endregion // Supporting Types


    /// <summary>
    /// The base class for all the print lay outs. 
    /// It is debatable if this and it's derived classes should be placed in namespace 
    /// ForeSite.Presentation.Printing
    /// </summary>
    public abstract class PrintLayout : INotifyPropertyChanged
    {
        #region Constants

        protected const string C_PROPNAME_Name = "Name";

        #endregion // Constants


        #region Field Declarations

        private ControlTemplate _icon;

        #endregion // Field Declarations


        #region Constructors

        protected PrintLayout()
        {
        }

        #endregion // Constructors



        #region Layout Properties

        private string _name;

        /// <summary>
        /// Gets or sets the internal identifier used for this layout in the collection 
        /// of available layouts. If no name is set, then the class name is used.
        /// </summary>
        public virtual string Name
        {
            get
            {
                if (String.IsNullOrEmpty(this._name))
                {
                    this.Name = this.GetType().Name;
                }
                
                return this._name;
            }
            set
            {
                if (_name == value)
                    return;

                _name = value;

                this.OnPropertyChanged(C_PROPNAME_Name);
            }
        }

        public abstract string Label { get; }
        public abstract string Description { get; }

        public abstract string TemplateUri { get; }
        public abstract int TemplatePageCount { get; }

        public abstract Thickness? MinPageMargin { get; }
        public abstract Thickness? MaxPageMargin { get; }


        public abstract Size? MinPaperSize { get; }
        public abstract Size? MaxPaperSize { get; }

        public abstract LayoutPageOrientation PageOrientationsAllowed { get; }

        public ControlTemplate Icon
        {
            get
            {
                if (this._icon == null)
                {
                    object template = this.DoLoadTemplateAs<object>();
                    if (template != null)
                    {
                        FrameworkContentElement fce = template as FrameworkContentElement;
                        if (fce != null)
                        {
                            this._icon = fce.Resources["Icon"] as ControlTemplate;
                        }

                        if (this._icon == null)
                        {
                            FrameworkElement fe = template as FrameworkElement;
                            if (fe != null)
                            {
                                this._icon = fe.Resources["Icon"] as ControlTemplate;
                            }
                        }
                    }
                }

                return this._icon;
            }
        }

        #endregion // Layout Properties



        #region Template Handling

        public T GetTemplateAs<T>() where T : class
        {
            T result = this.DoLoadTemplateAs<T>();

            this.OnTemplateLoad(result);

            return result;
        }

        private T DoLoadTemplateAs<T>() where T : class
        {
            string templateUri = this.TemplateUri;
            if (String.IsNullOrEmpty(templateUri))
            {
                return null;
            }

            return Converters.CastTo<T>(LoadTemplate(templateUri), ensureNonNull: true);
        }

        public static object LoadTemplate(string templateUri)
        {
            object template;

            Uri uri = new Uri(templateUri, UriKind.Relative);
            StreamResourceInfo info = System.Windows.Application.GetResourceStream(uri);
            template = XamlReader.Load(info.Stream);

            return template;

            #region alternative
            //Or, file loading if we ever wanted to do that....
            // get the needed template paths
            /*string absolutePath = System.IO.Path.GetFullPath(templatePath);
            string directoryPath = System.IO.Path.GetDirectoryName(absolutePath);
            using (FileStream inputStream = File.OpenRead(absolutePath))
            {
                var pc = new ParserContext
                {
                    // It is critical to have the trailing backslash here
                    // will not work without it!
                    BaseUri = new Uri(directoryPath + "\\")
                };

                template = XamlReader.Load(inputStream, pc);
            }*/
            #endregion
        }

        #endregion // Template Handling



        #region PrintLayout Implementation

        /// <summary>
        /// Called whenever the template is loaded, such as when a 
        /// print layout is preparing to prepare the output document
        /// </summary>
        /// <param name="template"></param>
        protected virtual void OnTemplateLoad(object template)
        {
            // Default implementation: Do nothing
        }

        /// <summary>
        /// Called by PrintLayouts after all other processing has completed
        /// </summary>
        /// <param name="outputDocument"></param>
        public virtual void OnOutputDocumentFinalize(FixedDocument outputDocument)
        {
            // Default implementation: Do nothing
        }

        /// <summary>
        /// Gets a new document context of the appropriate type.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="document"></param>
        /// <param name="printSection"> </param>
        /// <returns></returns>
        public virtual IDocumentContext NewDocumentContext(object model, FixedDocument document, PrintSection printSection) 
        {
            throw new NotSupportedException("Print Layout does not use a DocumentContext");
        }

        /// <summary>
        /// Returns TRUE if this layout requires a document context
        /// </summary>
        public abstract bool IsDocumentContextRequired { get; }

        #endregion // PrintLayout Implementation



        #region Implementation of INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, e);
        }

        protected void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }

}
