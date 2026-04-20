using UnityEngine;
using UnityEngine.UI;

namespace GH.Visuals.Effects
{
    public class ToggleRayCast : UITransition
    {
        [SerializeField] private Graphic targetGraphic;
        [SerializeField] private bool targetState = true;
        [SerializeField] private bool ignoreDurationOnIn;
        [SerializeField] private bool ignoreDurationOnOut;

        public override void Initialize()
        {
            if (!targetGraphic)
            {
                targetGraphic = GetComponent<Graphic>();
                if (!targetGraphic)
                {
                    Debug.LogError("ToggleRayCast requires a Graphic component to function.");
                }
            }

            targetGraphic.raycastTarget = !targetState;
        }

        public override async void InEffect(bool immediate = false)
        {
            if (!immediate && duration > 0 && !ignoreDurationOnIn)
                await Awaitable.WaitForSecondsAsync(duration);
            
            targetGraphic.raycastTarget = targetState;
        }

        public override async void OutEffect(bool immediate = false)
        {
            if (!immediate && duration > 0 && !ignoreDurationOnOut)
                await Awaitable.WaitForSecondsAsync(duration);
            targetGraphic.raycastTarget = !targetState;
        }
    }
}