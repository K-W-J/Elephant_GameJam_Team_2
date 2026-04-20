using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Work.HS.Code.Units;

namespace GH.Visuals.Elements
{
    public class UnitTracker : MonoBehaviour
    {
        [field: SerializeField] public UnitType UnitType { get; private set; }
        [field: SerializeField] public int UnitCount { get; private set; } = 0;

        [SerializeField] private Image unitIcon;
        [SerializeField] private TextMeshProUGUI unitName;
        [SerializeField] private TextMeshProUGUI unitDescription;
        [SerializeField] private TextMeshProUGUI unitCountText;
        [field: SerializeField] public InactivableButton MinusButton { get; private set; }
        [field: SerializeField] public InactivableButton PlusButton { get; private set; }

        private UnitData unitData;
        
        public Action<int, UnitType> OnCountChanged;

        public void Initialize(UnitType type, UnitData data, int defaultCount)
        {
            UnitType = type;
            unitData = data;
            unitIcon.sprite = data.icon;
            unitDescription.text = unitData.description;
            UnitCount = defaultCount;
            
            unitName.text = data?.name;

            UpdateCountText();
            MinusButton.SetActive(UnitCount > 0);
        }

        public void OnMinusButtonClicked()
        {
            if (UnitCount <= 0)
                return;

            UnitCount--;
            UpdateCountText();

            MinusButton.SetActive(UnitCount > 0);
            OnCountChanged?.Invoke(-1, UnitType);
        }

        public void OnPlusButtonClicked()
        {
            UnitCount++;
            UpdateCountText();
            MinusButton.SetActive(true);
            OnCountChanged?.Invoke(1, UnitType);
        }

        private void UpdateCountText() => unitCountText.text = $"{UnitCount}";
    }
}