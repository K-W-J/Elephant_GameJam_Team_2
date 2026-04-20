using System.Collections;
using UnityEngine;
using Work.HS.Code.Units;

namespace Work.KWJ._01_Code.Script.Bug
{
    public class SpiderUnitChecker : MonoBehaviour
    {
        public Unit Unit { get; private set; }
        public bool isFindUnit { get; private set; }
        public bool IsCatch { get; private set; }

        [SerializeField] private float direction;
        
        private bool _isCatchDelay;
        

        private void Update()
        {
            if(Unit == null)
                RayUnitCheck();

            if (isFindUnit && !IsCatch && !_isCatchDelay)
                UnitCheck();
        }

        private void RayUnitCheck()
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, Vector2.down * direction);

            foreach (var hit in hits)
            {
                if(hit.collider.TryGetComponent<Unit>(out var unit))
                {
                    if(unit.IsCatch) return;
                    
                    Unit = unit;
                    isFindUnit = true;
                    return;
                }
            }
        }
        
        private void UnitCheck()
        {
             Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.2f);

             if (hits.Length > 0)
             {
                 foreach (var hit in hits)
                 {
                     if (hit.gameObject == Unit.gameObject)
                     {
                         IsCatch = true;
                         return;
                     }
                 }
             }
             
        }

        public void Reset()
        {
            _isCatchDelay = true;
            
            if(Unit != null)
                Unit.IsCatch = false;
            
            isFindUnit = false;
            Unit = null;
            IsCatch = false;
            
            StartCoroutine(ResetDelay());
        }
        
        private IEnumerator ResetDelay()
        {
            yield return new WaitForSeconds(1f);
            
            _isCatchDelay = false;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, Vector2.down * direction);
            Gizmos.DrawWireSphere(transform.position, 0.2f);
        }
    }
}