using System;
using System.Reflection;

namespace Injection.Techniques
{
    public static class TechniqueCatalog
    {
        public static Assembly Assembly => typeof(TechniqueCatalog).Assembly;

        public static Type DefaultTechniqueType => typeof(CreateRemoteThread.CreateRemoteThread);
    }
}
