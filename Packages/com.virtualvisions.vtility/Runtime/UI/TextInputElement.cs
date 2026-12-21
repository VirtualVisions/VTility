using TMPro;
using UnityEngine;
using VRC.SDK3.Data;

namespace VirtualVisions.VTility
{
    [RequireComponent(typeof(TMP_InputField))]
    public class TextInputElement : UsableElement
    {

        public TMP_InputField inputField => Reference.GetFromSelf(ref m_inputField, this);
        private TMP_InputField m_inputField;


        public string value => m_callbackValue.Value().String;
        public UdonAction onValueChanged => m_callbackValue.OnChanged();
        public void SetValue(string newValue) => inputField.text = newValue;

        public void SetValueWithoutNotify(string newValue)
        {
            m_callbackValue.SetValue(newValue, true);
            inputField.SetTextWithoutNotify(value);
        }

        private CallbackValue m_callbackValue => CallbackValueExtensions.BackingValueChangeCallback(ref m_callbackValueList, inputField.text);
        private DataList m_callbackValueList;


        public override void _OnComponentUsed()
        {
            SetValue(inputField.text);
            base._OnComponentUsed();
        }

#if UNITY_EDITOR && !COMPILER_UDONSHARP
        protected override void _OnValidate()
        {
            EditorEventQueue.QueueEvent(() => { inputField.AddUdonListener(this, nameof(_OnComponentUsed)); });
        }
#endif
    }
}