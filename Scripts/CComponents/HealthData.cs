using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using ZazzzarDev.ECCS.Core;
using ZazzzarDev.LudumDare59.Managers;

namespace ZazzzarDev.LudumDare59.CComponents
{
    public class HealthData : ECCS_ControllableComponent
    {
        public int maxHealth = 5;
        public int currentHealth;
        public int signal = -1;
        public UnityEvent<int,int> OnTakeDamage;
        public UnityEvent OnDeath;

        public bool hasRegeneration;
        public float regenerationRate = 5;
        public float nextRegeneration = 0;

        public List<GameObject> healthBars = new List<GameObject>();

        private void Update()
        {
            if(!(HasInitialised && IsActive)) return;

            if (hasRegeneration)
            {
                if(nextRegeneration >= regenerationRate && currentHealth < maxHealth)
                {
                    nextRegeneration = 0;
                    currentHealth++;
                }
                else
                {
                    nextRegeneration += Time.deltaTime;
                }
            }

            if(currentHealth <= 0)
            {
                OnDeath.Invoke();
                Die();
                return;
            }

            if (gameObject.tag == "Player")
            {
                for (int i = 0; i < healthBars.Count; i++)
                {
                    if (i < currentHealth) healthBars[i].SetActive(true);
                    else healthBars[i].SetActive(false);
                }
            }
        }

        protected override bool ComponentSetup()
        {
            currentHealth = maxHealth;
            OnTakeDamage = new UnityEvent<int, int>();
            OnDeath = new UnityEvent();


            //OnTakeDamage.AddListener(TakeDamage);
            
            return true;
        }
        public override void ResetComponent() 
        { 
            IsActive = false; 
            HasInitialised = false; 
            OnTakeDamage.RemoveAllListeners();
            OnDeath.RemoveAllListeners();
        }
        public override void Disable() 
        {
            IsActive = false;
            OnTakeDamage.RemoveListener(TakeDamage);
        }
        public override void Enable()
        {
            if (HasInitialised)
            {
                //Debug.Log(gameObject.name + " | HealthData " + IsActive);
                if (IsActive == false)
                {
                    IsActive = true;
                    OnTakeDamage.AddListener(TakeDamage);
                }
            }
            else Debug.LogWarning(this + " in " + gameObject.name + " cannot be enabled is it is not initialised", this);
        }

        public void TakeDamage(int damage, int signal)
        {
            if (!(signal == -1 || signal == this.signal || this.signal == -1)) return;

            nextRegeneration = 0;
            currentHealth -= damage;
        }
        public void Die()
        {
            LevelManager.Instance.RemoveEnemy(this.gameObject);
            GameObject.Destroy(gameObject);// TEMPORARY
            //gameObject.SetActive(false);
            //ResetComponent();
        }


    }
}
