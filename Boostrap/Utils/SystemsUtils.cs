using System;
using System.Collections.Generic;

using Unity.Entities;

namespace Logic.Boostrap.Utils
{
    public static class SystemsUtils
    {
        public static List<Type> GetISystemsFromNamespaces(string partNamespace)
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            var result = new List<Type>();

            foreach (var assembly in assemblies)
            {
                Type[] types;

                try
                {
                    types = assembly.GetTypes();
                }
                catch
                {
                    continue;
                }

                foreach (var type in types)
                {
                    if (type.IsAbstract) continue;
                    if (!typeof(ISystem).IsAssignableFrom(type)) continue;
                
                    if (type.Namespace != null && type.Namespace.Contains(partNamespace))
                    {
                        result.Add(type);
                    }
                }
            }

            return result;
        }
    }
}