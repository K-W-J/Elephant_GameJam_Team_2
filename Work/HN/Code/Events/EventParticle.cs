using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using Work.HN.Code.Test;

namespace Work.HN.Code.Events
{
    public class EventParticle : EventObject<EventDataSO>
    {
        [SerializeField] private ParticleSystem particle;

        private Tween _tween;
        
        protected override void HandleExecuteEvent(EventDataSO data)
        {
            particle.Play();

            _tween = DOVirtual.DelayedCall(data.duration, StopParticle);
        }
        
        protected virtual void StopParticle()
        {
            particle.Stop();
        }

        protected override void OnDestroy()
        {
            _tween?.Kill();
            
            base.OnDestroy();
        }
    }
}