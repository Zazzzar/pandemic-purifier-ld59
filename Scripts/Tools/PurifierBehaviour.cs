using UnityEngine;
using UnityEngine.InputSystem;
using ZazzzarDev.ECCS.Core;
using ZazzzarDev.LudumDare59.CComponents;
using ZazzzarDev.LudumDare59.Managers;
using ZazzzarDev.LudumDare59.Player;

namespace ZazzzarDev.LudumDare59.Tools
{
    [CreateAssetMenu(fileName = "PurifierBehaviour", menuName = "Scriptable Objects/PurifierBehaviourSO")]
    public class PurifierBehaviour : ECCS_Behaviour
    {
        [Header("Projectile Data")]
        public float launchSpeed = 10;
        public float launchSpeedVariance = 1;
        public float launchAngleVariance = 5;
        public float fireRate = 0.2f;
        
        private float nextFire = 0;

        public GameObject projectileObj;

        [Header("Signal Data")]
        public int maxSignal = 6;
        public Color[] foamColors;

        private PlayerInput playerInput;
        private SignalSetting signalSetting;

        private InputAction mousePosAction;
        private InputAction shootAction;
        private InputAction signalAction1, signalAction2, signalAction3, signalAction4, signalAction5, signalAction6;

        private bool isFiring;

        private Vector2 WorldMousePos { get { return Camera.main.ScreenToWorldPoint(mousePosAction.ReadValue<Vector2>()); } }

        public override void FixedUpdateBehaviour()
        {
            Controller.transform.right = (WorldMousePos - new Vector2(Controller.transform.position.x, Controller.transform.position.y));
        }

        public override void UpdateBehaviour()
        {
            if (isFiring) Fire();
            nextFire += Time.deltaTime;
        }

        protected override bool InitialiseBehaviour()
        {
            playerInput = Controller.GetComponentInParent<PlayerInput>();
            signalSetting = Controller.GetComponent<SignalSetting>();

            if (playerInput == null || signalSetting == null)
            {
                Debug.LogError("Failed PurifierBehaviour Initialisation", this);
                return false;
            }

            signalAction1 = playerInput.actions.FindAction("SetSignal1");
            signalAction2 = playerInput.actions.FindAction("SetSignal2");
            signalAction3 = playerInput.actions.FindAction("SetSignal3");
            signalAction4 = playerInput.actions.FindAction("SetSignal4");
            signalAction5 = playerInput.actions.FindAction("SetSignal5");
            signalAction6 = playerInput.actions.FindAction("SetSignal6");

            signalAction1.performed += CS1;
            signalAction2.performed += CS2;
            signalAction3.performed += CS3;
            signalAction4.performed += CS4;
            signalAction5.performed += CS5;
            signalAction6.performed += CS6;

            mousePosAction = playerInput.actions.FindAction("MousePos");

            shootAction = playerInput.actions.FindAction("Fire");
            shootAction.started += ShootAction_started;
            shootAction.canceled += ShootAction_canceled;

            ChangeSignal(1);

            return true;
        }

        private void ShootAction_canceled(InputAction.CallbackContext context)
        {
            isFiring = false;
        }

        private void ShootAction_started(InputAction.CallbackContext context)
        {
            //if (Controller == null) context.action.started -= ShootAction_started;
            Debug.Log(context.control);
            if (Controller.gameObject.activeSelf == false) return;
            isFiring = true;
        }

        private void Fire()
        {
            if (nextFire < fireRate) return;

            nextFire = 0;
            Rigidbody2D projectileRb2D = Instantiate(projectileObj, signalSetting.spawnPos.position, signalSetting.spawnPos.rotation).GetComponent<Rigidbody2D>();
            float randomSpeed = launchSpeed + Random.Range(-launchSpeedVariance, launchSpeedVariance);
            float randomRotation = Random.Range(-launchAngleVariance, launchAngleVariance);
            projectileRb2D.transform.Rotate(Vector3.forward, randomRotation);
            projectileRb2D.linearVelocity = projectileRb2D.transform.right.normalized * launchSpeed;
            projectileRb2D.GetComponent<ContactDamage>().signal = signalSetting.currentSignal;
            projectileRb2D.GetComponentInChildren<SpriteRenderer>().color = foamColors[(signalSetting.currentSignal == -1) ? 0 : signalSetting.currentSignal];
        }

        private void ChangeSignal(int signal)
        {
            if (signal >= 1 && signal <= maxSignal)
            {
                signalSetting.currentSignal = signal;
                signalSetting.spriteRen.color = foamColors[(signalSetting.currentSignal == -1) ? 0 : signalSetting.currentSignal];
            }
        }

        public override void UnsubscribeAll()
        {
            signalAction1.performed -= CS1;
            signalAction2.performed -= CS2;
            signalAction3.performed -= CS3;
            signalAction4.performed -= CS4;
            signalAction5.performed -= CS5;
            signalAction6.performed -= CS6;

            shootAction.started -= ShootAction_started;
            shootAction.canceled -= ShootAction_canceled;
        }

        void CS1(InputAction.CallbackContext context) { ChangeSignal(1); }
        void CS2(InputAction.CallbackContext context) { ChangeSignal(2); }
        void CS3(InputAction.CallbackContext context) { ChangeSignal(3); }
        void CS4(InputAction.CallbackContext context) { ChangeSignal(4); }
        void CS5(InputAction.CallbackContext context) { ChangeSignal(5); }
        void CS6(InputAction.CallbackContext context) { ChangeSignal(6); }
    }
}
