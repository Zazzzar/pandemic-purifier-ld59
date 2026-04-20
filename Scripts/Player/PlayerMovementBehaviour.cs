using UnityEngine;
using UnityEngine.InputSystem;
using ZazzzarDev.ECCS.Core;
using ZazzzarDev.LudumDare59.CComponents;
using ZazzzarDev.LudumDare59.Managers;


namespace ZazzzarDev.LudumDare59.Player
{
    [CreateAssetMenu(fileName = "PlayerMovement", menuName = "Scriptable Objects/PlayerMovementSO")]
    public class PlayerMovementBehaviour : ECCS_Behaviour
    {
        public float maxSpeed = 5;
        public float maxAcceleration = 2.5f;
        public float jumpHeight = 5;

        private Rigidbody2D rb2D;
        private PlayerInput playerInput;
        private MovementData moveData;
        private Animator animator;
        private PlayerEquipment equipment;

        private InputAction moveAction;
        private InputAction jumpAction;

        public override void FixedUpdateBehaviour()
        {
            float nextXVelocityChange = moveAction.ReadValue<Vector2>().x;

            if (nextXVelocityChange == 0)
            {
                /*if(moveData.isGrounded == true)
                {
                    rb2D.linearVelocity = new Vector2 (rb2D.linearVelocity.x / 4, rb2D.linearVelocity.y);
                }*/
                return;
            }

            nextXVelocityChange *= (moveData.isGrounded) ? maxAcceleration : maxAcceleration / 2;
            Vector2 nextVelocityChange = 
                new Vector2(Mathf.Clamp(
                    rb2D.linearVelocity.x + nextXVelocityChange, 
                    (moveData.isWallSlidingLeft) ? 0 : -maxSpeed, 
                    (moveData.isWallSlidingRight) ? 0 : maxSpeed), 

                    rb2D.linearVelocity.y);

            rb2D.linearVelocity = nextVelocityChange;
        }

        public override void UpdateBehaviour()
        {
            AnimationUpdate();
        }

        protected override bool InitialiseBehaviour()
        {
            rb2D = Controller.GetComponent<Rigidbody2D>();
            playerInput = Controller.GetComponent<PlayerInput>();
            moveData = Controller.GetComponent<MovementData>();
            equipment = Controller.GetComponent<PlayerEquipment>();
            animator = Controller.GetComponent<Animator>();

            Controller.GetComponent<HealthData>().OnDeath.AddListener(() => { LevelManager.Instance.LoseLevel(); });

            if (rb2D == null || playerInput == null || moveData == null)
            {
                Debug.LogError("Failed PlayerMovementBehaviour Initialisation", this);
                return false;
            }

            moveAction = playerInput.actions.FindAction("Move");
            jumpAction = playerInput.actions.FindAction("Jump");

            jumpAction.performed += OnJump;

            return true;
        }

        private void OnJump(InputAction.CallbackContext callback)
        {
            if(moveData.isGrounded) rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, jumpHeight);
            
        }


        private void AnimationUpdate()
        {
            animator.SetBool("IsGrounded", moveData.isGrounded);
            animator.SetBool("IsRunning", rb2D.linearVelocity.magnitude > 0.2f);
            animator.SetBool("HasPurifier", equipment.purifierObj.activeSelf);
            animator.SetBool("HasScanner", equipment.scannerObj.activeSelf);
        }

        public override void UnsubscribeAll()
        {
            jumpAction.performed -= OnJump;
        }
    }
}