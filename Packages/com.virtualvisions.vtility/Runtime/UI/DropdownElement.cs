using TMPro;
using UnityEngine;
using VRC.SDK3.Data;

namespace VirtualVisions.VTility
{
    [RequireComponent(typeof(TMP_Dropdown))]
    public class DropdownElement : UsableElement
    {
        
        public TMP_Dropdown dropdown { get; private set; }
        
        
        
        public int value => m_callbackValue.Value().Int;
        public UdonAction onValueChanged => m_callbackValue.OnChanged();
        public void SetValue(int newValue) => dropdown.value = newValue;
        public void SetValueWithoutNotify(int newValue)
        {
            m_callbackValue.SetValue(newValue, true);
            dropdown.SetValueWithoutNotify(value);
        }

        private CallbackValue m_callbackValue => CallbackValueExtensions.BackingValueChangeCallback(ref m_callbackValueList, dropdown.value);
        private DataList m_callbackValueList;


        protected override void Init()
        {
            base.Init();
            dropdown = GetComponent<TMP_Dropdown>();
        }

        public override void _OnComponentUsed()
        {
            SetValue(dropdown.value);
            base._OnComponentUsed();
        }
        

#if UNITY_EDITOR && !COMPILER_UDONSHARP
        protected override void _OnValidate()
        {
            dropdown = GetComponent<TMP_Dropdown>();
            EditorEventQueue.QueueEvent(() =>
            {
                dropdown.AddUdonListener(this, nameof(_OnComponentUsed));
            });
        }
#endif
    }
}