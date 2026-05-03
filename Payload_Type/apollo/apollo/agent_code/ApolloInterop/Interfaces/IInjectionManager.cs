using ApolloInterop.Classes.Core;
using System;

namespace ApolloInterop.Interfaces
{
    public interface IInjectionManager
    {
        InjectionTechniqueInfo[] GetTechniques();
        bool SetTechnique(string technique);
        InjectionTechnique CreateInstance(byte[] code, int pid);
        InjectionTechnique CreateInstance(byte[] code, IntPtr hProcess);
        InjectionTechniqueCandidate[] DiscoverTechniques(byte[] assembly, string name);
        InjectionTechniqueInfo[] LoadTechnique(byte[] assembly, string name);
        InjectionTechniqueInfo[] LoadTechnique(byte[] assembly, string name, bool isolated);
        InjectionTechniqueInfo[] LoadTechnique(byte[] assembly, string[] techniqueNames, bool isolated, string domainName);
        InjectionTechniqueInfo[] LoadTechnique(byte[] assembly, string[] techniqueNames, bool isolated, string domainName, bool perTechniqueDomain);
        bool UnloadTechniqueDomain(string domainId);

        InjectionTechniqueInfo GetCurrentTechnique();
    }
}
