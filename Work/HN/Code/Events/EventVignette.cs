using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Work.HN.Code.Events
{
    public class EventVignette : EventObject<EventDataSO>
    {
        [SerializeField] private Color color;
        [SerializeField] private float duration;

        private float _originIntensity;
        private Volume _volume;
        private Vignette _vignette;
        private Tween _activeTween;
        private Tween _waitTween;

        protected override void Awake()
        {
            base.Awake();

            _volume = FindAnyObjectByType<Volume>();
            _volume.profile.TryGet(out _vignette);
            
            _originIntensity = _vignette.intensity.value;
        }

        private void Start()
        {
            _vignette.intensity.value = 0;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            
            _activeTween?.Kill();
            _waitTween?.Kill();
        }

        protected override void HandleExecuteEvent(EventDataSO data)
        {
            _vignette.active = true;
            Active(true);

            _waitTween = DOVirtual.DelayedCall(data.duration, () =>
            {
                Active(false, () => _vignette.active = false);
            });
        }

        private void Active(bool isActive, Action callback = null)
        {
            float endValue = isActive ? _originIntensity : 0;

            if (isActive) _vignette.color.value = color;
            
            _activeTween = DOTween.To(() => _vignette.intensity.value,
                intensity => _vignette.intensity.value = intensity,
                endValue, duration).OnComplete(() => callback?.Invoke());
        }
    }
}