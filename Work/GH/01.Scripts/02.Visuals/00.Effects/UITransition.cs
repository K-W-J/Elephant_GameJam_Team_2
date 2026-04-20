using System;
using DG.Tweening;
using UnityEngine;

namespace GH.Visuals.Effects
{
    public abstract class UITransition : MonoBehaviour
    {
        [SerializeField] protected float duration;
        [SerializeField] protected Ease ease = Ease.Linear;

        protected virtual void Awake()
        {
            Initialize();
        }

        public abstract void Initialize();
        public abstract void InEffect(bool immediate = false);
        public abstract void OutEffect(bool immediate = false);
    }
}