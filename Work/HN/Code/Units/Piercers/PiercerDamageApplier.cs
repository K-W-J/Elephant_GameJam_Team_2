using System;
using Grounds;
using UnityEngine;
using UnityEngine.Events;

namespace Work.HN.Code.Units.Piercers
{
    public class PiercerDamageApplier : MonoBehaviour
    {
        private int _damage;
        
        public void SetDamage(int damage)
        {
            _damage = damage;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Ground ground))
            {
                ground.Harvest(_damage);
            }
        }
    }
}