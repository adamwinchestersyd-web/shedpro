using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using ForeSite.Designer.Tools;

namespace ForeSite.Presentation.Controls.AssistantOptions
{

    #region Discarded Code
    /*
     * The following code was an attempt to allow classes derived from an abstract 
     * Usercontrol-derived base class to work in the Visual Studio designer by following 
     * techniques described online to manipulate the classes instantiated using a 
     * TypeDescriptionProvider.
     * 
     * Couldn't make it work in the time provided, but this may warrant followup later.
     */

    ///// <summary>
    ///// Custom TypeDescriptionProvider that will allow use of the Visual Studio 
    ///// designer to design AddOpeningToolOptions-derived UserControls. Without this 
    ///// mechanism the designer will fail because it will try to directly create an 
    ///// instance of the abstract class AddOpeningToolOptions
    ///// </summary>
    //internal class AddOpeningToolOptionsDesignerClassProvider : TypeDescriptionProvider
    //{
    //    public AddOpeningToolOptionsDesignerClassProvider() :
    //        base(TypeDescriptor.GetProvider(typeof(AddOpeningToolOptions)))
    //    {
    //    }


    //    public override Type GetReflectionType(Type objectType, object instance)
    //    {
    //        return objectType == typeof(AddOpeningToolOptions) ?
    //            typeof(AddOpeningToolOptionsDesignerBase) : 
    //            base.GetReflectionType(objectType, instance);
    //    }

    //    public override object CreateInstance(
    //        IServiceProvider provider,
    //        Type objectType,
    //        Type[] argTypes,
    //        object[] args)
    //    {
    //        // Ensure that attempts to create an instance of the AddOpeningToolOptions 
    //        // class by the Visual Studio designer instead return an instance of 
    //        // AddOpeningToolOptionsDesignerBase
    //        if (objectType == typeof(AddOpeningToolOptions))
    //            objectType = typeof(AddOpeningToolOptionsDesignerBase);

    //        return base.CreateInstance(provider, objectType, argTypes, args);
    //    }
    //}


    ///// <summary>
    ///// This class is used when designing AddOpeningToolOptions-derived UserControls 
    ///// in the Visual Studio Designer
    ///// </summary>
    //public class AddOpeningToolOptionsDesignerBase : AddOpeningToolOptions
    //{
    //    public AddOpeningToolOptionsDesignerBase() 
    //        : base(null)
    //    {

    //    }
    //}

    #endregion // Discarded Code


    //[TypeDescriptionProvider(typeof(AddOpeningToolOptionsDesignerClassProvider))]
    /// <summary>
    /// "Abstract" base class for awning add options. Cannot actually be marked abstract 
    /// due to incompatibilities with the Visual Studio WPF designer. this class should 
    /// not actually be directly instantiated.
    /// </summary>
    public class OpeningAddOptions : UserControl
    {
        private OpeningAddOptionsViewModel _viewModel;

        #region Constructors

        /// <summary>
        /// Constructor for design time usage
        /// </summary>
        public OpeningAddOptions()
        {
            this.DataContext = null;
        }

        #endregion // Constructors





        
        public OpeningAddOptionsViewModel ViewModel
        {
            get { return _viewModel; }
            set
            {
                if (_viewModel == value) return;

                _viewModel = value;
                this.DataContext = _viewModel;
            }
        }

        public AddOpeningTool Tool
        {
            get 
            { 
                return (this.ViewModel != null) ? 
                    this.ViewModel.Tool : 
                    null; 
            }
            set
            {
                if (this.Tool == value) return;

                this.ViewModel = this.GetNewViewModel(value);
            }
        }


        protected virtual OpeningAddOptionsViewModel GetNewViewModel(AddOpeningTool tool)
        {
            return tool != null ? tool.GetNewOptionsViewModel() : null;
        }


        #region Event Handlers

        protected virtual void OnDoneClick(object sender, RoutedEventArgs e)
        {
            if (Tool != null)
                Tool.OnToolFinished();
        }

        protected virtual void OnCancelClick(object sender, RoutedEventArgs e)
        {
            if (Tool != null)
                Tool.OnToolCancelled();
        }

        protected virtual void OnAddAnotherClick(object sender, RoutedEventArgs e)
        {
            this.Tool.Selection.Clear();
            this.Tool.ToolStep = AddOpeningToolStep.Step1SelectInsertionPoint;
        }

        #endregion // Event Handlers






    }
}