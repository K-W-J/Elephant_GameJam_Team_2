using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Work.HS.Code.Upgrade;

namespace GH.Visuals.Elements
{
    public class UpgradeCard : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI upgradeName;
        [SerializeField] private TextMeshProUGUI upgradeLevel;
        [SerializeField] private TextMeshProUGUI upgradeDescription;
        
        private UpgradeDataSO _upgradeData;
        
        public Action<UpgradeDataSO> OnUpgradeClicked;
        public void SetUpgradeData(UpgradeDataSO upgradeData)
        {
            _upgradeData = upgradeData;
            icon.sprite = _upgradeData.icon;
            upgradeName.text = upgradeData.upgradeName;
            upgradeDescription.text = upgradeData.description;
            upgradeLevel.text = $"{upgradeData.currentLevel}/{upgradeData.maxLevel}";
        }
        public void OnClick() => OnUpgradeClicked?.Invoke(_upgradeData);
    }
}