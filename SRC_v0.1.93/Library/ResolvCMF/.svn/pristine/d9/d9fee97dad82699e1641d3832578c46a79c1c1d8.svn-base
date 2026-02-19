using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Resolv.CMF
{
    /// <summary>
    /// Provides title and description properties that can be used to get, and optionally 
    /// set a user-friendly "name" and description for an object.
    /// </summary>
    public interface ITitledObject : INotifyPropertyChanged
    {
        string Title { get; set; }
        bool TitleIsEditable { get; }

        string Description { get; set; }
        bool DescriptionIsEditable { get; }
    }
}
