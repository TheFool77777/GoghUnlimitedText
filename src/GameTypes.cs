using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace GoghUnlimitedText
{
    internal static class GameTypes
    {
        private static readonly Dictionary<string, Assembly> AssemblyCache =
            new Dictionary<string, Assembly>(StringComparer.Ordinal);

        public static Type Resolve(string assemblyName, string fullName)
        {
            Assembly assembly = LoadAssembly(assemblyName);
            if (assembly != null)
            {
                Type type = assembly.GetType("Il2Cpp" + fullName, false)
                    ?? assembly.GetType(fullName, false);
                if (type != null) return type;
            }

            return AccessTools.TypeByName("Il2Cpp" + fullName)
                ?? AccessTools.TypeByName(fullName);
        }

        private static Assembly LoadAssembly(string name)
        {
            if (AssemblyCache.TryGetValue(name, out Assembly cached)) return cached;

            Assembly assembly = TryLoad("Il2Cpp" + name) ?? TryLoad(name);
            if (assembly == null)
            {
                foreach (Assembly loaded in AppDomain.CurrentDomain.GetAssemblies())
                {
                    string loadedName = loaded.GetName().Name;
                    if (loadedName == name || loadedName == "Il2Cpp" + name)
                    {
                        assembly = loaded;
                        break;
                    }
                }
            }

            AssemblyCache[name] = assembly;
            return assembly;
        }

        private static Assembly TryLoad(string name)
        {
            try { return Assembly.Load(name); }
            catch { return null; }
        }
    }
}
