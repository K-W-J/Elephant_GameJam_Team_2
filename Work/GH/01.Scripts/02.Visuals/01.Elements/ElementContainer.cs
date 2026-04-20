using GH.Visuals.Effects;
using UnityEngine;

namespace GH.Visuals.Elements
{
    public class ElementContainer : MonoBehaviour
    {
        [SerializeField] private UITransitionPlayer transitionPlayer;

        private bool _isActive = false;
        
        public void Toggle()
        {
            if (!transitionPlayer) return;
            _isActive = !_isActive;
            if (_isActive)
                transitionPlayer.PlayInEffects();
            else
                transitionPlayer.PlayOutEffects();
        }

        public void SetToggle(bool isActive)
        {
            if (!transitionPlayer) return;
            if (_isActive == isActive) return;
            _isActive = isActive;
            if (_isActive)
                transitionPlayer.PlayInEffects();
            else
                transitionPlayer.PlayOutEffects();
        }
    }
}