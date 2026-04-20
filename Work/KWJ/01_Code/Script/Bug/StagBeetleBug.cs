using Grounds;
using UnityEngine;

namespace Work.KWJ._01_Code.Script.Bug
{
    public class StagBeetleBug : Bug
    {
        [Space]
        
        [SerializeField] private GroundChecker groundChecker;
        
        private void Update()
        {
            if (m_bugMovement.IsArrive)
            {
                Destroy(gameObject);
            }
            
            if (!IsReset)
            {
                if (!groundChecker.IsFindGround)
                {
                m_bugMovement.IsTargetInsideCameraX(transform.position);
                m_bugMovement.LeftAndRightMovement();
                    
                }
                else
                {
                    groundChecker.Ground.IsCatch = true;
                    m_bugMovement.KillSequence();
                    m_bugMovement.GoToTarget(groundChecker.Ground.transform.position);
                    
                    groundChecker.Ground.Plant();
                }
            }
            else if(IsReset)
            {
                if(groundChecker.Ground != null)
                    groundChecker.Ground.IsCatch = false;
            }
        }
    }
}