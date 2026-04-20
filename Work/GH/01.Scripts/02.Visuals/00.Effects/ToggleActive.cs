using UnityEngine;

namespace GH.Visuals.Effects
{
    public class ToggleActive : UITransition
    {
        [SerializeField] private GameObject target;
        [SerializeField] private bool targetState = true;
        public override void Initialize()
        {
        }

        public override async void InEffect(bool immediate = false)
        {
            target.SetActive(!targetState);
            await Awaitable.WaitForSecondsAsync(duration);
            target.SetActive(targetState);
        }

        public override async void OutEffect(bool immediate = false)
        {
            target.SetActive(targetState);
            await Awaitable.WaitForSecondsAsync(duration);
            target.SetActive(!targetState);
        }
    }
}