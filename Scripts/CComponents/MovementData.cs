using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using ZazzzarDev.ECCS.Core;

namespace ZazzzarDev.LudumDare59.CComponents
{
    public class MovementData : ECCS_ControllableComponent
    {
        private Rigidbody2D rb2D;
        private InputAction moveAction;

        [Header("Grounded")]
        public LayerMask groundedLayerMask;
        public Collider2D groundedCollider;
        public LayerMask wallLayerMask;
        public Collider2D[] wallSlideCollider;
        public bool isGrounded = true;
        public Vector2 groundedPoint;
        public bool isWallSlidingLeft, isWallSlidingRight;

        [Header("Friction")]
        //public bool useGravity = true;
        public float gravity = 2;
        public float xAirFriction = 1;
        public float groundedFriction = 1;

        protected override bool ComponentSetup()
        {
            rb2D = GetComponent<Rigidbody2D>();

            if(TryGetComponent<PlayerInput>(out PlayerInput input))
            {
                moveAction = input.actions.FindAction("Move");
            }
            

            if (rb2D == null) return false;
            return true;
        }


        private void FixedUpdate()
        {
            if (groundedCollider == null || (groundedCollider != null && groundedCollider.IsTouchingLayers(groundedLayerMask)))
            {
                isGrounded = true;
                RaycastHit2D hit = Physics2D.CircleCast((new Vector2(groundedCollider.transform.position.x, groundedCollider.transform.position.y) + groundedCollider.offset),
                    Mathf.Max(groundedCollider.bounds.extents.x, groundedCollider.bounds.extents.y), Vector2.zero, 0, groundedLayerMask);
                
                groundedPoint = hit.point;
            }
            else
            {
                isGrounded = false;
                rb2D.linearVelocity += Vector2.down * gravity * Time.fixedDeltaTime;
            }

            if (wallSlideCollider.Length == 2)
            {
                isWallSlidingLeft = wallSlideCollider[0].IsTouchingLayers(wallLayerMask);
                isWallSlidingRight = wallSlideCollider[1].IsTouchingLayers(wallLayerMask);
            }


            
            float xVelocitySign = Mathf.Sign(rb2D.linearVelocity.x);
            float yVelocitySign = Mathf.Sign(rb2D.linearVelocity.y);
            float xFrictionValue = 0;
            float yFrictionValue = 0;
            if (moveAction == null || (Mathf.Sign(moveAction.ReadValue<Vector2>().x) != 0 && isGrounded == true))
            {
                xFrictionValue = -xVelocitySign * ((isGrounded) ? groundedFriction : xAirFriction); //Mathf.Min(Mathf.Abs(rb2D.linearVelocity.x), xFriction);
                yFrictionValue = -yVelocitySign * ((isGrounded) ? groundedFriction : 0);
                    
                if(Mathf.Abs(xFrictionValue * Time.fixedDeltaTime) > Mathf.Abs(rb2D.linearVelocity.x))
                {
                    xFrictionValue = -rb2D.linearVelocity.x / Time.fixedDeltaTime;
                }
                if (Mathf.Abs(yFrictionValue * Time.fixedDeltaTime) > Mathf.Abs(rb2D.linearVelocity.y))
                {
                    yFrictionValue = -rb2D.linearVelocity.y / Time.fixedDeltaTime;
                }
            }

            rb2D.linearVelocity += new Vector2(xFrictionValue, yFrictionValue) * Time.fixedDeltaTime;
                
            
            if (Mathf.Abs(rb2D.linearVelocity.x) <= 0.1f)
            {
                rb2D.linearVelocity = new Vector2(0, rb2D.linearVelocity.y);
            }
            if (Mathf.Abs(rb2D.linearVelocity.y) <= 0.1f)
            {
                rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, 0);
            }
        }
    }
}
