using System;
using UnityEditor;
using UnityEngine;

namespace Work.HS.Code.Upgrade
{
    [CreateAssetMenu(fileName = "UpgradeDataSO", menuName = "SO/Upgrade/UpgradeDataSO", order = 0)]
    public class UpgradeDataSO : ScriptableObject
    {
        public string upgradeName;
        [TextArea(3,5)]
        public string description;
        public Sprite icon;
        
        public int maxLevel;
        public int currentLevel;

        public bool isUnlocked = true;
        public bool isStartAtUnlock = true;

        public bool IsCanUpgrade => currentLevel < maxLevel;

        public void Upgrade()
        {
            if (currentLevel == 0)
                OnFirstUpgradeEvent?.Invoke();
            currentLevel++;
            OnUpgradeEvent?.Invoke();
        }

        public event Action OnFirstUpgradeEvent;
        public event Action OnUpgradeEvent;
    }
}