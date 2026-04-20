using System;
using GH.Visuals.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GH.Visuals.Elements
{
    public class InactivableButton : MonoBehaviour
    {
        [SerializeField] private Image upgradeButtonImage;
        [SerializeField] private Button upgradeButton;
        [SerializeField] private TextMeshProUGUI upgradeButtonText;
        [SerializeField] private UITransitionPlayer activeTransitionPlayer;

        [SerializeField] private PointerHandler pointerHandler;

        private string _upgradeButtonText;
        
        private bool _isActive = true;

        private void Awake()
        {
            if (upgradeButtonImage == null)
                upgradeButtonImage = GetComponentInChildren<Image>();
            if (upgradeButton == null)
                upgradeButton = GetComponentInChildren<Button>();
            if (upgradeButtonText == null)
                upgradeButtonText = GetComponentInChildren<TextMeshProUGUI>();
            if (pointerHandler)
                pointerHandler = GetComponentInChildren<PointerHandler>();
            if (activeTransitionPlayer == null)
                Debug.LogError("Active Transition Player is not assigned in InactivableButton.");

            _upgradeButtonText = upgradeButtonText?.text;
        }

        public void SetActive(bool active) => SetActive(active, false);
        public void SetActive(bool active, bool isImmediate, bool force = false)
        {
            if (!force && _isActive == active)
                return;
            upgradeButton.interactable = active;
            _isActive = active;
            if (active)
            {
                upgradeButtonImage.raycastTarget = true;
                upgradeButton.interactable = true;
                pointerHandler?.SetIsClicked(false);
                pointerHandler?.SetCanHover(true);
                activeTransitionPlayer.PlayOutEffects(isImmediate);
            }
            else
            {
                pointerHandler?.SetCanHover(false);
                upgradeButtonImage.raycastTarget = false;
                upgradeButton.interactable = false;
                activeTransitionPlayer.PlayInEffects(isImmediate);
            }
        }

        public void SetCount(int count)
        {
            var targetStr = _upgradeButtonText.Replace("{count}", count.ToString());
            if (upgradeButtonText.text != targetStr)
                upgradeButtonText.text = targetStr;
        }
    }
}