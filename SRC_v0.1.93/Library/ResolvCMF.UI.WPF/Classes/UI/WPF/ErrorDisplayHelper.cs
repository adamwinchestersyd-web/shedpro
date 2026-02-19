using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

namespace Resolv.CMF.UI.WPF
{
    public class ErrorDisplayHelper
    {
        public static void ShowErrorDisplay(CompletedOperationArgs args, UIElement target)
        {
            if (!Adorners.GetIsVisible(target))
                Adorners.SetIsVisible(target, true);

            if (!Adorners.GetTooltipVisible(target))
                Adorners.SetTooltipVisible(target, true);

            if (args.Messages != null && (args.Messages.Count > 0))
            {
                string text = Adorners.GetTooltipMessage(target);
                string description = args.Messages[0].Description;
                string title = args.Messages[0].Title;

                if (!String.IsNullOrEmpty(description))
                {
                    if (text != description)
                        Adorners.SetTooltipMessage(target, description);
                }
                else if (!String.IsNullOrEmpty(title))
                {
                    if (text != title)
                        Adorners.SetTooltipMessage(target, title);                    
                }
                else if (!String.IsNullOrEmpty(text))
                {
                    Adorners.SetTooltipMessage(target, null);
                }
            }
        }

        public static void ClearErrorDisplay(UIElement target)
        {
            if (Adorners.GetIsVisible(target))
                Adorners.SetIsVisible(target, false);
        }


    }
}


     