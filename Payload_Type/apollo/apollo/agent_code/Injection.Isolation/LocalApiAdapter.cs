using ApolloInterop.Classes;
using ApolloInterop.Classes.Api;
using ApolloInterop.Interfaces;
using System;
using System.Runtime.InteropServices;

namespace Injection.Isolation
{
    internal sealed class LocalApiAdapter : IApi
    {
        private readonly RemoteApiBridge _apiBridge;

        public LocalApiAdapter(RemoteApiBridge apiBridge)
        {
            _apiBridge = apiBridge;
        }

        public IntPtr GetLibraryAddress(Library library, string functionName, bool canLoadFromDisk = true, bool resolveForwards = true)
        {
            return _apiBridge.GetLibraryAddress(library, functionName, canLoadFromDisk, resolveForwards);
        }

        public IntPtr GetLibraryAddress(Library library, short ordinal, bool canLoadFromDisk = true, bool resolveForwards = true)
        {
            return _apiBridge.GetLibraryAddress(library, ordinal, canLoadFromDisk, resolveForwards);
        }

        public IntPtr GetLibraryAddress(Library library, string functionHash, long key, bool canLoadFromDisk = true, bool resolveForwards = true)
        {
            return _apiBridge.GetLibraryAddress(library, functionHash, key, canLoadFromDisk, resolveForwards);
        }

        public T GetLibraryFunction<T>(Library library, string functionName, bool canLoadFromDisk = true, bool resolveForwards = true) where T : Delegate
        {
            return CreateDelegate<T>(GetLibraryAddress(library, functionName, canLoadFromDisk, resolveForwards));
        }

        public T GetLibraryFunction<T>(Library library, short ordinal, bool canLoadFromDisk = true, bool resolveForwards = true) where T : Delegate
        {
            return CreateDelegate<T>(GetLibraryAddress(library, ordinal, canLoadFromDisk, resolveForwards));
        }

        public T GetLibraryFunction<T>(Library library, string functionHash, long key, bool canLoadFromDisk = true, bool resolveForwards = true) where T : Delegate
        {
            return CreateDelegate<T>(GetLibraryAddress(library, functionHash, key, canLoadFromDisk, resolveForwards));
        }

        public string NewUUID()
        {
            return _apiBridge.NewUUID();
        }

        public RSAKeyGenerator NewRSAKeyPair(int szKey)
        {
            throw UnsupportedApiMember(nameof(NewRSAKeyPair));
        }

        public ICryptographySerializer NewEncryptedJsonSerializer(string uuid, Type cryptoType, string key = "")
        {
            throw UnsupportedApiMember(nameof(NewEncryptedJsonSerializer));
        }

        private static T CreateDelegate<T>(IntPtr functionHandle) where T : Delegate
        {
            if (functionHandle == IntPtr.Zero)
            {
                throw new InvalidOperationException("WinAPI resolver returned a null function pointer.");
            }

            return (T)Marshal.GetDelegateForFunctionPointer(functionHandle, typeof(T));
        }

        private static NotSupportedException UnsupportedApiMember(string memberName)
        {
            return new NotSupportedException(
                $"{memberName} is not available inside an isolated injection technique AppDomain. " +
                "Only WinAPI address resolution and local delegate creation are bridged.");
        }
    }
}
