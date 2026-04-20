using Grounds;
using UnityEngine;
using Work.HS.Code.Upgrade;

namespace Work.HS.Code.Units.Planter
{
    public class Planter : Unit
    {
        [SerializeField] private UpgradeDataSO planterUpgrade;
        [SerializeField] private PlanterSkill planterSkillPrefab;
        
        protected override void InteractToGround(Ground ground, Collision2D collision)
        {
            ground.Plant(collision.contacts[0].point);

            if (planterUpgrade.currentLevel > 0)
            {
                PlanterSkill skill = Instantiate(planterSkillPrefab, transform.position, Quaternion.identity);
                skill.UseSkill(planterUpgrade.currentLevel);
            }
        }
    }
}