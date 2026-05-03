using ApolloInterop.Classes.Api;
using ApolloInterop.Interfaces;
using System;

namespace Injection.Isolation
{
    public sealed class RemoteApiBridge : MarshalByRefObject
    {
        private readonly IApi _api;

        public RemoteApiBridge(IApi api)
        {
            _api = api;
        }

        public IntPtr GetLibraryAddress(Library library, string functionName, bool canLoadFromDisk = true, bool resolveForwards = true)
        {
            return _api.GetLibraryAddress(library, functionName, canLoadFromDisk, resolveForwards);
        }

        public IntPtr GetLibraryAddress(Library library, short ordinal, bool canLoadFromDisk = true, bool resolveForwards = true)
        {
            return _api.GetLibraryAddress(library, ordinal, canLoadFromDisk, resolveForwards);
        }

        public IntPtr GetLibraryAddress(Library library, string functionHash, long key, bool canLoadFromDisk = true, bool resolveForwards = true)
        {
            return _api.GetLibraryAddress(library, functionHash, key, canLoadFromDisk, resolveForwards);
        }

        public string NewUUID()
        {
            return _api.NewUUID();
        }

        public override object InitializeLifetimeService()
        {
            return null!;
        }
    }
}
