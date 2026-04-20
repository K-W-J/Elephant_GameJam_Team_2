using UnityEngine;
using UnityEngine.Events;
using Work.HS.Code.Units;
using Work.HS.Code.Units.Bosses;

namespace Work.KWJ._01_Code.Script.Bug
{
    public class UnitChecker : MonoBehaviour
    {
        public UnityEvent OnFindEvent;
        public Unit Unit { get; private set; }
        public bool IsFindUnit { get; private set; }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if(Unit != null) return;
            
            if (other != null && other.TryGetComponent<Unit>(out var unit))
            {
                if(unit.IsCatch || unit as Boss != null) return;
                
                IsFindUnit = true;
                Unit = unit; 
                OnFindEvent?.Invoke();
            }
        }
        
        public void Reset()
        {
            if(Unit != null)
                Unit.IsCatch = false;
                
            IsFindUnit = false;
            Unit = null;
        }
    }
}