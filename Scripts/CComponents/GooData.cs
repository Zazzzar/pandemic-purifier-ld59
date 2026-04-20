using UnityEngine;
using UnityEngine.Events;
using ZazzzarDev.ECCS.Core;
using ZazzzarDev.LudumDare59.Enemies;
using ZazzzarDev.LudumDare59.Managers;

namespace ZazzzarDev.LudumDare59.CComponents
{
    public class GooData : ECCS_ControllableComponent
    {
        public int maxSize = 3;
        public int currentSize = 1;

        public bool canNaturallyGrow = true;
        public float growthRate = 5;
        public float nextGrowth = 0;

        public GooActions gooActions;
        public Transform spawnPosition;
        public GameObject groundedSprite, airborneSprite;
        public float rotateSpeed = 90;


        private UnityAction OnMaxSizeAction; 
        private UnityAction OnSizeIncreaseAction;
        private UnityAction<int, int> OnTakeDamageAction;
        private UnityAction OnDeathAction;
        private UnityAction OnWrongSignalAction;

        private HealthData healthData;
        private MovementData movementData;

        public enum MaxSizeAction
        {
            None,
            Split,
            Spawn,
            Explode
        }
        public enum IncreaseSizeAction
        {
            None,
            Grow,
            Spawn
        }
        public enum TakeDamageAction
        {
            None,
            Shrink,
            Spawn
        }
        public enum DeathAction
        {
            None,
            Split,
            Explode
        }
        public enum WrongSignalAction
        {
            None,
            Mutate,
            Spawn
        }

        protected override void Start()
        {
            base.Start();
            LevelManager.Instance.AddEnemy(this.gameObject);
        }

        private void Update()
        {
            if (!(IsActive && HasInitialised)) return;

            if (canNaturallyGrow)
            {
                if(nextGrowth >= growthRate && currentSize < maxSize)
                {
                    nextGrowth = 0;
                    currentSize++;
                    OnSizeIncreaseAction.Invoke();
                }
                else
                {
                    nextGrowth += Time.deltaTime;
                }
            }

            if (currentSize == maxSize && gooActions.maxSizeAction != MaxSizeAction.None)
            {
                OnMaxSizeAction.Invoke();
            }

            if (movementData.isGrounded)
            {
                groundedSprite.SetActive(true);
                airborneSprite.SetActive(false);

                //if (movementData.groundedPoint != Vector2.zero)
                //{
                    //float xDiff = (movementData.groundedPoint.x - transform.position.x);
                    //float yDiff = (movementData.groundedPoint.y - transform.position.y);

                    //Vector2 orientation = (Mathf.Abs(xDiff) > Mathf.Abs(yDiff)) ? Vector2.right * xDiff / -xDiff : Vector2.up * yDiff / -yDiff;

                    //if (orientation.y > 0) transform.eulerAngles = Vector3.forward * 180;
                    //else if (orientation.y < 0) transform.eulerAngles = Vector3.forward * 0;
                    //else if (orientation.x > 0) transform.eulerAngles = Vector3.forward * 90;
                    //else if (orientation.x < 0) transform.eulerAngles = Vector3.forward * 270;
                //}
                //else transform.eulerAngles = Vector3.zero;

                transform.up = (movementData.groundedPoint != Vector2.zero) ? -((Vector3)movementData.groundedPoint - transform.position) : Vector2.up; 

            }
            else
            {
                groundedSprite.SetActive(false);
                airborneSprite.SetActive(true);
            }

        }

        private void FixedUpdate()
        {
            if(movementData.isGrounded == false)
            {
                transform.Rotate(Vector3.forward, rotateSpeed * Time.fixedDeltaTime);
            }
        }

        protected override bool ComponentSetup()
        {
            OnMaxSizeAction = ()=> { };
            OnSizeIncreaseAction = ()=> { };
            OnDeathAction = ()=> { };
            OnWrongSignalAction = ()=> { };

            movementData = GetComponent<MovementData>();

            if (TryGetComponent<HealthData>(out HealthData health)) { healthData = health; }
            else return false;

            OnTakeDamageAction = (int damage, int signal) =>
            {
                //Debug.Log(gameObject.name + " | " + damage);
                if (!(signal == -1 || signal == healthData.signal || healthData.signal == -1))
                    OnWrongSignalAction();
                    return;
            };

            //health.OnTakeDamage.AddListener(OnTakeDamageAction);
            //health.OnDeath.AddListener(OnDeathAction);
            //Debug.Log(healthData.OnDeath);


            SetupStartingActions();

            return true;
        }

        public override void Disable()
        {
            IsActive = false;
            healthData.OnTakeDamage.RemoveListener(OnTakeDamageAction);
            healthData.OnDeath.RemoveListener(OnDeathAction);
        }
        public override void Enable()
        {
            if (HasInitialised)
            {
                //Debug.Log(gameObject.name + " | GooData " + IsActive);
                if (IsActive == false)
                {
                    //Debug.Log(gameObject.name + " | enable" );
                    IsActive = true;
                    healthData.OnTakeDamage.AddListener(OnTakeDamageAction);
                    healthData.OnDeath.AddListener(OnDeathAction);
                }
            }
            else Debug.LogWarning(this + " in " + gameObject.name + " cannot be enabled is it is not initialised", this);
        }



