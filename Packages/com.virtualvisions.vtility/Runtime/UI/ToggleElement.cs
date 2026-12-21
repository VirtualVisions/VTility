using UnityEngine;
using UnityEngine.UI;
using VRC.SDK3.Data;

namespace VirtualVisions.VTility
{
    [RequireComponent(typeof(Toggle))]
    public class ToggleElement : UsableElement
    {

        [Header("Toggle")]
        [SerializeField] protected VRCTweenActionUdon _toggleTweenOn;
        [SerializeField] protected VRCTweenActionUdon _toggleTweenOff;

        
        
        public Toggle toggle => Reference.GetFromSelf(ref m_toggle, this);
        private Toggle m_toggle;


        public bool value => m_callbackValue.Value().Boolean;
        public UdonAction onValueChanged => m_callbackValue.OnChanged();
        public void SetValue(bool newValue) => toggle.isOn = newValue;

        public void SetValueWithoutNotify(bool newValue)
        {
            m_callbackValue.SetValue(newValue, true);
            toggle.SetIsOnWithoutNotify(value);
            VRCTweenActionUdon tween = newValue ? _toggleTweenOn : _toggleTweenOff;
            if (tween) tween._RunTween();
        }

        private CallbackValue m_callbackValue => CallbackValueExtensions.BackingValueChangeCallback(ref m_callbackValueList, toggle.isOn);
        private DataList m_callbackValueList;



        public override void _OnComponentUsed()
        {
            m_callbackValue.SetValue(toggle.isOn);
            base._OnComponentUsed();
            VRCTweenActionUdon tween = value ? _toggleTweenOn : _toggleTweenOff;
            if (tween) tween._RunTween();
        }

#if UNITY_EDITOR && !COMPILER_UDONSHARP
        protected override void _OnValidate()
        {
            EditorEventQueue.QueueEvent(() => { toggle.AddUdonListener(this, nameof(_OnComponentUsed)); });
        }
#endif
    }
}