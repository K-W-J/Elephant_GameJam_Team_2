using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Work.HN.Code.Dependencies;
using Random = UnityEngine.Random;

namespace Work.HN.Code.Events
{
    [Provide, DefaultExecutionOrder(-5)]
    public class EventManager : MonoBehaviour, IDependencyProvider
    {
        [SerializeField] private EventDataListSO eventList;
        [SerializeField] private float eventTerm;
        
        public int EventCount { get; private set; }

        public bool IsStop
        {
            get => _isStop;
            set
            {
                if (_isStop && value == false)
                {
                    _lastEventTime = Time.time;
                }

                _isStop = value;
            }
        }

        private Dictionary<EventDataSO, Action<EventDataSO>> _executorPairs;
        private Dictionary<EventDataSO, Dictionary<Delegate, Action<EventDataSO>>> _lookUp;
        private float _lastEventTime;
        private bool _isStop;
        private Coroutine _resetCoroutine;
        private EventDataSO _prevEvent;

        private void Awake()
        {
            InitDictionaries();
        }

        private void OnDestroy()
        {
            if (_resetCoroutine != null)
                StopCoroutine(_resetCoroutine);
        }

        #region Delegate logic

        private void InitDictionaries()
        {
            _executorPairs = new Dictionary<EventDataSO, Action<EventDataSO>>();
            _lookUp = new Dictionary<EventDataSO, Dictionary<Delegate, Action<EventDataSO>>>();

            foreach (EventDataSO eventData in eventList.eventDataList)
            {
                _executorPairs.Add(eventData, null);
                _lookUp.Add(eventData, new Dictionary<Delegate, Action<EventDataSO>>());
            }
        }

        public void AddListener<T>(EventDataSO eventData, Action<T> handler) where T : EventDataSO
        {
            if (_lookUp[eventData].ContainsKey(handler)) return;

            Action<EventDataSO> castHandler = (e) => handler?.Invoke((T)e);

            _lookUp[eventData][handler] = castHandler;

            _executorPairs[eventData] += castHandler;
        }

        public void ExecuteEvent(EventDataSO eventData)
        {
            _executorPairs[eventData]?.Invoke(eventData);
        }

        public void RemoveListener(EventDataSO eventData, Action<EventDataSO> handler)
        {
            if (_lookUp[eventData].TryGetValue(handler, out Action<EventDataSO> castHandler))
            {
                if (_executorPairs.TryGetValue(eventData, out Action<EventDataSO> action))
                {
                    _lookUp[eventData].Remove(handler);

                    action -= castHandler;
                    _executorPairs[eventData] = action;
                }
            }
        }

        public void RemoveListener<T>(EventDataSO eventData, Action<T> handler)
        {
            if (_lookUp[eventData].TryGetValue(handler, out Action<EventDataSO> castHandler))
            {
                if (_executorPairs.TryGetValue(eventData, out Action<EventDataSO> action))
                {
                    _lookUp[eventData].Remove(handler);

                    action -= castHandler;
                    _executorPairs[eventData] = action;
                }
            }
        }

        public void Clear()
        {
            _executorPairs.Clear();
            _lookUp.Clear();
        }

        #endregion

        private void Update()
        {
            if (IsStop) return;

            EventCount = Mathf.CeilToInt(_lastEventTime + eventTerm - Time.time);

            if (EventCount == 0)
            {
                _lastEventTime = Time.time;
                EventDataSO randomEvent = ExecuteRandomEvent();
                _prevEvent = randomEvent;
                _resetCoroutine = StartCoroutine(ResetCoroutine(randomEvent));
            }
        }

        private EventDataSO ExecuteRandomEvent()
        {
            List<EventDataSO> dataList = eventList.eventDataList.Where(evt => evt != _prevEvent).ToList();
            
            int randIdx = Random.Range(0, dataList.Count);
            EventDataSO randomEvent = dataList[randIdx];
            ExecuteEvent(randomEvent);
            return randomEvent;
        }

        private IEnumerator ResetCoroutine(EventDataSO eventData)
        {
            IsStop = true;
            yield return new WaitForSeconds(eventData.duration);
            IsStop = false;
        }
    }
}