using System;
using Core.LevelSystem;
using InputSystem;
using UnityEngine;

namespace Work.KWJ._01_Code.Script
{
    public class ExpCollector : MonoBehaviour
    {
        [SerializeField] private PlayerInputSO playerInput;
        [SerializeField] private LayerMask expLayerMask;
        [SerializeField] private float distance;

#if UNITY_ANDROID
        private void Awake()
        {
            playerInput.OnTouch += HandleInputTouch;
            playerInput.OnHolding += HandleInputTouch;
        }

        private void HandleInputTouch(bool isDown)
        {
            if (isDown)
            {
                Vector2 touchPos = Camera.main.ScreenToWorldPoint(playerInput.TouchPosition);
                transform.position = touchPos;
                CollectExp();
            }
        }

#endif


#if UNITY_EDITOR || UNITY_STANDALONE

        private void Update()
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = mousePos;

            CollectExp();
        }

#endif

        private void CollectExp()
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll
                (transform.position, distance, expLayerMask);

            foreach (var col in colliders)
            {
                col.GetComponent<ExpItem>().Collect(transform);
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, distance);
        }
    }
}