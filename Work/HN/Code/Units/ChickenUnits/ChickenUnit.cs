using System.Collections;
using Grounds;
using UnityEngine;
using UnityEngine.Events;
using Work.HS.Code.Units;
using Work.HS.Code.Upgrade;

namespace Work.HN.Code.Units.ChickenUnits
{
    public class ChickenUnit : ProjectileUnit
    {
        public UnityEvent OnFireEvent;
        
        [SerializeField] private int defaultBounce;
        [SerializeField] private int upgradeBounce;
        [SerializeField] private Transform visualTrm;
        [SerializeField] private UpgradeDataSO unitUpgrade;
        [SerializeField] private ChickenProjectile chickenProjectile;

        public int BounceCount => defaultBounce + upgradeBounce * unitUpgrade.currentLevel;
        
        protected override void InteractToGround(Ground ground, Collision2D collision)
        {
        }
        
        protected override void Attack()
        {
            ChickenProjectile newProjectile = Instantiate(chickenProjectile);
            newProjectile.SetUp(visualTrm.up, transform.position, BounceCount);
            OnFireEvent?.Invoke();
        }
    }
}