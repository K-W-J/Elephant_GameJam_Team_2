using UnityEngine;

namespace Work.HS.Code.Upgrade
{
    public class UpgradeTester : MonoBehaviour
    {
        [SerializeField] private UpgradeDataSO upgradeDataSO;

        [ContextMenu("Upgrade")]
        public void Upgrade()
        {
            UpgradeManager.Instance.Upgrade(upgradeDataSO);
        }
    }
}
