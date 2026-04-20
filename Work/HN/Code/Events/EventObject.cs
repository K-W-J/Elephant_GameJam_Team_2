using System;
using UnityEngine;
using Work.HN.Code.Dependencies;

namespace Work.HN.Code.Events
{
    public abstract class EventObject<T> : MonoBehaviour where T : EventDataSO
    {
        [SerializeField] protected T eventData;
        
        [Inject] protected EventManager _eventManager;
        
        protected virtual void Awake()
        {
            _eventManager.AddListener<T>(eventData, HandleExecuteEvent);
        }

        protected virtual void OnDestroy()
        {
            _eventManager.RemoveListener<T>(eventData, HandleExecuteEvent);
        }

        protected abstract void HandleExecuteEvent(T data);
    }
}