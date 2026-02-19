using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using ForeSite.Designer.Tools;
using ForeSite.Designer.BuildingModel;

namespace ForeSite.Presentation.Controls.AssistantOptions
{
    public partial class WallAddOptions : UserControl
    {
        private WallAddOptionsViewModel _viewModel;

        #region Constructors

        public WallAddOptions(AddWallTool tool)
            : this()
        {
            Tool = tool;
        }

        public WallAddOptions()
        {
            InitializeComponent();
        }

        #endregion



        #region Properties

        
        public WallAddOptionsViewModel ViewModel
        {
            get { return _viewModel ?? (_viewModel = new WallAddOptionsViewModel(this.Tool)); }
            protected set
            {
                _viewModel = value;
                this.DataContext = _viewModel;
            }
        }

        public AddWallTool Tool
        {
            get { return _viewModel != null ? _viewModel.Tool : null; }
            set
            {
                this.ViewModel.Tool = value;
            }
        }

        #endregion



        #region Event handling

        private void btDone_Click(object sender, RoutedEventArgs e)
        {
            if (Tool != null)
            {
                Tool.OnToolFinished();
            }
        }

        #endregion

        private void btAddAnother_Click(object sender, RoutedEventArgs e)
        {
            this.Tool.ToolStep = AddWallToolSteps.Step3AddAnother;
        }

        private void btCancel_Click(object sender, RoutedEventArgs e)
        {
            if (Tool != null)
            {
                this.Tool.ToolStep = AddWallToolSteps.Step1PlaceWall;
                this.Tool.OnToolFinished();                
            }

        }

    }


    public class WallAddOptionsViewModel : INotifyPropertyChanged
    {
        private bool _doneButtonIsEnabled;
        private bool _addAnotherButtonIsEnabled;
        private AddWallTool _tool;


        public WallAddOptionsViewModel(AddWallTool tool)
        {
            this.Tool = tool;
        }


        public AddWallTool Tool
        {
            get { return _tool; }
            set
            {
                if (_tool == value)
                    return;

                if (_tool != null)
                {
                    _tool.PropertyChanged -= this.OnToolPropertyChanged;
                }

                _tool = value;

                if (_tool != null)
                {
                    _tool.PropertyChanged += this.OnToolPropertyChanged;
                }

                OnPropertyChanged("Tool");

                // Refresh derived properties
                OnToolStepChanged();
            }
        }

        void OnToolPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "ToolStep":
                    {
                        OnToolStepChanged();
                    }
                    break;

            }
        }

        void OnToolStepChanged()
        {
            var step = this.Tool != null ? this.Tool.ToolStep : AddWallToolSteps.NONE;
            this.DoneButtonIsEnabled = (step == AddWallToolSteps.Step2ConfirmWall);
            this.AddAnotherButtonIsEnabled = (step == AddWallToolSteps.Step2ConfirmWall);
        }



        public bool DoneButtonIsEnabled
        {
            get
            {
                return _doneButtonIsEnabled;
            }
            protected set
            {
                if (_doneButtonIsEnabled == value)
                    return;

                _doneButtonIsEnabled = value;

                OnPropertyChanged("DoneButtonIsEnabled");
            }
        }


        public bool AddAnotherButtonIsEnabled
        {
            get
            {
                return _addAnotherButtonIsEnabled;
            }
            protected set
            {
                if (_addAnotherButtonIsEnabled == value)
                    return;

                _addAnotherButtonIsEnabled = value;

                OnPropertyChanged("AddAnotherButtonIsEnabled");
            }
        }

        #region Implementation of INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(name));
        }

        #endregion
    }
}
