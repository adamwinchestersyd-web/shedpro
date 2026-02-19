using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Resolv.Extensions.System
{
    public static class ArrayExtensions
    {
        public static T[] Combine<T>(T[] first, T[] second)
        {
            //int elementSize = Marshal.SizeOf(typeof(T));

            T[] ret = new T[first.Length + second.Length];
            Array.Copy(first, 0, ret, 0, first.Length);
            Array.Copy(second, 0, ret, first.Length, second.Length);
            return ret;
        }


        // TODO: Correct bugs in these methods so that sizeof(T) is called
        //public static T[] Combine<T>(T[] first, T[] second, T[] third)
        //{
        //    T[] ret = new T[first.Length + second.Length + third.Length];
        //    Buffer.BlockCopy(first, 0, ret, 0, first.Length);
        //    Buffer.BlockCopy(second, 0, ret, first.Length, second.Length);
        //    Buffer.BlockCopy(third, 0, ret, first.Length + second.Length,
        //                     third.Length);
        //    return ret;
        //}

        //public static T[] Combine<T>(params T[][] arrays)
        //{
        //    T[] ret = new T[arrays.Sum(x => x.Length)];
        //    int offset = 0;
        //    foreach (T[] data in arrays)
        //    {
        //        Buffer.BlockCopy(data, 0, ret, offset, data.Length);
        //        offset += data.Length;
        //    }
        //    return ret;
        //}

    }
}
