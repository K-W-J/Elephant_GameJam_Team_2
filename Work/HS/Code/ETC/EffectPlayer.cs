using System;
using UnityEngine;

namespace Work.HS.Code.ETC
{
    public class EffectPlayer : MonoBehaviour
    {
        private ParticleSystem []_particleSystem;
        public float Duration { get; private set; }

        private void Awake()
        {
            _particleSystem = GetComponentsInChildren<ParticleSystem>();
            Duration = _particleSystem[0].main.duration;
        }

        public async void PlayEffect(Vector3 position, Quaternion rotation)
        {
            try
            {
                transform.position = position;
                transform.rotation = rotation;
            
                await Awaitable.WaitForSecondsAsync(Duration);
                if (gameObject != null)
                    Destroy(gameObject);
            }
            catch (Exception e)
            {
                Debug.Log(e);
            }
        }
    }
}
