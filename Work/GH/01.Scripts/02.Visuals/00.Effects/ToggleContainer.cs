using GH.Visuals.Elements;
using UnityEngine;

namespace GH.Visuals.Effects
{
    public class ToggleContainer : UITransition
    {
        [SerializeField] private ElementContainer targetContainer;
        public override void Initialize()
        {
        }

        public async override void InEffect(bool immediate = false)
        {
            if (!immediate)
                await Awaitable.WaitForSecondsAsync(duration);
            targetContainer.Toggle();
        }

        public override void OutEffect(bool immediate = false)
        {
        }
    }
}