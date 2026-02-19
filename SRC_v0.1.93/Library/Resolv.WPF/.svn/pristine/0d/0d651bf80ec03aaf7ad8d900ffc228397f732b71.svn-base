using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.WPF.MVVM
{
    /// <summary>
    /// Interface exposing the source model. Implemented by ViewModels that wish to provide 
    /// access to their underlying Model object
    /// </summary>
    public interface IModelSource
    {
        object Model { get; }
    }


    /// <summary>
    /// Interface exposing the source model. Implemented by ViewModels that wish to provide 
    /// access to their underlying Model object
    /// </summary>
    public interface IModelSource<out T> : IModelSource
    {
        T ModelNative { get; }
    }
}
