using System;
using System.Reflection;
using ColossalFramework.UI;

namespace SeparateBrushSizes
{
    /// <summary>
    /// The real Brush Options panel. Its parts are private, so they are reached by name.
    /// Going through the panel's own methods keeps Extra Landscaping Tools' changes to them working.
    /// </summary>
    public class GameBrushSliders : IBrushSliders
    {
        private const BindingFlags Any =
            BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        private static readonly FieldInfo SizeField = Field("m_BrushSizeSlider");
        private static readonly FieldInfo StrengthField = Field("m_BrushStrengthSlider");
        private static readonly MethodInfo GetSliderValue = Method("GetSliderValue", typeof(UISlider));
        private static readonly MethodInfo SetBrushSize = Method("SetBrushSize", typeof(float));
        private static readonly MethodInfo SetBrushStrength = Method("SetBrushStrength", typeof(float));

        private readonly BrushOptionPanel panel;
        private readonly UISlider sizeSlider;
        private readonly UISlider strengthSlider;

        public GameBrushSliders(BrushOptionPanel panel)
        {
            this.panel = panel;
            sizeSlider = (UISlider)SizeField.GetValue(panel);
            strengthSlider = (UISlider)StrengthField.GetValue(panel);
        }

        /// <summary>False before the panel has set itself up, and after the city has closed.</summary>
        public bool IsReady
        {
            get { return panel != null && sizeSlider != null && strengthSlider != null; }
        }

        public float SizeMin { get { return sizeSlider.minValue; } }
        public float SizeMax { get { return sizeSlider.maxValue; } }

        public float Size
        {
            get { return sizeSlider.value; }
            set { sizeSlider.value = value; }
        }

        public float Strength
        {
            get { return strengthSlider.value; }
            set { strengthSlider.value = value; }
        }

        public void Apply()
        {
            object size = GetSliderValue.Invoke(panel, new object[] { sizeSlider });
            SetBrushSize.Invoke(panel, new object[] { size });
            SetBrushStrength.Invoke(panel, new object[] { strengthSlider.value });
        }

        private static FieldInfo Field(string name)
        {
            FieldInfo field = typeof(BrushOptionPanel).GetField(name, Any);
            if (field == null) throw new MissingFieldException("BrushOptionPanel", name);
            return field;
        }

        private static MethodInfo Method(string name, Type argument)
        {
            MethodInfo method = typeof(BrushOptionPanel).GetMethod(name, Any, null, new Type[] { argument }, null);
            if (method == null) throw new MissingMethodException("BrushOptionPanel", name);
            return method;
        }
    }
}
