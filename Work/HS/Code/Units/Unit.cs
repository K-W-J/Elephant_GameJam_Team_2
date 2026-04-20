using System;
using Core.EventSystems;
using DG.Tweening;
using Grounds;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using Work.HN.Code.Dependencies;
using Work.HN.Code.Events;
using Work.HN.Code.Events.ScriptableObjects;
using Work.HN.Code.EventSystems;
using Work.HS.Code.Entities;
using Work.HS.Code.ETC;
using Work.HS.Code.Units.Bosses;
using Work.HS.Code.Upgrade;
using Random = UnityEngine.Random;

namespace Work.HS.Code.Units
{
    public abstract class Unit : Entity
    {
        protected Rigidbody2D _rigidbody;
        private UnitData _unitData;
        
        [SerializeField] private GameEventChannelSO systemChannel;
        [SerializeField] private UpgradeDataSO speedUpgrade;
        [SerializeField] protected EffectPlayer interactEffectPrefab;
        [SerializeField] private EartchQuakeDataSO earthQuakeData;
        [SerializeField] private CoolBreezeDataSO coolBreezeData;
        [SerializeField] private LayerMask whatIsEmptyGround;
        [SerializeField] private LayerMask whatIsGrownGround;

        public float MoveSpeed => _moveSpeed * _moveSpeedMultiplier;

        [Inject] protected EventManager _eventManager;
        protected float _moveSpeedMultiplier = 1f;
        protected float _moveSpeed;
        protected int _power;
        
        public UnityEvent OnCollisionEvent;
        
        public bool IsCatch { get; set; }

        private int _wallLayer;

        protected override void Awake()
        {
            base.Awake();
            _rigidbody = GetComponent<Rigidbody2D>();
        }
        
        public virtual void SpawnUnit(Vector2 position, float speed, int power, UnitData unitData) // 스폰 됐을때
        {
            transform.position = position;
            _moveSpeed = speed;
            _power = power;
            _unitData = unitData;
            _wallLayer = LayerMask.NameToLayer("Default");

            transform.localScale = Vector3.zero;
            transform.DOScale(Vector3.one, 0.65f).SetEase(Ease.OutBack);
            
            if (unitData != null)
            {
                switch (_unitData.unitPartType)
                {
                    case UnitPartType.Planter:
                    {
                        Collider2D col = Physics2D.OverlapPoint(position, whatIsEmptyGround);
                        if (col != null)
                        {
                            Ground ground = col.GetComponent<Ground>();
                            ground.Plant(ground.CurrentMaxStackLevel);
                    
                        }
                        break;
                    }
                    case UnitPartType.Harvest:
                    {
                        Collider2D col = Physics2D.OverlapPoint(position, whatIsGrownGround);
                        if (col != null)
                        {
                            Ground ground = col.GetComponent<Ground>();
                            ground.Harvest(true);
                        }
                        break;
                    }
                }
            }
            
            float angle = Random.Range(0f, 360f);
            float rad = angle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            MoveToVector(dir);
            
            systemChannel.RaiseEvent(SystemEvents.RequestInjectEvent.Initializer(this));
            _eventManager.AddListener<CoolBreezeDataSO>(coolBreezeData, HandleCoolBreezeEvent);
            _eventManager.AddListener<EartchQuakeDataSO>(earthQuakeData, HandleEarthQuakeEvent);
        }

        private void OnDestroy()
        {
            if (_eventManager == null) return;
            
            _eventManager.RemoveListener<CoolBreezeDataSO>(coolBreezeData, HandleCoolBreezeEvent);
            _eventManager.RemoveListener<EartchQuakeDataSO>(earthQuakeData, HandleEarthQuakeEvent);
        }

        public virtual void MoveToVector(Vector2 dir, float force = 1) // 이동 로직
        {
            _rigidbody.bodyType = RigidbodyType2D.Dynamic;
            var speed = (MoveSpeed * force) + (speedUpgrade.currentLevel * 0.4f);
            _rigidbody.linearVelocity = dir.normalized * speed;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.TryGetComponent(out Ground ground))
            {
                InteractToGround(ground, collision);
                PlayCollisionEffect(collision);
            }
            if (collision.gameObject.TryGetComponent(out Boss boss))
            {
                boss.ApplyDamage(_power, collision.contacts[0].point);
            }
            
            if((1 << collision.gameObject.layer & 1 << _wallLayer) > 0) return;
            OnCollisionEvent?.Invoke();
        }
        
        protected virtual void OnCollisionExit2D(Collision2D collision)
        {
            MoveToVector(_rigidbody.linearVelocity);
        }

        public void SetStopImmediate() // 멈추기
        {
            if (_rigidbody == null) return;
            
            _rigidbody.linearVelocity = Vector2.zero;
            _rigidbody.bodyType = RigidbodyType2D.Kinematic;
        }

        protected abstract void InteractToGround(Ground ground, Collision2D collision);

        private void PlayCollisionEffect(Collision2D collision)
        {
            if (interactEffectPrefab == null) return;
            EffectPlayer effectPlayer = Instantiate(interactEffectPrefab);

            var normal = collision.contacts[0].normal;
            var angle = Mathf.Atan2(normal.y, normal.x) * Mathf.Rad2Deg;
            var rotate = Quaternion.Euler(0, 0, angle + 90);

            effectPlayer.PlayEffect(collision.contacts[0].point, rotate);
        }

        protected virtual void SetSpeedMultiplier(float multiplier)
        {
            _moveSpeedMultiplier = multiplier;
            MoveToVector(_rigidbody.linearVelocity);
        }

        public virtual async void SetSpeedMultiplier(float multiplier, float time, Action onComplete = null)
        {
            SetSpeedMultiplier(multiplier);
            await Awaitable.WaitForSecondsAsync(time);
            SetSpeedMultiplier(1f);
            onComplete?.Invoke();
        }
        
        public virtual async void AddSpeedMultiplierStack(float multiplier, float time, Action onComplete = null)
        {
            try
            {
                SetSpeedMultiplier(_moveSpeedMultiplier * multiplier);
                await Awaitable.WaitForSecondsAsync(time);
                SetSpeedMultiplier(_moveSpeedMultiplier / multiplier);
                onComplete?.Invoke();
            }
            catch (Exception e)
            {
                Debug.Log(e);
            }
        }

        protected virtual void HandleEarthQuakeEvent(EartchQuakeDataSO data)
            => AddSpeedMultiplierStack(data.speedDecrement, data.duration);
        protected virtual void HandleCoolBreezeEvent(CoolBreezeDataSO data)
            => AddSpeedMultiplierStack(data.speedIncrement, data.duration);
    }
}