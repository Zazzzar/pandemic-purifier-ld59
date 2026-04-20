using UnityEngine;
using UnityEngine.InputSystem;
using ZazzzarDev.ECCS.Core;
using ZazzzarDev.LudumDare59.CComponents;
using ZazzzarDev.LudumDare59.Managers;

namespace ZazzzarDev.LudumDare59.Tools
{
    [CreateAssetMenu(fileName = "ScannerBehaviour", menuName = "Scriptable Objects/ScannerBehaviour")]
    public class ScannerBehaviour : ECCS_Behaviour
    {
        public ContactFilter2D raycastMask;
        public float maxDistance = 20;
        public PurifierBehaviour purifierData;

        [Header("LineRenderer")]
        public float lineWidth = 0.25f;
        public float waveScrollSpeed = 0.5f;

        private InputAction scanAction;
        private InputAction mousePosAction;
        private PlayerInput playerInput;
        private Animator animator;
        private Transform startScanPos;

        private LineRenderer lineRenderer;

        private bool isScanning;

        private Vector2 WorldMousePos { get { return Camera.main.ScreenToWorldPoint(mousePosAction.ReadValue<Vector2>()); } }

        public override void FixedUpdateBehaviour()
        {
            Vector2 dir = (WorldMousePos - new Vector2(Controller.transform.position.x, Controller.transform.position.y)).normalized;
            Controller.transform.right = dir;

            //Debug.Log(WorldMousePos + " | " + Controller.transform.right);

            if (isScanning)
            {
                Vector2 scanDir = (WorldMousePos - new Vector2(startScanPos.position.x, startScanPos.position.y)).normalized;
                lineRenderer.enabled = true;
                RaycastHit2D[] results = new RaycastHit2D[1];
                Ray2D ray = new Ray2D(startScanPos.position, scanDir);
                lineRenderer.SetPositions(new Vector3[] { ray.origin, ray.origin + ray.direction * maxDistance });
                lineRenderer.endColor = purifierData.foamColors[0];
                lineRenderer.startColor = purifierData.foamColors[0];

                //Debug.Log(lineRenderer.GetPosition(1));

                if(Physics2D.Raycast(ray.origin, ray.direction, raycastMask, results, maxDistance) > 0)
                {
                    lineRenderer.SetPosition(1, results[0].point);
                    HealthData healthData = results[0].collider.GetComponentInParent<HealthData>();
                    if (healthData == null) return;

                    lineRenderer.endColor = purifierData.foamColors[(healthData.signal == -1) ? 0 : healthData.signal];
                    lineRenderer.startColor = purifierData.foamColors[(healthData.signal == -1) ? 0 : healthData.signal];
                    //Debug.Log("SCAN: " + healthData.gameObject.name + " | Signal: " + healthData.signal);
                }
            }
            else lineRenderer.enabled = false;
            return;
        }

        public override void UpdateBehaviour()
        {
            //Debug.Log("Is scanning: " + isScanning + " | Controller: " + Controller.gameObject.activeSelf + " | " + Controller.GetActiveBehavioursList().Count);

            animator.SetBool("IsScanning", isScanning);

            return;
        }

        protected override bool InitialiseBehaviour()
        {
            playerInput = Controller.GetComponentInParent<PlayerInput>();
            scanAction = playerInput.actions.FindAction("Fire");

            scanAction.started += ScanAction_started;
            scanAction.canceled += ScanAction_canceled;

            mousePosAction = playerInput.actions.FindAction("MousePos");

            lineRenderer = Controller.GetComponent<LineRenderer>();
            lineRenderer.startWidth = lineWidth;
            lineRenderer.endWidth = lineWidth;

            lineRenderer.positionCount = 2;
            lineRenderer.startColor = Color.white;

            animator = Controller.GetComponent<Animator>();
            startScanPos = Controller.GetComponentInChildren<ScaleFlipper>().transform; // lazy way to get transform

            return true;
        }

        private void ScanAction_canceled(InputAction.CallbackContext context)
        {
            isScanning = false;
        }

        private void ScanAction_started(InputAction.CallbackContext context)
        {
            if (Controller == null || Controller.gameObject.activeSelf == false) return;
            isScanning = true;
        }

        public override void UnsubscribeAll()
        {
            scanAction.started -= ScanAction_started;
            scanAction.canceled -= ScanAction_canceled;
        }
    }
}