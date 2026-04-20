using UnityEngine;
using Work.HS.Code.Entities;

namespace Work.HS.Code.Units
{
    public class UnitRenderer : MonoBehaviour, IEntityComponent
    {
        private SpriteRenderer _spriteRenderer;
        private Material _material;

        private float _blinkTimer;
        [SerializeField] private float blinkTime = 0.4f;
        public float rotateSpeed = 10;
        
        private readonly int _blinkValueHash = Shader.PropertyToID("_BlinkValue");
            
        public void Initialize(Entity entity)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _material = _spriteRenderer.material;
            
            _blinkTimer = blinkTime;
        }

        private void Update()
        {
            BlinkUpdate();
            RotateVisual();
        }

        private void RotateVisual()
        {
            transform.rotation *= Quaternion.Euler(0, 0, Time.deltaTime * -rotateSpeed);
        }

        private void BlinkUpdate()
        {
            if (_blinkTimer < blinkTime)
            {
                _blinkTimer += Time.deltaTime;
                _material.SetFloat(_blinkValueHash, blinkTime - (_blinkTimer/blinkTime));
            }
        }

        public void HandleBlinkEvent()
        {
            _blinkTimer = 0;
        }
    }
}
