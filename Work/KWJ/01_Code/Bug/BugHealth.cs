using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Work.KWJ._01_Code.Script.Bug
{
    public class BugHealth : MonoBehaviour
    {
        public UnityEvent OnClickDamageEvent;
        public UnityEvent OnDamageEvent;
        public UnityEvent OnDeadEvent;
        
        public int MaxHealth;
        public int MaxClickHealth; 
        
        private int _currentHealth;
        private int _currentClickHealth;
        
        private void Awake()
        {
            _currentHealth = MaxHealth;
            _currentClickHealth = MaxClickHealth;
        }

        public void ClickTakeDamage(int damage)
        {
            _currentClickHealth -= damage;
            OnClickDamageEvent?.Invoke();

            if (_currentClickHealth <= 0)
            {
                _currentClickHealth = 0;
                TakeDamage();
            }
        }

        private void TakeDamage()
        {
            _currentHealth--;
            
            if (_currentHealth <= 0)
            {
                _currentHealth = 0;
                _currentClickHealth = 0;
                OnDeadEvent?.Invoke();
            }
            else
            {
                _currentClickHealth =  MaxClickHealth;
                OnDamageEvent?.Invoke();
            }
        }
    }
}