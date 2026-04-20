using System;
using Ami.BroAudio;
using UnityEngine;
using Work.HN.Code.Dependencies;

namespace Work.HN.Code.Events
{
    public class EventSoundPlayer : MonoBehaviour
    {
        [SerializeField] private EventDataListSO eventList;
        [Inject] private EventManager _eventManager;

        private void Awake()
        {
            foreach (EventDataSO eventData in eventList.eventDataList)
            {
                _eventManager.AddListener<EventDataSO>(eventData, HandleExecuteEvent);
            }
        }

        private void OnDestroy()
        {
            foreach (EventDataSO eventData in eventList.eventDataList)
            {
                _eventManager.RemoveListener<EventDataSO>(eventData, HandleExecuteEvent);
            }
        }

        private void HandleExecuteEvent(EventDataSO evt)
        {
            if(evt.soundId == 0) return;

            BroAudio.Play(evt.soundId);
        }
    }
}