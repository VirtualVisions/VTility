using UnityEngine;
using UnityEngine.UI;
using VRC.SDK3.Data;

namespace VirtualVisions.VTility
{
    [RequireComponent(typeof(Slider))]
    public class SliderElement : UsableElement
    {

        public Slider slider { get; private set; }


        public float value => m_callbackValue.Value().Float;
        public UdonAction onValueChanged => m_callbackValue.OnChanged();
        public void SetValue(float newValue) => slider.value = newValue;
        public void SetValueWithoutNotify(float newValue)
        {
            m_callbackValue.SetValue(newValue, true);
            slider.SetValueWithoutNotify(value);
        }

        private CallbackValue m_callbackValue => CallbackValueExtensions.BackingValueChangeCallback(ref m_callbackValueList, slider.value);
        private DataList m_callbackValueList;
        


        protected override void Init()
        {
            base.Init();
            slider = GetComponent<Slider>();
        }

        public override void _OnComponentUsed()
        {
            SetValue(slider.value);
            base._OnComponentUsed();
        }


#if UNITY_EDITOR && !COMPILER_UDONSHARP
        protected override void _OnValidate()
        {
            slider = GetComponent<Slider>();
            EditorEventQueue.QueueEvent(() => { slider.AddUdonListener(this, nameof(_OnComponentUsed)); });
        }
#endif
    }
}