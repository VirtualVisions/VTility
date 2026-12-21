using TMPro;
using UnityEngine;
using VRC.SDK3.Data;

namespace VirtualVisions.VTility
{
    [RequireComponent(typeof(TMP_InputField))]
    public class TextInputElement : UsableElement
    {
        
        public TMP_InputField inputField { get; private set; }

        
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


        protected override void Init()
        {
            base.Init();
            inputField = GetComponent<TMP_InputField>();
        }

        public override void _OnComponentUsed()
        {
            SetValue(inputField.text);
            base._OnComponentUsed();
        }
        
#if UNITY_EDITOR && !COMPILER_UDONSHARP
        protected override void _OnValidate()
        {
            inputField = GetComponent<TMP_InputField>();
            EditorEventQueue.QueueEvent(() =>
            {
                inputField.AddUdonListener(this, nameof(_OnComponentUsed));
            });
        }
#endif
    }
}