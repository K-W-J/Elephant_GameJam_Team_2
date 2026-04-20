using System;
using Grounds;
using UnityEngine;
using Work.HN.Code.Dependencies;
using Work.HN.Code.Events;
using Work.HS.Code.ETC;
using Work.HS.Code.Units;
using Work.HS.Code.Upgrade;

namespace Work.HN.Code.Units.Piercers
{
    public class Piercer : Unit
    {
        [SerializeField] private PiercerDamageApplier damageApplier;
        [SerializeField] private UpgradeDataSO unitUpgrade;
        [SerializeField] private int baseDamage;
        [SerializeField] private int upgradeDamage;
        
        public int Damage => baseDamage + upgradeDamage * unitUpgrade.currentLevel;
        
        public override void SpawnUnit(Vector2 position, float speed, int power, UnitData unitData)
        {
            base.SpawnUnit(position, speed, power, unitData);

            unitUpgrade.OnUpgradeEvent += HandleUpgrade;

            _power = Damage;
            damageApplier.SetDamage(Damage);
        }

        private void OnDestroy()
        {
            unitUpgrade.OnUpgradeEvent -= HandleUpgrade;
        }

        private void HandleUpgrade()
        {
            _power = Damage;
            damageApplier.SetDamage(Damage);
        }

        protected override void InteractToGround(Ground ground, Collision2D collision)
        {
        }
    }
}