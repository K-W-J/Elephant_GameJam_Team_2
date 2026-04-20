using DG.Tweening;
using Grounds;
using UnityEngine;
using Work.HS.Code.Units.Bosses;

namespace Work.HN.Code.Units.FlowerUnits
{
    public class FlowerProjectile : MonoBehaviour
    {
        [SerializeField] private float speed;
        [SerializeField] private Rigidbody2D rigid;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private float fadeDuration;

        private bool _isDead;
        private int _damage;
        
        public void SetUp(float degree, Vector3 pos, int damage = 1)
        {
            transform.position = pos;
            transform.eulerAngles = new Vector3(0, 0, degree);
            _damage = damage;
        }

        private void FixedUpdate()
        {
            rigid.linearVelocity = transform.right * speed;
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if(_isDead) return;
            
            if (other.gameObject.TryGetComponent(out Ground ground))
            {
                ground.Plant(false, other.contacts[0].point, _damage);
            }
            else if (other.gameObject.TryGetComponent(out Boss boss))
            {
                boss.ApplyDamage(_damage, other.contacts[0].point);
            }

            _isDead = true;

            spriteRenderer.DOFade(0, fadeDuration).OnComplete(() => Destroy(gameObject));
        }
    }
}