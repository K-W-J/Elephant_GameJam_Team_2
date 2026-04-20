using System;
using Core.LevelSystem;
using Grounds;
using UnityEngine;
using Work.HS.Code.Upgrade;

namespace Work.HS.Code.Units.Harvester
{
    public class Harvester : Unit
    {
        [SerializeField] private UpgradeDataSO harvesterUpgrade;
        [SerializeField] private LayerMask expLayerMask;
        
        protected override void InteractToGround(Ground ground, Collision2D collision)
        {
            ground.Harvest();
        }

        private void Update()
        {
            if (harvesterUpgrade.currentLevel > 0)
            {
                MagnetExp();
            }
        }

        private  void MagnetExp()
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll
                (transform.position, 0.35f + (harvesterUpgrade.currentLevel * 0.13f), expLayerMask);
            
            foreach (var col in colliders)
            {
                col.GetComponent<ExpItem>().Collect(transform);
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, 0.35f + (harvesterUpgrade.currentLevel * 0.13f));
        }
    }
}