        public void SpawnAction()
        {
            if (gooActions.spawnObject == null)
            {
                Debug.LogError("Tried to spawn null object", this);
                return;
            }
            if (gooActions.maxSizeAction == MaxSizeAction.Spawn && currentSize >= maxSize) currentSize--;
            Instantiate(gooActions.spawnObject, (spawnPosition == null) ? transform.position : spawnPosition.position, transform.rotation);
        }
        public void SpawnAction(int int1, int int2)
        {
            if (gooActions.spawnObject == null)
            {
                Debug.LogError("Tried to spawn null object", this);
                return;
            }

            Instantiate(gooActions.spawnObject, (spawnPosition == null) ? transform.position : spawnPosition.position, transform.rotation);
        }

        public void GrowAction()
        {
            transform.localScale += new Vector3(gooActions.scaleChange, gooActions.scaleChange, 0);
            healthData.maxHealth++;
            healthData.currentHealth++;
        }
        public void ShrinkAction()
        {
            if (currentSize > 1)
            {
                currentSize--;
                transform.localScale -= new Vector3(gooActions.scaleChange, gooActions.scaleChange, 0);
                healthData.maxHealth--;
            }
        }
        public void ShrinkAction(int damage, int signal)
        {
            if (currentSize > 1 && signal == healthData.signal)
            {
                currentSize--;
                transform.localScale -= new Vector3(gooActions.scaleChange, gooActions.scaleChange, 0);
                healthData.maxHealth--;
            }
        }

        public void SplitAction()
        {
            if (gooActions.splitObject == null)
            {
                Debug.LogError("Tried to split null object", this);
                return;
            }

            if(gooActions.numOfSplitObjects == 0) return;

            for (int i = 0; i < gooActions.numOfSplitObjects; i++)
            {
                Instantiate(gooActions.splitObject, transform.position, transform.rotation);
            }
            Disable();
            healthData.currentHealth = -99;
        }
        public void ExplodeAction()
        {
            if (gooActions.explodeObject == null)
            {
                Debug.LogError("Tried to explode null object", this);
                return;
            }

            if (gooActions.numOfExplodeObjects == 0) return;

            for (int i = 0; i < gooActions.numOfExplodeObjects; i++)
            {
                Rigidbody2D rb2D = Instantiate(gooActions.explodeObject, transform.position, transform.rotation).GetComponent<Rigidbody2D>();
                float varianceX = Random.Range(-gooActions.directionVariance, gooActions.directionVariance);
                float varianceY = Random.Range(-gooActions.directionVariance, gooActions.directionVariance);
                rb2D.linearVelocity = new Vector3(varianceX, varianceY).normalized * gooActions.launchSpeed;
            }
            Disable();
            healthData.currentHealth = -99;
        }
        public void MutateAction()
        {
            if (gooActions.mutateObject == null)
            {
                Debug.LogError("Tried to mutate null object", this);
                return;
            }

            Instantiate(gooActions.mutateObject, transform.position, transform.rotation);
            Disable();
            healthData.currentHealth = -99;
        }

        private void SetupStartingActions()
        {
            switch (gooActions.maxSizeAction)
            {
                case MaxSizeAction.None: break;
                case MaxSizeAction.Split: OnMaxSizeAction += SplitAction; break;
                case MaxSizeAction.Spawn: OnMaxSizeAction += SpawnAction; break;
                case MaxSizeAction.Explode: OnMaxSizeAction += ExplodeAction; break;
                default: break;
            }

            switch (gooActions.increaseSizeAction)
            {
                case IncreaseSizeAction.None: break;
                case IncreaseSizeAction.Grow: OnSizeIncreaseAction += GrowAction; break;
                case IncreaseSizeAction.Spawn: OnSizeIncreaseAction += SpawnAction; break;
                default: break;
            }

            switch (gooActions.takeDamageAction)
            {
                case TakeDamageAction.None: break;
                case TakeDamageAction.Shrink: OnTakeDamageAction += ShrinkAction; break;
                case TakeDamageAction.Spawn: OnTakeDamageAction += SpawnAction; break;
                default : break;
            }

            switch (gooActions.deathAction)
            {
                case DeathAction.None: break;
                case DeathAction.Split: OnDeathAction += SplitAction; break;
                case DeathAction.Explode: OnDeathAction += ExplodeAction; break;
                default : break;
            }

            switch (gooActions.wrongSignalAction)
            {
                case WrongSignalAction.None: break;
                case WrongSignalAction.Mutate: OnWrongSignalAction += MutateAction; break;
                case WrongSignalAction.Spawn: OnWrongSignalAction += SpawnAction; break;
                default: break;
            }

        }
    }
}
