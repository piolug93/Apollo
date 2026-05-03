using ApolloInterop.Classes.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Injection.Isolation
{
    public static class TechniqueTypeDiscovery
    {
        private const string TechniqueNamespace = "Injection.Techniques";
        private const string TechniqueNamespacePrefix = TechniqueNamespace + ".";

        public static string[] Filter(IEnumerable<string> techniques, string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return techniques.ToArray();
            }

            return techniques
                .Where(t => MatchesName(t, name))
                .ToArray();
        }

        public static string[] Filter(IEnumerable<string> techniques, IEnumerable<string> names)
        {
            string[] requestedNames = names
                .Where(n => !string.IsNullOrEmpty(n))
                .ToArray();

            if (requestedNames.Length == 0)
            {
                return techniques.ToArray();
            }

            return techniques
                .Where(t => requestedNames.Any(name => MatchesName(t, name)))
                .ToArray();
        }

        public static Type[] FilterTypes(IEnumerable<Type> types, string name)
        {
            return types
                .Where(IsTechniqueType)
                .Where(type => string.IsNullOrEmpty(name) || MatchesName(GetKey(type), name))
                .ToArray();
        }

        public static Type[] FilterTypes(IEnumerable<Type> types, IEnumerable<string> names)
        {
            string[] requestedNames = names
                .Where(n => !string.IsNullOrEmpty(n))
                .ToArray();

            return types
                .Where(IsTechniqueType)
                .Where(type => requestedNames.Length == 0 || requestedNames.Any(name => MatchesName(GetKey(type), name)))
                .ToArray();
        }

        public static bool IsTechniqueType(Type type)
        {
            return IsTechniqueNamespace(type.Namespace) &&
                   type.IsPublic &&
                   type.IsClass &&
                   type.IsVisible &&
                   !type.IsAbstract &&
                   typeof(InjectionTechnique).IsAssignableFrom(type);
        }

        public static string GetKey(Type type)
        {
            string typeName = type.FullName ?? type.Name;
            return typeName.StartsWith(TechniqueNamespacePrefix, StringComparison.Ordinal)
                ? typeName.Substring(TechniqueNamespacePrefix.Length)
                : typeName;
        }

        public static bool MatchesName(string technique, string name)
        {
            return technique.Equals(name, StringComparison.OrdinalIgnoreCase) ||
                   GetDisplayName(technique).Equals(name, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsTechniqueNamespace(string? ns)
        {
            return ns == TechniqueNamespace ||
                   (ns != null && ns.StartsWith(TechniqueNamespacePrefix, StringComparison.Ordinal));
        }

        private static string GetDisplayName(string technique)
        {
            return technique.Split('.').Last();
        }
    }
}
