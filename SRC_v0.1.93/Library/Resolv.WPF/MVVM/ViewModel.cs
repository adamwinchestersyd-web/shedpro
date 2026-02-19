using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Resolv.WPF.MVVM
{
    /// <summary>
    /// Base class for ViewModels
    /// </summary>
    public abstract class ViewModel<TModel> : ViewModelBase, IModelSource<TModel>
        where TModel : class
    {
        #region Field Declarations

        private TModel _model;

        #endregion // Field Declarations


        #region Constructors

        protected ViewModel(TModel model)
        {
            if (model == null)
                throw new ArgumentNullException("model");

            this.ModelNative = model;
            this.Culture = CultureInfo.CurrentCulture;
        }

        #endregion // Constructors



        #region Events

        public event PropertyChangedEventHandler ModelPropertyChanged;



        #endregion // Events


        

        #region Implementation of IModelSource

        public object Model
        {
            get { return _model; }
        }

        #endregion



        #region Implementation of IModelSource<out TModel>

        public TModel ModelNative
        {
            get { return _model; }
            private set
            {
                _model = value;

                // Wire up property change notifications if possible
                INotifyPropertyChanged modelNotifyPropertyChanged = _model as INotifyPropertyChanged;
                if (modelNotifyPropertyChanged != null)
                {
                    modelNotifyPropertyChanged.PropertyChanged += OnModelPropertyChanged;
                }

                // Notify subclasses of model change
                OnModelSet(_model);


            }
        }


        protected void OnModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // STEP 1: Call virtual method
                OnModelPropertyChanged(e);

            // STEP 2: BUBBLE event as a ModelPropertyChanged event
                PropertyChangedEventHandler handler = ModelPropertyChanged;
                if (handler != null) handler(this, e);
        }



        protected virtual void OnModelPropertyChanged(PropertyChangedEventArgs propertyChangedEventArgs)
        {
            // Default implementation. Do nothing
        }


        protected virtual void OnModelSet(TModel model)
        {
            // Default implementation. Do nothing
        }

        #endregion
    }
}
