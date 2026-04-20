using System;
using System.Linq;
using InputSystem;
using UnityEngine;
using Work.HS.Code.Units;
using Work.HS.Code.Units.Bosses;

namespace Work.KWJ._01_Code.Script
{
    public class PlayerMouse : MonoBehaviour
    {
        [SerializeField] private PlayerInputSO input;
        [SerializeField] private MouseLineRenderer mouseLineRenderer;
        [SerializeField] private int damage;

        [SerializeField] private float minSpeed;
        [SerializeField] private float maxSpeed;

        private Unit _currnetUnit;

        private Vector2 _currentMousePos;
        private float _force;

#if UNITY_ANDROID
          private void Awake()
          {
               input.OnTouch += HandleScreenTouch;
               input.OnHolding += HandleScreenHolding;
          }

          private void HandleScreenHolding(bool isDown)
          {
               Vector2 touchPos = Camera.main.ScreenToWorldPoint(input.TouchPosition);
               var hit = Physics2D.RaycastAll(touchPos, Vector2.zero);
               if(isDown)
                    TouchHolding(touchPos, hit);
          }

          private void HandleScreenTouch(bool isDown)
          {
               Vector2 touchPos = Camera.main.ScreenToWorldPoint(input.TouchPosition);
               var hit = Physics2D.RaycastAll(touchPos, Vector2.zero);
               
               if(!isDown)
                    TouchCancel(hit);
          }

#endif


#if UNITY_EDITOR || UNITY_STANDALONE
        private void Update()
        {
            OnMouseClick();
        }

        private void OnMouseClick()
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            var hit = Physics2D.RaycastAll(mousePos, Vector2.zero);

            if (Input.GetMouseButtonUp(0))
            {
                TouchCancel(hit);
            }
            else if (Input.GetMouseButton(0))
            {
                TouchHolding(mousePos, hit);
            }
        }
#endif

        private void TouchHolding(Vector2 pos, RaycastHit2D[] hit)
        {
            if (_currnetUnit != null)
            {
                _currentMousePos = pos;
                mouseLineRenderer.DrawMouseLine(_currnetUnit.transform.position, _currentMousePos);
                _force = Vector2.Distance(_currnetUnit.transform.position, pos) * 2f;
                _force = Mathf.Clamp(_force, minSpeed, maxSpeed);
                return;
            }

            bool isbug = hit.Any(h => h.transform.TryGetComponent<Bug.Bug>(out _));

            if (isbug)
                return;

            for (int i = 0; i < hit.Length; i++)
            {
                if (hit[i].transform.TryGetComponent<Unit>(out var unit))
                {
                    if (unit as Boss != null) return;

                    unit.SetStopImmediate();
                    _currnetUnit = unit;
                    return;
                }
            }
        }

        private void TouchCancel(RaycastHit2D[] hit)
        {
            if (_currnetUnit != null)
            {
                mouseLineRenderer.ClearMouseLine();
                Vector2 direction = (_currentMousePos - (Vector2)_currnetUnit.transform.position).normalized;
                _currnetUnit.MoveToVector(-direction, _force);
                _currnetUnit = null;
                return;
            }

            for (int i = 0; i < hit.Length; i++)
            {
                if (hit[i].transform.TryGetComponent<Bug.Bug>(out var bug))
                {
                    if (!bug.IsReset)
                        bug.OnClick(damage);

                    return;
                }
            }
        }
    }
}