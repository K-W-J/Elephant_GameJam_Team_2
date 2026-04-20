using System;
using GH.Visuals.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Work.HN.Code.Dependencies;
using Work.HN.Code.Events;

namespace GH.Visuals.Elements
{
    public class EventUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI eventText;
        [SerializeField] private UITransitionPlayer transitionPlayer;
        [SerializeField] private TextMeshProUGUI descriptionText;
        [SerializeField] private EventDataListSO eventList;
        [Inject] private EventManager _eventManager;
        
        private float _timer;

        private string _predictText;

        private void Awake()
        {
            _predictText = eventText?.text;

            if (_eventManager == null)
                return;
            foreach (var data in eventList.eventDataList)
            {
                _eventManager.AddListener<EventDataSO>(data, SetUpAndShow);
            }
        }

        private void OnDestroy()
        {
            if (_eventManager == null) return;
            foreach (var data in eventList.eventDataList)
            {
                _eventManager.RemoveListener(data, SetUpAndShow);
            }
        }
        public async void SetUpAndShow(EventDataSO evt)
        {
            _timer = evt.duration;
            var evtTxt = _predictText.Replace("{event}", evt.eventName);
            descriptionText.text = evt.description;
            transitionPlayer.PlayInEffects();
            while (_timer > 0)
            {
                _timer -= Time.deltaTime;
                eventText.text = evtTxt.Replace("{time}", $"{Mathf.CeilToInt(_timer)}");
                await Awaitable.NextFrameAsync();
            }
            transitionPlayer.PlayOutEffects();
        }
#if UNITY_EDITOR
        [SerializeField] private EventDataSO testData;
        [ContextMenu("Set Weather")]
        public void SetWeather() => SetUpAndShow(testData);
#endif
    }
}