using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Grounds;
using Unity.Mathematics;
using UnityEngine;
using Work.HN.Code.Events.ScriptableObjects;
using Work.HS.Code.Units;
using Work.HS.Code.Units.Bosses;

namespace Work.HN.Code.Units.ChickenUnits
{
    public class ChickenProjectile : Unit
    {
        [SerializeField] private float speed;
        [SerializeField] private Rigidbody2D rigid;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private float fadeDuration;

        private bool _isDead;
        private int _bounceCnt;

        public void SetUp(Vector2 dir, Vector2 position, int bounceCnt, int damage = 1)
        {
            transform.position = position;
            _moveSpeed = speed;
            _bounceCnt = bounceCnt;
            _power = damage;
            
            MoveToVector(dir);

            float z = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            spriteRenderer.transform.eulerAngles = new Vector3(0, 0, z - 90);
        }
        
        private void OnCollisionEnter2D(Collision2D other)
        {
            if (_isDead) return;

            if (other.gameObject.TryGetComponent(out Ground ground))
            {
                ground.Harvest();
            }

            _bounceCnt--;

            if (_bounceCnt > 0) return;

            _isDead = true;
            spriteRenderer.DOFade(0, fadeDuration).OnComplete(() => Destroy(gameObject));
        }

        protected override void OnCollisionExit2D(Collision2D collision)
        {
            base.OnCollisionExit2D(collision);

            Vector2 dir = _rigidbody.linearVelocity.normalized;
            float z = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            spriteRenderer.transform.eulerAngles = new Vector3(0, 0, z - 90);
        }

        protected override void InteractToGround(Ground ground, Collision2D collision)
        {
        }

        protected override void HandleCoolBreezeEvent(CoolBreezeDataSO data)
        {
        }

        protected override void HandleEarthQuakeEvent(EartchQuakeDataSO data)
        {
        }
    }
}