using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Work.KWJ.Scripts.Test
{
    public class ClickTester : MonoBehaviour, IPointerClickHandler
    {
        private Sequence _loopFlySeq;

        private void Start()
        {
            _loopFlySeq = DOTween.Sequence();

            _loopFlySeq.Append(transform.DOMoveY(2, 1).SetEase(Ease.InOutSine))
                .Append(transform.DOMoveY(-2, 1).SetEase(Ease.InOutSine))
                .SetLoops(-1, LoopType.Yoyo);
        }
        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                print("LeftClick");
            }
            else if (eventData.button == PointerEventData.InputButton.Right)
            {
                print("RightClick");
            }
        }
    }
}