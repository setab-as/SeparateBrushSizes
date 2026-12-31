using System;
using System.Collections.Generic;
using System.Reflection;

namespace SeparateBrushSizes
{
    /// <summary>
    /// Ditch is the Shift tool plus a flag kept by Extra Landscaping Tools.
    /// Every copy of that mod is watched, whatever its namespace, because a renamed
    /// version may be in use and an unused copy can still be loaded beside it.
    /// </summary>
    public class DitchFlag
    {
        private readonly List<FieldInfo> flags = new List<FieldInfo>();

        public DitchFlag(IEnumerable<Assembly> assemblies)
        {
            foreach (Assembly assembly in assemblies)
            {
                foreach (Type type in TypesIn(assembly))
                {
                    if (type == null || type.Name != "TerrainToolDetour") continue;
                    FieldInfo field = type.GetField("isDitch", BindingFlags.Public | BindingFlags.Static);
                    if (field != null && field.FieldType == typeof(bool)) flags.Add(field);
                }
            }
        }

        public bool IsSet
        {
            get
            {
                foreach (FieldInfo flag in flags)
                    if ((bool)flag.GetValue(null)) return true;
                return false;
            }
        }

        // Some mods refer to other mods that are not installed, so not every type can be read.
        private static Type[] TypesIn(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException e)
            {
                return e.Types;
            }
            catch (Exception)
            {
                return Type.EmptyTypes;
            }
        }
    }
}
