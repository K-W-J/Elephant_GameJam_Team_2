using UnityEngine;

namespace Work.KWJ._01_Code.Script.Bug
{
    public class Ladybug : Bug
    {
        [Space]
        
        [SerializeField] private UnitChecker unitChecker;

        private void Update()
        {
            if (m_bugMovement.IsArrive)
            {
                Destroy(gameObject);
            }
            
            if (!IsReset)
            {

                if (!unitChecker.IsFindUnit)
                {
                    m_bugMovement.IsTargetInsideCameraX(transform.position);
                    m_bugMovement.LeftAndRightMovement();
                    
                }
                else
                {
                    if (unitChecker.Unit == null) return;
                    unitChecker.Unit.IsCatch = true;
                    unitChecker.Unit.SetStopImmediate();
                    m_bugMovement.KillSequence();
                    m_bugMovement.GoToTarget(unitChecker.Unit.transform.position);
                    
                }
            }
            else if(IsReset)
            {
                if (unitChecker.Unit != null)
                {
                    unitChecker.Unit.IsCatch = false;
                }
            }
        }

        public override void Reset()
        {
            base.Reset();

            if (unitChecker.Unit != null)
            {
                float dirX = Random.Range(-1, 2);
                float dirY = Random.Range(-1, 2);
                    
                unitChecker.Unit.MoveToVector(new Vector2(dirX, dirY)
                    , Random.Range(2, 4));  
            }
        }
    }
}