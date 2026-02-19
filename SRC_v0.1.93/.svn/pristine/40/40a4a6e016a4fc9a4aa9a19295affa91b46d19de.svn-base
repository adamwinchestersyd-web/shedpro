using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using Resolv.WPF.MVVM;

namespace ForeSite.Presentation.Printing
{
    public class PageInfo : ViewModelBase
    {
        public static readonly string PageTitlePropertyName = "PageTitle";

        public static readonly string SectionTitlePropertyName = "SectionTitle";
        public static readonly string SectionPageCountPropertyName = "SectionPageCount";
        public static readonly string SectionPageNumberPropertyName = "SectionPageNumber";

        public static readonly string SectionPageNumberFormattedPropertyName = "SectionPageNumberFormatted";
        public static readonly string SectionTitleAndPageNumberFormattedShortPropertyName = "SectionTitleAndPageNumberFormattedShort";
        public static readonly string SectionTitleAndPageNumberFormattedPropertyName = "SectionTitleAndPageNumberFormatted";
        public static readonly string PageTitleAndPageNumberFormattedShortPropertyName = "PageTitleAndPageNumberFormattedShort";
        public static readonly string PageTitleAndPageNumberFormattedPropertyName = "PageTitleAndPageNumberFormatted";

        private string _sectionTitle;
        private int _sectionPageCount;
        private int _sectionPageNumber;
        private string _pageTitle;

        private bool _printDateIsVisible;

        private DateTime? _publishedDate;
        private bool _publishedDateIsVisible;

        private DateTime? _validityDate;
        private bool _validityDateIsVisible;


        public PageInfo()
        {
            this._printDateIsVisible = true;
        }



        public DateTime PrintDate
        {
            get { return DateTime.Now; }
        }

        public string PrintDateFormatted
        {
            get { return this.PrintDate.ToString("d MMM yyyy"); }
        }

        public bool PrintDateIsVisible
        {
            get { return _printDateIsVisible; }
            set
            {
                if (this.AssignPropertyValue(PrintDateIsVisiblePropertyName, value, ref _printDateIsVisible))
                {
                    this.OnPropertyChanged(PrintDateVisibilityPropertyName);
                }
            }
        }
        public readonly string PrintDateIsVisiblePropertyName = "PrintDateIsVisible";
        public Visibility PrintDateVisibility
        {
            get { return this.PrintDateIsVisible ? Visibility.Visible : Visibility.Collapsed; }
        }
        public readonly string PrintDateVisibilityPropertyName = "PrintDateVisibility";



        public string ContractNumber
        {
            get { return _contractNumber; }
            set
            {
                if (this.AssignPropertyValue(ContractNumberPropertyName, value, ref _contractNumber))
                {
                    this.OnPropertyChanged(ContractNumberVisibilityPropertyName);
                }
            }
        }
        private string _contractNumber;
        public readonly string ContractNumberPropertyName = "ContractNumberIsVisible";

        public Visibility ContractNumberVisibility
        {
            get { return String.IsNullOrEmpty(_contractNumber) ? Visibility.Collapsed : Visibility.Visible; }
        }
        public readonly string ContractNumberVisibilityPropertyName = "ContractNumberVisibility";



        public DateTime? PublishedDate
        {
            get { return _publishedDate; }
            set
            {
                if (this.AssignPropertyValue(PublishedDatePropertyName, value, ref _publishedDate))
                {
                    this.PublishedDateIsVisible = (this._publishedDate != null);
                }                
            }
        }
        public readonly string PublishedDatePropertyName = "PublishedDate";

        public string PublishedDateFormatted
        {
            get { return (this.PublishedDate != null) ? this.PublishedDate.Value.ToString("d MMM yyyy") : ""; }
        }

        public bool PublishedDateIsVisible
        {
            get { return _publishedDateIsVisible; }
            set
            {
                if (this.AssignPropertyValue(PublishedDateIsVisiblePropertyName, value, ref _publishedDateIsVisible))
                {
                    this.OnPropertyChanged(PublishedDateVisibilityPropertyName);
                }
            }
        }
        public readonly string PublishedDateIsVisiblePropertyName = "PublishedDateIsVisible";
        public Visibility PublishedDateVisibility
        {
            get { return this.PublishedDateIsVisible ? Visibility.Visible : Visibility.Collapsed; }
        }
        public readonly string PublishedDateVisibilityPropertyName = "PublishedDateVisibility";


        public DateTime? ValidityDate
        {
            get { return _validityDate; }
            set
            {
                if (this.AssignPropertyValue(ValidityDatePropertyName, value, ref _validityDate))
                {
                    this.ValidityDateIsVisible = (this._publishedDate != null);
                }
            }
        }
        public readonly string ValidityDatePropertyName = "ValidityDate";

        public string ValidityDateFormatted
        {
            get { return (this.ValidityDate != null) ? this.ValidityDate.Value.ToString("d MMM yyyy") : ""; }
        }

