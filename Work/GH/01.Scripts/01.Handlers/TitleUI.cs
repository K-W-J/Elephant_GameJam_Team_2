using Core;
using GH.Visuals.Effects;
using UnityEngine;

namespace GH.Handlers
{
    public class TitleUI : UIState
    {
        [SerializeField] private UITransitionPlayer hideTransition;
        
        public void OnStartButtonClicked()
        {
            hideTransition.PlayInEffects();
            UIEventChannel?.RaiseEvent(UIEvents.GameStartedEvent);
        }

        public void ChangeUI()
        {
            UIEventChannel?.RaiseEvent(UIEvents.ChangeUIState.Initialize(UIStateType.MainHud));
        }
        
        public void OnExitButtonClicked()=>Application.Quit();
    }
}