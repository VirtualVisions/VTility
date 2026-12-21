using TMPro;
using UnityEngine;
using VRC.SDK3.Data;

namespace VirtualVisions.VTility
{
    [RequireComponent(typeof(TMP_Dropdown))]
    public class DropdownElement : UsableElement
    {

        public TMP_Dropdown dropdown => Reference.GetFromSelf(ref m_dropdown, this);
        private TMP_Dropdown m_dropdown;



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



        public override void _OnComponentUsed()
        {
            SetValue(dropdown.value);
            base._OnComponentUsed();
        }


#if UNITY_EDITOR && !COMPILER_UDONSHARP
        protected override void _OnValidate()
        {
            EditorEventQueue.QueueEvent(() => { dropdown.AddUdonListener(this, nameof(_OnComponentUsed)); });
        }
#endif
    }
}