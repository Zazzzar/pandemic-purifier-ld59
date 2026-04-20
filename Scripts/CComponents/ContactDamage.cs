using UnityEngine;
using System.Collections.Generic;
using ZazzzarDev.ECCS.Core;

namespace ZazzzarDev.LudumDare59.CComponents
{
    public class ContactDamage : ECCS_ControllableComponent
    {
        public int damage = 1;
        public int signal = -1;
        public ContactFilter2D contactFilterMask;
        public Collider2D contactCollider;
        private List<Collider2D> colliders;
        public bool destroyOnContact = false;

        private float nextDamageTick = 1;
        private float damageTickRate = 0.5f;

        //private Rigidbody2D rb2D;

        protected override bool ComponentSetup()
        {
            if(contactCollider == null) return false;
            colliders = new List<Collider2D>();

            return true;
        }

        private void FixedUpdate()
        {
            if(!(IsActive && HasInitialised)) return;

            colliders.Clear();
            if (nextDamageTick > damageTickRate)
            {
                if (contactCollider.Overlap(contactFilterMask, colliders) > 0)
                {
                    foreach (Collider2D collider in colliders)
                    {
                        HealthData health = collider.GetComponentInParent<HealthData>();
                        if (health == null) continue;

                        health.OnTakeDamage.Invoke(damage, signal);
                        nextDamageTick = 0;

                        if (destroyOnContact) 
                        { 
                            if(TryGetComponent(out HealthData healthData))
                            {
                                healthData.currentHealth = -99;
                            }
                            else Destroy(gameObject); 
                        }

                    }
                }
            }
        }

        private void Update()
        {
            nextDamageTick += Time.deltaTime;
        }

        //private void OnCollisionEnter2D(Collision2D collision)
        //{
        //    if(collision.collider.)
        //}
    }
}
