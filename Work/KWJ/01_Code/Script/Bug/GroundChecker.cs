using Grounds;
using UnityEngine;
using UnityEngine.Events;

namespace Work.KWJ._01_Code.Script.Bug
{
    public class GroundChecker : MonoBehaviour
    {
        public UnityEvent OnFindEvent;
        public Ground Ground { get; private set; }
        public bool IsFindGround { get; private set; }

        [SerializeField] private bool isPlant;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if(Ground != null) return;
            
            if (other != null && other.TryGetComponent<Ground>(out var ground))
            {
                if(ground.IsCatch || ground.IsCreated || ground.CheckInUnit()) return;

                if (!isPlant && ground.Level == 0)
                {
                    IsFindGround = true;
                    Ground = ground; 
                    OnFindEvent?.Invoke();
                }
                else if (isPlant && ground.Level >= 1)
                {
                    IsFindGround = true;
                    Ground = ground; 
                    OnFindEvent?.Invoke();
                }
            }
        }

        public void Reset()
        {
            if(Ground != null)
                Ground.IsCatch = false;
            
            IsFindGround = false;
            Ground = null;
        }
    }
}