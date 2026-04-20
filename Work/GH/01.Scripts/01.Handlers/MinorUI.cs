using UnityEngine;

namespace GH.Handlers
{
    public abstract class MinorUI : MonoBehaviour
    {
        protected UIState parentUI;
        public void Initialize(UIState ui)
        {
            parentUI = ui;
        }

        public virtual void Show(){}
        public virtual void Hide(){}
    }
}