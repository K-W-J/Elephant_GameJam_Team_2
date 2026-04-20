using System;
using UnityEngine;

namespace GH.Visuals.Effects
{
    public class UITransitionPlayer : MonoBehaviour
    {
        private UITransition[] _transitions;

        private void OnEnable()
        {
            _transitions = GetComponentsInChildren<UITransition>();
        }

        private void OnDisable()
        {
            if (_transitions == null || _transitions.Length == 0)
                return;

            foreach (var effect in _transitions)
            {
                effect.OutEffect(true);
            }
        }
        
        public void Initialize()
        {
            if (_transitions == null || _transitions.Length == 0)
                return;

            foreach (var effect in _transitions)
            {
                effect.Initialize();
            }
        }

        public void PlayInEffects(bool isImmediate = false)
        {
            if (_transitions == null || _transitions.Length == 0)
                return;

            foreach (var effect in _transitions)
            {
                effect.InEffect(isImmediate);
            }
        }

        public void PlayOutEffects(bool isImmediate = false)
        {
            if (_transitions == null || _transitions.Length == 0)
                return;

            foreach (var effect in _transitions)
            {
                effect.OutEffect(isImmediate);
            }
        }
    }
}