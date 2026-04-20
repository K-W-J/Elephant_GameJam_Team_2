using System;
using Core.EventSystems;

namespace Work.HN.Code.EventSystems
{
    public static class CameraEvents
    {
        public static readonly CameraShakeEvent CameraShakeEvent = new CameraShakeEvent();
    }

    public class CameraShakeEvent : GameEvent
    {
        public float time;
        public float power;
        public Action onComplete;

        public CameraShakeEvent Initializer(float time, float power, Action onComplete = null)
        {
            this.time = time;
            this.power = power;
            this.onComplete = onComplete;
            return this;
        }
    }
}