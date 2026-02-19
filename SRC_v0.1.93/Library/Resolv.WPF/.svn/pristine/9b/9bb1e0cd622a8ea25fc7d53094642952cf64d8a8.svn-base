using System;
using System.Collections.Generic;
using System.Linq;
using System.Printing;
using System.Text;

namespace Resolv.WPF.Printing
{
    /// <summary>
    /// Wrapper around PageMediaSize structure, adding a 
    /// user-friendly "descriptive" label.
    /// </summary>
    public class PageMediaDescription
    {
        private const double C_DPI = 96.0;


        // Parameterless constructor
        public PageMediaDescription()
        {
        }

        /// <summary>
        /// Instantiates a new PageMediaDescription from the specified Page Media 
        /// Size object, automatically generating a label.
        /// </summary>
        /// <param name="size"></param>
        public PageMediaDescription(PageMediaSize size)
        {
            this.Size = size;
            this.Label = size.GetFriendlyName();
        }

        /// <summary>
        /// User-Friendly name for the paper size
        /// </summary>
        public string Label { get; set; }


        /// <summary>
        /// Descriptive text containing page size (mm x mm)
        /// </summary>
        public string PageSizeDescriptionMM
        {
            get { 
                
                double? width = this.WidthMM;
                double? height = this.HeightMM;
                if (width == null || height == null)
                    return "";

                return String.Format("{0:N0}mm x {1:N0}mm", width.Value, height.Value);
            }
        }

        /// <summary>
        /// Descriptive text containing page size (inches x inches)
        /// </summary>
        public string PageSizeDescriptionInches
        {
            get
            {

                double? width = this.WidthInches;
                double? height = this.HeightInches;
                if (width == null || height == null)
                    return "";

                return String.Format("{0:N1}in x {1:N1}in", width.Value, height.Value);
            }
        }


        /// <summary>
        /// Page width in Millimetres
        /// </summary>
        public double? WidthMM
        {
            get
            {
                if (this.Size == null || this.Size.Width == null)
                    return null;

                return this.Size.Width / C_DPI * 25.4;
            }
        }

        /// <summary>
        /// Page height in Millimetres
        /// </summary>
        public double? HeightMM
        {
            get
            {
                if (this.Size == null || this.Size.Width == null)
                    return null;

                return this.Size.Height / C_DPI * 25.4;
            }
        }


        /// <summary>
        /// Page width in inches
        /// </summary>
        public double? WidthInches
        {
            get
            {
                if (this.Size == null || this.Size.Width == null)
                    return null;

                return this.Size.Width / C_DPI;
            }
        }


        /// <summary>
        /// Page height in inches
        /// </summary>
        public double? HeightInches
        {
            get
            {
                if (this.Size == null || this.Size.Width == null)
                    return null;

                return this.Size.Height / C_DPI;
            }
        }


        /// <summary>
        /// Physical dimensions and windows string identifier for the paper size
        /// </summary>
        public PageMediaSize Size { get; set; }


        public override bool Equals(object obj)
        {
            var objPageMediaDescription = obj as PageMediaDescription;
            if (objPageMediaDescription != null)
                return this.Equals(objPageMediaDescription);

            var objPageMediaSize = obj as PageMediaSize;
            if (objPageMediaSize != null)
                return this.Equals(objPageMediaSize);

            // The object is not a type that can be compared 
            // with this object (or is null), and is not equal!
            return false;
        }

        public override int GetHashCode()
        {
            // STEP 1: Compute hash using data fields. See C# in a nutshell, chapter 6. Works with 2 or more fields
            int result = 17;        // Prime number "seed"

            if (this.Label != null)
                result = result * 31 + this.Label.GetHashCode();        // 31: another prime number

            if (this.Size != null)
                result = result * 31 + this.Size.GetHashCode();

            // RETURN: Hashcode
            return result;
        }


        /// <summary>
        /// Test a Page Media Description object for equality. This will 
        /// return true if the labels match (in a case-insensitive manner) and 
        /// the sizes represent the same size page
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public bool Equals(PageMediaDescription obj)
        {
            if (obj == null)
                return false;

            // STEP 1: Compare sizes
            if (!this.Equals(obj.Size))
                return false;

            // STEP 2: Compare labels
            if (String.Compare(this.Label, obj.Label, StringComparison.InvariantCultureIgnoreCase) != 0)
                return false;

            return true;
        }


        /// <summary>
        /// Test a Page Media Size object for equality. This will return true if 
        /// this PageMediaDescription and the PageMediaSize represent the same size.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public bool Equals(PageMediaSize obj)
        {
            if (obj == null)
                return false;

            if (obj.PageMediaSizeName != this.Size.PageMediaSizeName)
                return false;

            if (!obj.Width.Equals(this.Size.Width))
                return false;

            if (!obj.Height.Equals(this.Size.Height))
                return false;

            return true;
        }

        /// <summary>
        /// Test a Page Media Size object for equality. This will return true if 
        /// this PageMediaDescription and the PageMediaSize represent the same size.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool Equals(PageMediaSizeName name)
        {
            if (this.Size == null)
            {
                return name == PageMediaSizeName.Unknown;
            }

            return (name == this.Size.PageMediaSizeName);
        }
    }
}
