using System;
using System.Runtime.InteropServices;
using ApolloInterop.Classes.Api;
using ApolloInterop.Interfaces;

namespace DInvokeResolver
{
    public class DInvokeResolver : IWin32ApiResolver
    {
        public IntPtr GetLibraryAddress(Library library, string functionName, bool canLoadFromDisk = true, bool resolveForwards = true)
        {
            return DInvoke.DynamicInvoke.Generic.GetLibraryAddress(library.ToString(), functionName, canLoadFromDisk, resolveForwards);
        }

        public IntPtr GetLibraryAddress(Library library, short ordinal, bool canLoadFromDisk = true, bool resolveForwards = true)
        {
            return DInvoke.DynamicInvoke.Generic.GetLibraryAddress(library.ToString(), ordinal, canLoadFromDisk, resolveForwards);
        }

        public IntPtr GetLibraryAddress(Library library, string functionHash, long key, bool canLoadFromDisk = true, bool resolveForwards = true)
        {
            return DInvoke.DynamicInvoke.Generic.GetLibraryAddress(library.ToString(), functionHash, key, canLoadFromDisk, resolveForwards);
        }

        public T GetLibraryFunction<T>(Library library, string functionName, bool canLoadFromDisk = true, bool resolveForwards = true) where T : Delegate
        {
            return (T)Marshal.GetDelegateForFunctionPointer(GetLibraryAddress(library, functionName, canLoadFromDisk, resolveForwards), typeof(T));
        }

        public T GetLibraryFunction<T>(Library library, short ordinal, bool canLoadFromDisk = true, bool resolveForwards = true) where T : Delegate
        {
            return (T)Marshal.GetDelegateForFunctionPointer(GetLibraryAddress(library, ordinal, canLoadFromDisk, resolveForwards), typeof(T));
        }

        public T GetLibraryFunction<T>(Library library, string functionHash, long key, bool canLoadFromDisk = true, bool resolveForwards = true) where T : Delegate
        {
            return (T)Marshal.GetDelegateForFunctionPointer(GetLibraryAddress(library, functionHash, key, canLoadFromDisk, resolveForwards), typeof(T));
        }
    }
}
