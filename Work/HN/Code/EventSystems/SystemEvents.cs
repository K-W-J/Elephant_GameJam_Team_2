using Core.EventSystems;
using UnityEngine;

namespace Work.HN.Code.EventSystems
{
    public static class SystemEvents
    {
        public static readonly RequestInjectEvent RequestInjectEvent = new RequestInjectEvent();
    }

    public class RequestInjectEvent : GameEvent
    {
        public MonoBehaviour injectable;

        public RequestInjectEvent Initializer(MonoBehaviour injectable)
        {
            this.injectable = injectable;
            return this;
        }
    }
}