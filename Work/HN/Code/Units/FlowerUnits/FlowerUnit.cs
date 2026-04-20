using System.Collections;
using Grounds;
using UnityEngine;
using Work.HS.Code.Units;
using Work.HS.Code.Upgrade;

namespace Work.HN.Code.Units.FlowerUnits
{
    public class FlowerUnit : ProjectileUnit
    {
        [SerializeField] private float secondAttackDelay = 0.25f;
        [SerializeField] private FlowerProjectile projectile;
        [SerializeField] private int defaultCount;
        [SerializeField] private int upgradeCount;
        [SerializeField] private UpgradeDataSO unitUpgrade;

        public int ProjectileCount => defaultCount + upgradeCount * unitUpgrade.currentLevel;

        protected override async void Attack()
        {
            float delta = 360f / ProjectileCount;

            FireProjectiles(delta);

            await Awaitable.WaitForSecondsAsync(secondAttackDelay);

            FireProjectiles(delta, delta / 2);
        }

        private void FireProjectiles(float delta, float adder = 0)
        {
            for (int i = 0; i < ProjectileCount; ++i)
            {
                FlowerProjectile newProjectile = Instantiate(projectile);
                newProjectile.SetUp(delta * i + adder, transform.position);
            }
        }

        protected override void InteractToGround(Ground ground, Collision2D collision)
        {
        }
    }
}