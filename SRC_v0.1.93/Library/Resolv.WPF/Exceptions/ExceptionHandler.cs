using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using Resolv.Extensions.System.Exceptions;

namespace Resolv.WPF.Exceptions
{
    public static class ExceptionHandler
    {
        public static MessageBoxResult DisplayException(Exception ex, Window ownerWindow = null, string errorIntroductionText = null, bool includeDetailForNonUserErrors = true)
        {
            // STEP 1: Default arguments
                if (ownerWindow == null)
                {
                    ownerWindow = Application.Current.MainWindow;
                }


            // STEP 2: Handle User Exceptions
                IUserException userException = ex as IUserException;
                if (userException != null)
                {
                    string messageCaption = String.IsNullOrEmpty(userException.Title) ? "Error" : userException.Title;

                    StringBuilder messageText = new StringBuilder(ex.Message);
                    if (!string.IsNullOrEmpty(userException.Description))
                    {
                        messageText.AppendLine();
                        messageText.AppendLine();

                        messageText.AppendLine(userException.Description);
                    }

                
                    MessageBoxButton messageButton;
                    MessageBoxImage messageImage;

                    if (userException.IsIgnorable)
                    {
                        messageText.AppendLine();
                        messageText.AppendLine("Click OK to continue anyway, or Cancel to abort");

                        messageButton = MessageBoxButton.OKCancel;
                        messageImage = MessageBoxImage.Warning;
                    }
                    else
                    {
                        messageButton = MessageBoxButton.OK;
                        messageImage = MessageBoxImage.Error;
                    }

                    return MessageBox.Show(ownerWindow, messageText.ToString(), messageCaption, messageButton, messageImage);
                }



            // STEP 3: Handle other exceptions
                StringBuilder message = new StringBuilder(string.IsNullOrEmpty(errorIntroductionText) ? "An error occured. Details of the error were:" : errorIntroductionText);
                message.AppendLine();
                message.AppendLine();
                message.Append("Description: ");
                message.AppendLine(ex.Message);

                if (includeDetailForNonUserErrors)
                {
                    message.AppendLine();
                    message.Append("Source: ");
                    message.AppendLine(ex.Source);

                    message.AppendLine();
                    message.AppendLine("Stack Trace:");
                    message.AppendLine(ex.StackTrace);
                }

                return MessageBox.Show(ownerWindow, message.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