        public bool ValidityDateIsVisible
        {
            get { return _validityDateIsVisible; }
            set
            {
                if (this.AssignPropertyValue(ValidityDateIsVisiblePropertyName, value, ref _validityDateIsVisible))
                {
                    this.OnPropertyChanged(ValidityDateVisibilityPropertyName);
                }
            }
        }
        public readonly string ValidityDateIsVisiblePropertyName = "ValidityDateIsVisible";
        public Visibility ValidityDateVisibility
        {
            get { return this.ValidityDateIsVisible ? Visibility.Visible : Visibility.Collapsed; }
        }
        public readonly string ValidityDateVisibilityPropertyName = "ValidityDateVisibility";
        


        /// <summary>
        /// Gets or sets a descriptive name for the "Page". This may be 
        /// displayed in a title block for the page
        /// </summary>
        public string PageTitle
        {
            get { return _pageTitle; }
            set
            {
                if (_pageTitle == value)
                    return;

                _pageTitle = value;

                OnPropertyChanged(PageTitlePropertyName);
                OnPropertyChanged(PageTitleAndPageNumberFormattedShortPropertyName);
                OnPropertyChanged(PageTitleAndPageNumberFormattedPropertyName);
            }
        }

        


        /// <summary>
        /// Gets or sets a descriptive name for the "Section". This may be 
        /// displayed in a title block for the page
        /// </summary>
        public string SectionTitle
        {
            get { return _sectionTitle; }
            set
            {
                if (_sectionTitle == value)
                    return;

                _sectionTitle = value;

                OnPropertyChanged(SectionTitlePropertyName);
                OnPropertyChanged(SectionTitleAndPageNumberFormattedShortPropertyName);
                OnPropertyChanged(SectionTitleAndPageNumberFormattedPropertyName);
            }
        }


        /// <summary>
        /// Gets or sets the total number of pages in the section
        /// </summary>
        public int SectionPageCount
        {
            get { return _sectionPageCount; }
            set
            {
                if (_sectionPageCount == value)
                    return;

                _sectionPageCount = value;

                OnPropertyChanged(SectionPageCountPropertyName);
                OnPropertyChanged(SectionPageNumberFormattedPropertyName);
                OnPropertyChanged(SectionTitleAndPageNumberFormattedShortPropertyName);
                OnPropertyChanged(SectionTitleAndPageNumberFormattedPropertyName);
                OnPropertyChanged(PageTitleAndPageNumberFormattedShortPropertyName);
                OnPropertyChanged(PageTitleAndPageNumberFormattedPropertyName);
            }
        }


        /// <summary>
        /// Gets or sets the current page number. This is a one-based number 
        /// (i.e. the first page is 1, not 0).
        /// </summary>
        public int SectionPageNumber
        {
            get { return _sectionPageNumber; }
            set
            {
                if (_sectionPageNumber == value)
                    return;

                _sectionPageNumber = value;

                OnPropertyChanged(SectionPageNumberPropertyName);
                OnPropertyChanged(SectionPageNumberFormattedPropertyName);
                OnPropertyChanged(SectionTitleAndPageNumberFormattedShortPropertyName);
                OnPropertyChanged(SectionTitleAndPageNumberFormattedPropertyName);
                OnPropertyChanged(PageTitleAndPageNumberFormattedShortPropertyName);
                OnPropertyChanged(PageTitleAndPageNumberFormattedPropertyName);
            }
        }

        public string SectionPageNumberFormatted
        {
            get
            {
                if (this.SectionPageNumber <= 0)
                    return "";

                if (this.SectionPageCount > 0)
                {
                    return String.Format("Page {0} of {1}", this.SectionPageNumber, this.SectionPageCount);
                }

                return String.Format("Page {0}", this.SectionPageNumber);
            }
        }

        public string SectionTitleAndPageNumberFormattedShort
        {
            get
            {
                int pageCount = this.SectionPageCount;
                int pageNumber = this.SectionPageNumber;
                if (pageCount <= 0 || pageNumber <= 0)
                    return this.SectionTitle;

                return String.Format("{0} ({1} of {2})", this.SectionTitle, pageNumber, pageCount);
            }
        }

        public string SectionTitleAndPageNumberFormatted
        {
            get
            {
                int pageCount = this.SectionPageCount;
                int pageNumber = this.SectionPageNumber;
                if (pageCount <= 0 || pageNumber <= 0)
                    return this.SectionTitle;

                return String.Format("{0} (Page {1} of {2})", this.SectionTitle, pageNumber, pageCount);
            }
        }

        public string PageTitleAndPageNumberFormattedShort
        {
            get
            {
                int pageCount = this.SectionPageCount;
                int pageNumber = this.SectionPageNumber;
                if (pageCount <= 0 || pageNumber <= 0)
                    return this.PageTitle;

                return String.Format("{0} ({1} of {2})", this.PageTitle, pageNumber, pageCount);
            }
        }

        public string PageTitleAndPageNumberFormatted
        {
            get
            {
                int pageCount = this.SectionPageCount;
                int pageNumber = this.SectionPageNumber;
                if (pageCount <= 0 || pageNumber <= 0)
                    return this.PageTitle;

                return String.Format("{0} (Page {1} of {2})", this.PageTitle, pageNumber, pageCount);
            }
        }



        #region Overrides of ViewModelBase

        public override string[] ViewModelPropertyNames
        {
            get { return new string[] { SectionTitlePropertyName, SectionPageNumberPropertyName, SectionPageCountPropertyName }; }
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
    }
}
