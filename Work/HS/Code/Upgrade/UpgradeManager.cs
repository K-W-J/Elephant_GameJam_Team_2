using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Work.HS.Code.Upgrade
{
    public class UpgradeManager : MonoSingleton<UpgradeManager>
    {
        [SerializeField] private List<UpgradeDataSO> upgradeDataList;

        public void Upgrade(UpgradeDataSO upgradeData) => upgradeData.Upgrade();
        public List<UpgradeDataSO> CanUpgradeDataList => upgradeDataList.Where(so => so.IsCanUpgrade && so.isUnlocked).ToList();

        private void Awake()
        {
            upgradeDataList.ForEach(data => data.currentLevel = 0);
            upgradeDataList.ForEach(data => data.isUnlocked = data.isStartAtUnlock);
        }
    }
}