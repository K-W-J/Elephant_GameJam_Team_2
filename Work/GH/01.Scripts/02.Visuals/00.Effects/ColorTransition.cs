using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace GH.Visuals.Effects
{
    public class ColorTransition : UITransition
    {
        [SerializeField] private Graphic targetGraphic;
        public Color targetColor;
        private Color _originalColor;

        public override void Initialize()
        {
            if (!targetGraphic)
            {
                targetGraphic = GetComponent<Graphic>();
                if (!targetGraphic)
                    Debug.LogError("ColorTransition requires a Graphic component to function.");
            }
            
            _originalColor = targetGraphic.color;
        }

        public override void InEffect(bool immediate = false)
        {
            if (immediate)
                targetGraphic.color = targetColor;
            else
                targetGraphic.DOColor(targetColor, duration).SetEase(ease);
        }

        public override void OutEffect(bool immediate = false)
        {
            if (immediate)
                targetGraphic.color = _originalColor;
            else
                targetGraphic.DOColor(_originalColor, duration).SetEase(ease);
        }
    }
}