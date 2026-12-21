using UnityEngine;
using UnityEngine.UI;
using VRC.SDK3.Data;

namespace VirtualVisions.VTility
{
    [RequireComponent(typeof(Toggle))]
    public class ToggleElement : UsableElement
    {
        
        public Toggle toggle { get; private set; }



        public bool value => m_callbackValue.Value().Boolean;
        public UdonAction onValueChanged => m_callbackValue.OnChanged();
        public void SetValue(bool newValue) => toggle.isOn = newValue;
        public void SetValueWithoutNotify(bool newValue)
        {
            m_callbackValue.SetValue(newValue, true);
            toggle.SetIsOnWithoutNotify(value);
        }

        private CallbackValue m_callbackValue => CallbackValueExtensions.BackingValueChangeCallback(ref m_callbackValueList, toggle.isOn);
        private DataList m_callbackValueList;


        protected override void Init()
        {
            base.Init();
            toggle = GetComponent<Toggle>();
        }

        public override void _OnComponentUsed()
        {
            m_callbackValue.SetValue(toggle.isOn);
            base._OnComponentUsed();
        }

#if UNITY_EDITOR && !COMPILER_UDONSHARP
        protected override void _OnValidate()
        {
            toggle = GetComponent<Toggle>();
            EditorEventQueue.QueueEvent(() =>
            {
                toggle.AddUdonListener(this, nameof(_OnComponentUsed));
            });
        }
#endif
    }
}