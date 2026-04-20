using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace Work.HN.Code.Shaders
{
    public class DistortionController : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer targetRenderer;

        private readonly int _targetHash = Shader.PropertyToID("_WaveDistanceFromCenter");
        private Material _material;

        private void Awake()
        {
            _material = targetRenderer.material;
        }

        public void Distortion(int cnt = 1, float distortionDuration = 1f, Action callback = null)
        {
            _material.SetFloat(_targetHash, 0);
            _material.DOFloat(1f, _targetHash, distortionDuration).OnComplete(() => callback?.Invoke());
        }

        public void Distortion(float playDuration, float distortionDuration = 1f, Action callback = null)
        {
            StartCoroutine(DistortionCoroutine(playDuration, distortionDuration));
        }

        private IEnumerator DistortionCoroutine(float playDuration, float distortionDuration = 1f, Action callback = null)
        {
            float startTime = Time.time;

            while (true)
            {
                Distortion(1, distortionDuration, callback);
                yield return new WaitForSeconds(distortionDuration);

                if (startTime + playDuration < Time.time) yield break;
            }
        }
    }
}