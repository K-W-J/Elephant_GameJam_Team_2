using System;
using Grounds;
using UnityEngine;
using Work.HS.Code.ETC;
using Work.HS.Code.Units.Bosses;

namespace Work.HS.Code.Units.Planter
{
    public class PlanterSkill : MonoBehaviour
    {
        [SerializeField] private EffectPlayer skillEffect;
        [SerializeField] private LayerMask groundLayer;
        
        private RaycastHit2D[] _results = new RaycastHit2D[1];
        
        private float _skillTimer;
        private float _maxSize; 
        
        public void UseSkill(int level)
        {
            var value = (0.2f * ((level*2.25f) - 5));
            _maxSize = 2.5f + value;

            skillEffect.transform.localScale = new Vector3(1, 1, 1 - (value * 0.47f));
            skillEffect.PlayEffect(transform.position, Quaternion.identity);
        }

        private void FixedUpdate()
        {
            if (_skillTimer < skillEffect.Duration)
            {
                _skillTimer += Time.deltaTime;
                transform.localScale = Vector3.one * Mathf.Lerp(1, _maxSize, _skillTimer / skillEffect.Duration);
                if (_skillTimer >= skillEffect.Duration)
                    Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.TryGetComponent(out Ground ground))
            {
                collision.Raycast(transform.position - ground.transform.position, _results);
                ground.Plant(_results[0].point);
            }
            if (collision.gameObject.TryGetComponent(out Boss boss))
            {
                collision.Raycast(transform.position - boss.transform.position, _results);
                boss.ApplyDamage(1, _results[0].point);
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, 0.35f * transform.localScale.x);
            Gizmos.color = Color.white;
        }
    }
}