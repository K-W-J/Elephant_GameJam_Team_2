using Core;
using GH.Visuals.Effects;
using UnityEngine;

namespace GH.Handlers
{
    public class EndingUI : UIState
    {
        [SerializeField] private UITransitionPlayer showTransition;
        [SerializeField] private float timeMultiplier = 0.5f; 

        public override void Show()
        {
            base.Show();
            showTransition?.PlayInEffects();
            
            Time.timeScale = timeMultiplier;
        }
        
        public override void Hide()
        {
            showTransition?.PlayOutEffects();
            Time.timeScale = 1f;
            base.Hide();
        }

        public void ShowEnding()=>UIEventChannel.RaiseEvent(UIEvents.ChangeUIState.Initialize(UIStateType.Ending));
        public void ShowMainHud() => UIEventChannel.RaiseEvent(UIEvents.ChangeUIState.Initialize(UIStateType.MainHud));
    }
}