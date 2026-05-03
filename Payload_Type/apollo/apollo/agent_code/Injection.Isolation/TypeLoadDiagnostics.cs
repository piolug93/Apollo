using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Injection.Isolation
{
    public static class TypeLoadDiagnostics
    {
        public static Type[] GetLoadableTypes(Assembly assembly, out string loadErrors)
        {
            try
            {
                loadErrors = string.Empty;
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                loadErrors = FormatLoaderExceptions(ex);
                return ex.Types
                    .Where(t => t != null)
                    .Cast<Type>()
                    .ToArray();
            }
        }

        private static string FormatLoaderExceptions(ReflectionTypeLoadException ex)
        {
            IEnumerable<string> loaderExceptions = ex.LoaderExceptions
                .Where(e => e != null)
                .Select(FormatLoaderException);

            string message = string.Join(Environment.NewLine, loaderExceptions);
            return string.IsNullOrEmpty(message)
                ? ex.Message
                : message;
        }

        private static string FormatLoaderException(Exception exception)
        {
            if (exception is FileNotFoundException fileNotFound && !string.IsNullOrEmpty(fileNotFound.FileName))
            {
                return $"{exception.GetType().FullName}: {exception.Message} FileName={fileNotFound.FileName}";
            }

            if (exception is FileLoadException fileLoad && !string.IsNullOrEmpty(fileLoad.FileName))
            {
                return $"{exception.GetType().FullName}: {exception.Message} FileName={fileLoad.FileName}";
            }

            return $"{exception.GetType().FullName}: {exception.Message}";
        }
    }
}
