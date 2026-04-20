using System;
using System.Collections.Generic;
using Grounds;
using UnityEngine;
using Work.HS.Code.Units;
using Work.HS.Code.Upgrade;

namespace Work.HN.Code.Units.AppleUnits
{
    public class AppleUnit : Unit
    {
        [SerializeField] private float buffTerm;
        [SerializeField] private float buffDuration;
        [SerializeField] private float radius;
        [SerializeField] private ContactFilter2D contactFilter;
        [SerializeField] private int detectCnt;
        [SerializeField] private UpgradeDataSO unitUpgrade;
        [SerializeField] private float baseBuffPercent;
        [SerializeField] private float upgradeBuffPercent;
        [SerializeField] private ParticleSystem particle;
        [SerializeField] private float particlePlayDelay;

        public float BuffPercent => baseBuffPercent + upgradeBuffPercent * unitUpgrade.currentLevel;

        private Collider2D[] _res;
        private float _lastBuffTime;
        private readonly List<Unit> _buffedUnitList = new List<Unit>();

        protected override void Awake()
        {
            base.Awake();

            _res = new Collider2D[detectCnt];
        }

        public override async void SpawnUnit(Vector2 position, float speed, int power, UnitData unitData)
        {
            base.SpawnUnit(position, speed, power, unitData);

            await Awaitable.WaitForSecondsAsync(particlePlayDelay);

            particle.Play();
        }

        private void Update()
        {
            if (_lastBuffTime + buffTerm > Time.time) return;

            _lastBuffTime = Time.time;
            int cnt = Physics2D.OverlapCircle(transform.position, radius, contactFilter, _res);

            for (int i = 0; i < cnt; ++i)
            {
                if(_res[i].gameObject == gameObject) continue;
                
                if (_res[i].TryGetComponent(out Unit unit) && _buffedUnitList.Contains(unit) == false)
                {
                    _buffedUnitList.Add(unit);
                    unit.AddSpeedMultiplierStack(BuffPercent, buffDuration, () => _buffedUnitList.Remove(unit));
                }
            }
        }

        protected override void InteractToGround(Ground ground, Collision2D collision)
        {
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, radius);
        }

        private void OnValidate()
        {
            if (particle == null) return;

            foreach (Transform trm in particle.transform)
            {
                trm.localScale = Vector3.one * radius;
            }
        }
    }
}