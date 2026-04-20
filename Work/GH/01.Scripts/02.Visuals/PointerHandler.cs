using GH.Visuals.Effects;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GH.Visuals
{
    public class PointerHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField] private bool ignoreHoverWhenClicked = false;
        [SerializeField] private UITransitionPlayer hoverTransitionPlayer;
        [SerializeField] private UITransitionPlayer clickTransitionPlayer;
        
        private bool _isClicked;
        private bool _canHover = true;

        public void ResetTransitions(bool immediate = true)
        {
            hoverTransitionPlayer?.PlayOutEffects(immediate);
            clickTransitionPlayer?.PlayOutEffects(immediate);
            _isClicked = false;
        }
        
        public void SetIsClicked(bool isClicked)=>_isClicked = isClicked;

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_isClicked && ignoreHoverWhenClicked || !_canHover)
                return;
            hoverTransitionPlayer?.PlayInEffects();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (_isClicked && ignoreHoverWhenClicked || !_canHover)
                return;
            hoverTransitionPlayer?.PlayOutEffects();
        }
        
        public void SetCanHover(bool canHover)=>_canHover = canHover;

        public void OnPointerClick(PointerEventData eventData)
        {
            _isClicked = true;
            clickTransitionPlayer?.PlayInEffects();
        }
    }
}