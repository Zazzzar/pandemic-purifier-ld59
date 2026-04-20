using UnityEngine;
using ZazzzarDev.ECCS.Core;
using ZazzzarDev.LudumDare59.CComponents;

namespace ZazzzarDev.LudumDare59.Enemies
{
    [CreateAssetMenu(fileName = "BasicGooBehaviour", menuName = "Scriptable Objects/BasicGooBehaviour")]
    public class BasicGooBehaviour : ECCS_Behaviour
    {
        public float hopRate = 2;
        private float nextHop = 0;

        public float launchSpeed = 10;

        private Rigidbody2D rb2D;
        private MovementData movementData;

        public override void FixedUpdateBehaviour()
        {

            if(nextHop >= hopRate && movementData.isGrounded)
            {
                nextHop = 0;
                rb2D.linearVelocity += (new Vector2(Random.Range(-2, 2), Random.Range(-2, 2)).normalized * launchSpeed);
            }
        }

        public override void UpdateBehaviour()
        {
            nextHop += Time.deltaTime;
        }

        protected override bool InitialiseBehaviour()
        {
            hopRate = Mathf.Max(hopRate + Random.Range(-1f, 1f), 0.2f);
            rb2D = Controller.GetComponent<Rigidbody2D>();
            movementData = Controller.GetComponent<MovementData>();

            if(rb2D == null || movementData == null) return false;

            return true;
        }
    }
}
