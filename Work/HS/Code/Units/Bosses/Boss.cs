using System;
using Core.LevelSystem;
using DG.Tweening;
using Grounds;
using UnityEngine;
using Work.HS.Code.ETC;
using Random = UnityEngine.Random;

namespace Work.HS.Code.Units.Bosses
{
    public class Boss : Unit
    {
        [SerializeField] private ExpItem expPrefab;
        
        private float _timer;
        private UnitRenderer _unitRenderer;
        
        public int CurrentHealth {get; private set;}
        public int MaxHealth {get ; private set;}
        public int Number {get; private set;}

        public event Action<bool> OnDeadEvent;

        protected override void Awake()
        {
            base.Awake();
            _unitRenderer = GetCompo<UnitRenderer>();
        }

        public void SetHealth(int number, int health)
        {
            MaxHealth =  health;
            CurrentHealth = health;
            Number = number;
        }

        private void Update()
        {
            if (_timer < 60)
            {
                _timer += Time.deltaTime;
                if (_timer >= 60)
                {
                    OnDeadEvent?.Invoke(false);

                    _unitRenderer.rotateSpeed = 100;
                    transform.DOScale(Vector3.zero, 0.8f).OnComplete(() =>
                    {
                        Destroy(gameObject);
                    });
                }
            }
        }

        public void ApplyDamage(int damage, Vector2 point)
        {
            SpawnExp();
            EffectPlayer effectPlayer = Instantiate(interactEffectPrefab);
            effectPlayer.PlayEffect(point, Quaternion.identity);

            CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0, MaxHealth);
            OnCollisionEvent?.Invoke();

            if (CurrentHealth <= 0)
            {
                OnDeadEvent?.Invoke(true);
                _unitRenderer.rotateSpeed = 100;
                transform.DOScale(Vector3.zero, 0.8f).OnComplete(() =>
                {
                    Destroy(gameObject);
                });
            }
        }

        private void SpawnExp()
        {
            var count = LevelManager.Instance.RandomDropExpCount();

            for (var i = 0; i < count; i++)
            {
                float angle = Random.Range(0f, 360f);
                float rad = angle * Mathf.Deg2Rad;
                Vector3 dir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad));
                
                var exp = Instantiate(expPrefab);
                exp.transform.position = transform.position + (dir * 0.75f);
                
                exp.InitItem(LevelManager.Instance.DropExpValue);
            }
        }

        protected override void InteractToGround(Ground ground, Collision2D collision)
        {
            
        }
    }
}