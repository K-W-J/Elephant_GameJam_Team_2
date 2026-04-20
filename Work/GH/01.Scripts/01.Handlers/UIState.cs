using System;
using System.Collections.Generic;
using Core.EventSystems;
using UnityEngine;
using UnityEngine.UI;

namespace GH.Handlers
{
    public abstract class UIState : MonoBehaviour
    {
        [field : SerializeField] public GameEventChannelSO UIEventChannel { get; protected set; }
        [SerializeField] protected Canvas canvas;
        [SerializeField] protected GraphicRaycaster graphicRaycaster;
        [field: SerializeField] public UIStateType StateType { get; private set; } = UIStateType.None;

        private Dictionary<Type, MinorUI> _minorUIs = new Dictionary<Type, MinorUI>();
        private void Awake()
        {
            _minorUIs = new Dictionary<Type, MinorUI>(GetComponentsInChildren<MinorUI>().Length);
            foreach (var minorUI in GetComponentsInChildren<MinorUI>())
            {
                _minorUIs.Add(minorUI.GetType(), minorUI);
                minorUI.Initialize(this);
            }
        }

        public virtual void Show()
        {
            ToggleCanvas(true);
            foreach (var minorUI in _minorUIs.Values)
            {
                minorUI.Show();
            }
        }

        public virtual void Hide()
        {
            ToggleCanvas(false);
            foreach (var minorUI in _minorUIs.Values)
            {
                minorUI.Hide();
            }
        }

        private void ToggleCanvas(bool isActive)
        {
            if (canvas)
                canvas.enabled = isActive;
            if (graphicRaycaster)
                graphicRaycaster.enabled = isActive;
        }
#if UNITY_EDITOR
        [ContextMenu("Show Canvas")]
        public void ShowCanvas() => ToggleCanvas(true);
        [ContextMenu("Hide Canvas")]
        public void HideCanvas() => ToggleCanvas(false);
#endif
    }

    public enum UIStateType
    {
        None,
        Title,
        MainHud,
        Upgrade,
        Ending
    }
}