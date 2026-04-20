using System.Collections;
using UnityEngine;
using Work.HS.Code.Units;

namespace Work.HN.Code.Units
{
    public abstract class ProjectileUnit : Unit
    {
        [SerializeField] private float attackTerm = 1.1f;
        [SerializeField] private float attackDelay = 0.3f;
        [SerializeField] private float stopDuration = 0.5f;
        
        protected Vector3 _dir;
        protected bool _isStop;
        private float _lastAttackTime;
        private Coroutine _attackCoroutine;

        private void OnDestroy()
        {
            if (_attackCoroutine != null)
                StopCoroutine(_attackCoroutine);
        }

        protected virtual void Update()
        {
            if (_lastAttackTime + attackTerm > Time.time || _isStop) return;

            _attackCoroutine = StartCoroutine(AttackCoroutine());
        }

        protected virtual IEnumerator AttackCoroutine()
        {
            _isStop = true;
            _dir = _rigidbody.linearVelocity;
            SetStopImmediate();

            yield return new WaitForSeconds(attackDelay);

            Attack();

            yield return new WaitForSeconds(stopDuration);

            MoveToVector(_dir);
            _isStop = false;
            
            _lastAttackTime = Time.time;
        }

        protected abstract void Attack();

        protected override void SetSpeedMultiplier(float multiplier)
        {
            _moveSpeedMultiplier = multiplier;
            
            if(_isStop) return;
            
            MoveToVector(_rigidbody.linearVelocity);
        }
    }
}