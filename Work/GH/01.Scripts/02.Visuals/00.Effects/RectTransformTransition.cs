using DG.Tweening;
using UnityEngine;

namespace GH.Visuals.Effects
{
    public class RectTransformTransition : UITransition
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private Vector2 targetOffset;
        [SerializeField] private Vector2 targetScale = Vector2.one;
        [SerializeField] private float targetRotation;

        private Vector2 _targetPosition;
        private Vector2 _originalPosition;
        private Vector2 _originalScale;
        private float _originalRotation;
        
        public override void Initialize()
        {
            if (target == null)
            {
                target = GetComponent<RectTransform>();
                if (target == null)
                {
                    Debug.LogError("RectTransformTransition requires a RectTransform component to function.");
                }
            }
            
            _originalPosition = target.anchoredPosition;
            _originalScale = target.localScale;
            _originalRotation = target.eulerAngles.z;
            
            _targetPosition = _originalPosition + targetOffset;
        }

        public override void InEffect(bool immediate = false)
        {
            if (target == null)
                return;

            if (immediate)
            {
                target.anchoredPosition = _targetPosition;
                target.localScale = targetScale;
                target.eulerAngles = new Vector3(0, 0, targetRotation);
            }
            else
            {
                target.DOAnchorPos(_targetPosition, duration).SetEase(ease);
                target.DOScale(targetScale, duration).SetEase(ease);
                target.DORotate(new Vector3(0, 0, targetRotation), duration).SetEase(ease);
            }
        }

        public override void OutEffect(bool immediate = false)
        {
            if (target == null)
                return;

            if (immediate)
            {
                target.anchoredPosition = _originalPosition;
                target.localScale = _originalScale;
                target.eulerAngles = new Vector3(0, 0, _originalRotation);
            }
            else
            {
                target.DOAnchorPos(_originalPosition, duration).SetEase(ease);
                target.DOScale(_originalScale, duration).SetEase(ease);
                target.DORotate(new Vector3(0, 0, _originalRotation), duration).SetEase(ease);
            }
        }

#if UNITY_EDITOR
        [Header("Editor Only")]
        [SerializeField] private RectTransform copyRectTransform;

        public RectTransformTransition(Vector2 originalPosition)
        {
            _originalPosition = originalPosition;
        }

        [ContextMenu("Copy Target RectTransform Properties")]
        public void CopyRectTransformProperties()
        {
            if (copyRectTransform == null || target == null)
            {
                Debug.LogError("Copy RectTransform Properties failed: copyRectTransform or target is not assigned.");
                return;
            }

            targetOffset = copyRectTransform.anchoredPosition - target.anchoredPosition;
            targetScale = copyRectTransform.localScale;
            targetRotation = copyRectTransform.eulerAngles.z > 180 ? copyRectTransform.eulerAngles.z - 360 : copyRectTransform.eulerAngles.z;
        }
#endif
    }
}