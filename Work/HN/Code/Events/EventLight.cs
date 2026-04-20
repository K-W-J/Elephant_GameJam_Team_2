using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

namespace Work.HN.Code.Events
{
    public class EventLight : EventObject<EventDataSO>
    {
        [SerializeField] private List<Light2D> lightList;
        [SerializeField] private float duration;

        private readonly List<float> _originIntensities = new List<float>();
        private List<Tween> _tweenList = new List<Tween>();

        protected override void Awake()
        {
            base.Awake();

            foreach (Light2D item in lightList)
            {
                _tweenList.Add(null);
                _originIntensities.Add(item.intensity);
                item.intensity = 0;
            }
            
            _tweenList.Add(null);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            foreach (Tween tween in _tweenList)
            {
                tween?.Kill();
            }
        }

        protected override void HandleExecuteEvent(EventDataSO data)
        {
            Active(true);

            _tweenList[^1] = DOVirtual.DelayedCall(data.duration, () => Active(false));
        }

        private void Active(bool isActive)
        {
            for (int i = 0; i < lightList.Count; ++i)
            {
                Light2D item = lightList[i];
                float endValue = isActive ? _originIntensities[i] : 0;

                _tweenList[i] = DOTween.To(() => item.intensity,
                    intensity => item.intensity = intensity,
                    endValue, duration);
            }
        }
    }
}