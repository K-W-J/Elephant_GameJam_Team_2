using GH.Visuals.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GH.Visuals.Elements
{
    public class NewUnitUI : MonoBehaviour
    {
        [SerializeField] private UITransitionPlayer showTransition;
        [SerializeField] private TextMeshProUGUI unitNameText;
        [SerializeField] private Image unitIcon; 
        [SerializeField] private TextMeshProUGUI unitDescriptionText;
        
        public void SetUp(string unitName, Sprite icon, string description)
        {
            unitNameText.text = unitName;
            unitIcon.sprite = icon;
            unitDescriptionText.text = description;
            
            showTransition?.PlayInEffects();
        }
    }
}