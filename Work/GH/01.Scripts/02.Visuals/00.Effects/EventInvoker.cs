using System;
using UnityEngine;
using UnityEngine.Events;

namespace GH.Visuals.Effects
{
    public class EventInvoker : UITransition
    {
        [SerializeField] private bool invokeOnInEffect = false;
        public UnityEvent Event;

        public override void Initialize()
        {
        }

        public override void InEffect(bool immediate = false)
        {
            if (invokeOnInEffect && !immediate)
            {
                InvokeEvent();
            }
        }

        public override void OutEffect(bool immediate = false)
        {
            if (!invokeOnInEffect && !immediate)
            {
                InvokeEvent();
            }
        }

        private async void InvokeEvent()
        {
            await Awaitable.WaitForSecondsAsync(duration);

            Event.Invoke();
        }
    }
}