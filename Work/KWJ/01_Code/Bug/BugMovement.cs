using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Work.KWJ._01_Code.Script.Bug
{
    public enum BugMovementType
    {
        None = -1,
        
        Fly,
        UpAfterHijack,
        UpAfterTakeDamage,
        
        Max
    }
    public class BugMovement : MonoBehaviour
    {
        public bool IsArrive { get; private set; }
        public bool IsMoveUpDelay { get; set; }
        
        [SerializeField] private float speed;
        [SerializeField] private float intensity;
        
        [SerializeField] private Collider2D groundCollider;
        
        [SerializeField] private GameObject targetParticle;
        [SerializeField] private Transform visual;
        
        private Sequence _loopFlySeq;
        private int _direction;
        private bool _isFirstEnter = true;

        private void Awake()
        {
            if(groundCollider != null)
                groundCollider.enabled = false;
        }

        public void SettingMovement()
        {
            _direction = (int)Mathf.Sign(transform.position.x) * -1;
        }

        public void LeftAndRightMovement()
        {
            transform.position += transform.right * (_direction * speed * Time.deltaTime);
        }

        public void GoToTarget(Vector3 targetPos, float duration = 1f)
        {
            transform.DOMove(targetPos, duration).OnComplete(() => 
            {
                if(groundCollider != null)
                {
                    groundCollider.enabled = true;
                }
            });
        }
        
        public float GoToRandomMove(float distance = 1f, float duration = 2f)
        {
            if(groundCollider != null)
                groundCollider.enabled = false;
            
            transform.DOMove(new Vector2(Random.Range(-distance, distance), 0), duration).OnComplete(FlySequence);
            
            return duration;
        }

        public bool IsTargetInsideCameraX(Vector3 target)
        {
            Vector2 left = Camera.main.ViewportToWorldPoint(new Vector2(0, 0.5f));
            Vector2 right = Camera.main.ViewportToWorldPoint(new Vector2(1, 0.5f));

            float targetX = target.x;

            if (targetX >= left.x && targetX <= right.x)
            {
                if (_isFirstEnter)
                    _isFirstEnter  = false;
                
                return true;
            }
            else
            {
                if (!_isFirstEnter)
                {
                    _direction *= -1;
                }
                
                return false;
            }
        }
        
        public bool TargetInsideCameraY(Vector3 target)
        {
            Vector2 button = Camera.main.ViewportToWorldPoint(new Vector2(0.5f, 0));
            Vector2 top = Camera.main.ViewportToWorldPoint(new Vector2(0.5f, 1));

            float targetY = target.y;

            if (targetY >= button.y + 1 && targetY <= top.y - 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void KillSequence()
        {
            _loopFlySeq.SetAutoKill(true);
            _loopFlySeq.Kill(transform);
        }
        
        public void StartSequence(BugMovementType movementType)
        {
            if (_loopFlySeq != null)
                KillSequence();
            
            switch (movementType)
            {
                case BugMovementType.Fly:
                {
                    FlySequence();
                    break;
                }
                default:
                {
                    Debug.LogWarning("옳바른 Enum 값이 아닙니다.");
                    break;
                }
            }
        }

        private void FlySequence()
        {
            _loopFlySeq = DOTween.Sequence();
            
            _loopFlySeq.Append(transform.DOMoveY(transform.localPosition.y + intensity, speed)
                    .SetEase(Ease.InOutSine))
                .Append(transform.DOMoveY(transform.localPosition.y + -intensity, speed)
                    .SetEase(Ease.InOutSine))
                .SetLoops(-1, LoopType.Yoyo);
        }

        public void DamageSequence()
        {
            visual.transform.DOShakePosition(0.2f, 0.2f);
        }

        public void DeadSequence()
        {
            visual.gameObject.SetActive(false);

            StartCoroutine(Exposerence());
        }

        private IEnumerator Exposerence()
        {
            yield return new WaitForSeconds(2f);
            
            Destroy(gameObject);
        }

        public void SetStopSequence()
        {
            GameObject particle = Instantiate(targetParticle, transform, true);
            particle.transform.position = transform.position;
            particle.GetComponent<ParticleSystem>().Play();
        }
    }
}