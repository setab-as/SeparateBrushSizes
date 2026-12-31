using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace SeparateBrushSizes
{
    public class BrushSetting
    {
        [XmlAttribute] public string Tool;
        /// <summary>Position of the size slider, not the size in metres.</summary>
        [XmlAttribute] public float Size;
        [XmlAttribute] public float Strength;
    }

    /// <summary>The last size and strength used with each tool.</summary>
    public class BrushMemory
    {
        private readonly Dictionary<string, BrushSetting> settings = new Dictionary<string, BrushSetting>();

        /// <summary>True when there are changes that have not been saved.</summary>
        public bool Dirty { get; private set; }

        /// <summary>A missing or damaged file gives an empty memory, so every tool uses its default.</summary>
        public static BrushMemory Load(string path)
        {
            BrushMemory memory = new BrushMemory();
            try
            {
                if (!File.Exists(path)) return memory;
                using (FileStream stream = File.OpenRead(path))
                {
                    foreach (BrushSetting s in (BrushSetting[])Serializer().Deserialize(stream))
                        if (!string.IsNullOrEmpty(s.Tool)) memory.settings[s.Tool] = s;
                }
            }
            catch (Exception)
            {
                memory.settings.Clear();
            }
            return memory;
        }

        public void Save(string path)
        {
            BrushSetting[] all = new BrushSetting[settings.Count];
            settings.Values.CopyTo(all, 0);
            using (MemoryStream buffer = new MemoryStream())
            {
                Serializer().Serialize(buffer, all);
                File.WriteAllBytes(path, buffer.ToArray());
            }
            Dirty = false;
        }

        public bool TryGet(string tool, out float size, out float strength)
        {
            BrushSetting s;
            bool found = settings.TryGetValue(tool, out s);
            size = found ? s.Size : 0f;
            strength = found ? s.Strength : 0f;
            return found;
        }

        public void Set(string tool, float size, float strength)
        {
            BrushSetting s;
            if (!settings.TryGetValue(tool, out s))
            {
                s = new BrushSetting();
                s.Tool = tool;
                settings[tool] = s;
            }
            else if (s.Size == size && s.Strength == strength) return;
            s.Size = size;
            s.Strength = strength;
            Dirty = true;
        }

        public void Clear()
        {
            settings.Clear();
            Dirty = true;
        }

        private static XmlSerializer Serializer()
        {
            return new XmlSerializer(typeof(BrushSetting[]), new XmlRootAttribute("BrushSizes"));
        }
    }
}
