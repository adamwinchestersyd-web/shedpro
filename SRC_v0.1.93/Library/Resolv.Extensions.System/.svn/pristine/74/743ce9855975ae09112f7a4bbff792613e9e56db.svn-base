using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resolv.Extensions.System
{
    /// <summary>
    /// Generic interface for converting between two types. 
    /// <para>The converter is an external object that either creates new instances of the output 
    /// from instances of the input, or can locate suitable output instances for any input value. 
    /// </para>
    /// <para>NOTE: The interface IMapper may be more appropriate for returning existing 
    /// instances.</para>
    /// </summary>
    /// <typeparam name="TInput"></typeparam>
    /// <typeparam name="TOutput"></typeparam>
    public interface IConverter<TInput, TOutput>
    {
        /// <summary>
        /// Create a new instance of TOutput from a TInput.
        /// </summary>
        /// <param name="sourceContext"></param>
        /// <returns></returns>
        TOutput ConvertTo(TInput input);
    }
}
