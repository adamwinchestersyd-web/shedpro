using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using ForeSite.Designer.Tools;
using Resolv.WPF.MVVM;

namespace ForeSite.Presentation.Controls.AssistantOptions
{
    /// <summary>
    /// "Abstract" base class for tool options. Cannot actually be marked abstract 
    /// due to incompatibilities with the Visual Studio WPF designer. this class should 
    /// not actually be directly instantiated.
    /// </summary>
    public class ToolOptions : UserControl
    {
        private ViewModel<Tool> _viewModel;

        #region Constructors

        /// <summary>
        /// Constructor for design time usage
        /// </summary>
        public ToolOptions()
        {
            this.DataContext = null;
        }

        public ToolOptions(Tool tool)
        {
            this.Tool = tool;
        }

        #endregion // Constructors






        public ViewModel<Tool> ViewModel
        {
            get { return _viewModel; }
            set
            {
                if (_viewModel == value) return;

                _viewModel = value;
                this.DataContext = _viewModel;
            }
        }

        public Tool Tool
        {
            get
            {
                return (this.ViewModel != null)
                           ? this.ViewModel.ModelNative
                           : null;
            }
            set
            {
                if (this.Tool == value) 
                    return;

                this.ViewModel = this.GetNewViewModel(value);
            }
        }


        protected virtual ViewModel<Tool> GetNewViewModel(Tool tool)
        {
            throw new NotImplementedException("ToolOptions.GetNewViewModel() must be overridden");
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

        #endregion // Event Handlers
    }
}
