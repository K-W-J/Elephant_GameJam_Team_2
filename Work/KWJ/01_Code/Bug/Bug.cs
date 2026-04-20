using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Work.KWJ._01_Code.Script.Bug
{
    [RequireComponent(typeof(BugHealth))]
    public class Bug : MonoBehaviour
    {
        public UnityEvent OnSpawn;
        public UnityEvent OnClickEvent;
        
        [field:SerializeField] public BugType BugType { get; private set; }
        
        [SerializeField] private BugHealth _bugHealth;
        
        [SerializeField] protected BugMovement m_bugMovement;

        public bool IsReset { get; set;  }

        public virtual void Initialize()
        {
            m_bugMovement.SettingMovement();
            m_bugMovement.StartSequence(BugMovementType.Fly);
            OnSpawn?.Invoke();
        }

        public virtual void OnClick(int damage)
        {
            _bugHealth.ClickTakeDamage(damage);
            OnClickEvent?.Invoke();
        }
        
        public virtual void Reset()
        {
            StartCoroutine(ResetDelay());
        }
        
        public virtual void Find()
        {
            
        }
        
        protected virtual IEnumerator ResetDelay()
        {
            IsReset = true;
            
            yield return new WaitForSeconds(
                m_bugMovement.GoToRandomMove()
            );
            
            m_bugMovement.StartSequence(BugMovementType.Fly);
            IsReset = false;
        }
    }
}