using Core.EventSystems;
using UnityEngine;
using Work.HN.Code.EventSystems;

namespace Work.HN.Code.Events
{
    public class EventCamShaker : EventObject<EventDataSO>
    {
        [SerializeField] private GameEventChannelSO cameraChannel;
        [SerializeField] private float power;
        [SerializeField] private float durationAdder;

        protected override void HandleExecuteEvent(EventDataSO data)
        {
            cameraChannel.RaiseEvent(CameraEvents.CameraShakeEvent.Initializer(data.duration + durationAdder, power));
        }
    }
}