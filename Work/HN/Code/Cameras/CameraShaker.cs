using System;
using Core.EventSystems;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Serialization;
using Work.HN.Code.EventSystems;

namespace Work.HN.Code.Cameras
{
    public class CameraShaker : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO cameraChannel;
        [SerializeField] private CinemachineCamera cam;
        
        private CinemachineBasicMultiChannelPerlin _bPerlin;
        private Tween _prevTween = null;

        private void Awake()
        {
            Init();
            cameraChannel.AddListener<CameraShakeEvent>(HandleCameraShake);
        }

        private void OnDestroy()
        {
            cameraChannel.RemoveListener<CameraShakeEvent>(HandleCameraShake);
        }

        public void Init()
        {
            _bPerlin = cam.GetCinemachineComponent(CinemachineCore.Stage.Noise) as CinemachineBasicMultiChannelPerlin;

            if (_bPerlin == null)
            {
                Debug.LogWarning($"Perlin is null : {gameObject.name}");
                return;
            }
            
            _bPerlin.AmplitudeGain = 0;
        }

        public void HandleCameraShake(CameraShakeEvent evt)
        {
            if (_prevTween != null && _prevTween.IsActive())
            {
                _prevTween.Kill();
            }
            _bPerlin.AmplitudeGain = evt.power;
            _prevTween = DOTween.To
            (
                () => _bPerlin.AmplitudeGain,
                value => _bPerlin.AmplitudeGain = value,
                0,
                evt.time
            ).OnComplete(() => evt.onComplete?.Invoke());
        }
        
        public void StopShake()
        {
            if (_prevTween == null || !_prevTween.IsActive()) return;

            _prevTween.Kill();
            _prevTween = null;
            _bPerlin.AmplitudeGain = 0;
        }
    }
}