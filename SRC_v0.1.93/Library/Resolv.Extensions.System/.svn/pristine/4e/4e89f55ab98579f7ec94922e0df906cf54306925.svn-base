using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


// NOTE: This class was taken from public-domain library "DotMore" by Matt MC
//       https://github.com/mattmc3/dotmore

namespace Resolv.Extensions.System.Collections
{
    /// <summary>
    /// Comparer<typeparamref name="T"/> implementation that wraps a supplied delegate and 
    /// provides comparison functionality for collections and methods expecting an 
    /// IComparer<typeparamref name="T"/>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class DelegateComparer<T> : Comparer<T>
    {
        private readonly Comparison<T> _compareFunction;

        public DelegateComparer(Comparison<T> comparison)
        {
            if (comparison == null) throw new ArgumentNullException("comparison");
            _compareFunction = comparison;
        }

        public override int Compare(T arg1, T arg2)
        {
            return _compareFunction(arg1, arg2);
        }
    }
}
