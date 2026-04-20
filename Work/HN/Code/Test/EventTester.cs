using UnityEngine;
using Work.HN.Code.Dependencies;
using Work.HN.Code.Events;

namespace Work.HN.Code.Test
{
    public class EventTester : MonoBehaviour
    {
        [SerializeField] private EventDataSO targetData;

        [Inject] private EventManager _eventManager;
        
        private void Print(EventDataSO eventData)
        {
            Debug.Log($"발행 : {eventData.eventName}");
        }
        
        [ContextMenu("AddListener")]
        public void AddListener()
        {
            _eventManager.AddListener<EventDataSO>(targetData, Print);
        }
        
        [ContextMenu("ExecuteEvent")]
        public void ExecuteEvent()
        {
            _eventManager.ExecuteEvent(targetData);
        }
        
        [ContextMenu("RemoveListener")]
        public void RemoveListener()
        {
            _eventManager.RemoveListener(targetData, Print);
        }
    }
}