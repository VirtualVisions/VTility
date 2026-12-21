using System;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDK3.Data;

namespace VirtualVisions.VTility
{
    [RequireComponent(typeof(ToggleGroup))]
    public class TabListElement : CanvasElement
    {

        [SerializeField] private int _defaultIndex;
        [SerializeField] protected ToggleElement[] _tabEntries;

        public CallbackValue tabIndex => CallbackValueExtensions.BackingValueChangeCallback(ref m_tabIndex, _defaultIndex);
        private DataList m_tabIndex;

        private ToggleGroup m_group;

        protected override void Init()
        {
            base.Init();

            m_group = GetComponent<ToggleGroup>();

            UdonEvent callback = UdonEvent.Create(this, nameof(_OnTabPressed), nameof(_OnTabPressed_Value));
            foreach (ToggleElement element in _tabEntries)
            {
                if (!element) continue;
                element.onUsed.AddListener(callback);
                element.toggle.group = m_group;
            }

            if (_tabEntries.TryIndex(_defaultIndex, out ToggleElement defaultElement))
                defaultElement.SetValue(true);
        }

        /// <summary>
        /// Add a listener into the tabIndex value, while making sure the TabList has initialized first.
        /// </summary>
        public void AddListener(UdonEvent callback, bool invokeImmediate = false)
        {
            if (!_initialized) Init();
            tabIndex.OnChanged().AddListener(callback, invokeImmediate);
        }

        [NonSerialized] public DataToken _OnTabPressed_Value;
        public void _OnTabPressed()
        {
            ToggleElement button = _OnTabPressed_Value.CastReference<ToggleElement>();
            tabIndex.SetValue(Array.IndexOf(_tabEntries, button));
        }
    }
}