using System.ComponentModel;
using System.Windows;
using ForeSite.UI;
using Resolv.WPF.MVVM;

namespace ForeSite.Presentation.Wizards
{

    public abstract class WizardPageViewModel : ViewModel<WizardViewModel>, IAssistantSource
    {

        #region Constructors

        protected WizardPageViewModel(WizardViewModel wizardViewModel) 
            : base(wizardViewModel)
        {
        }

        #endregion // Constructors




        #region Implementation Details

        /// <summary>
        /// This method applies property values set in this "page" to the overall wizard model. 
        /// It is called before moving to another page.
        /// </summary>
        /// <returns></returns>
        public abstract bool UpdateWizardModel();

        ///// <summary>
        ///// This method checks the state of the page view model and returns TRUE if all 
        ///// properties are valid. It may set custom IsValid properties for individual 
        ///// properties if desired.
        ///// </summary>
        ///// <returns></returns>
        //public abstract bool Validate();


        internal virtual void OnPageEnter()
        {
            // Base implementation. Do nothing
        }

        internal virtual void OnPageLeave()
        {
            // Base implementation. Do nothing
        }


        #endregion // Implementation Details


        #region IAssistantSource Members

        public event AssistantContentSetHandler AssistantContentSet;

        protected void OnAssistantContentSet(AssistantContentArgs e)
        {
            AssistantContentSetHandler handler = AssistantContentSet;
            if (handler != null) handler(this, e);
        }

        protected void SetAssistantContent(AssistantContent content, AssistantContentPriority priority = AssistantContentPriority.Optional)
        {
            OnAssistantContentSet(new AssistantContentArgs(content, priority));
        }

        protected void SetAssistantContent(string title, object information, FrameworkElement optionsControl = null, AssistantContentPriority priority = AssistantContentPriority.Optional)
        {
            OnAssistantContentSet(
                new AssistantContentArgs(
                    new AssistantContent(title, information, optionsControl),
                    priority
                )
            );
        }

        #endregion // IAssistantSource Members


        #region Internal Methods



        #endregion
    }
}
