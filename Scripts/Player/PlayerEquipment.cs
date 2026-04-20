using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using ZazzzarDev.LudumDare59.Managers;

namespace ZazzzarDev.LudumDare59.Player
{
    public class PlayerEquipment : MonoBehaviour
    {
        private PlayerInput playerInput;
        private InputAction equipScanner;
        private InputAction equipPurifier;

        public GameObject scannerObj;
        public GameObject purifierObj;

        private InputAction signalAction1, signalAction2, signalAction3, signalAction4, signalAction5, signalAction6;
        void Start()
        {
            playerInput = GetComponent<PlayerInput>();

            equipScanner = playerInput.actions.FindAction("EquipScanner");
            equipPurifier = playerInput.actions.FindAction("EquipPurifier");

            equipScanner.performed += EquipScanner;
            equipPurifier.performed += EquipPurifier;

            signalAction1 = playerInput.actions.FindAction("SetSignal1");
            signalAction2 = playerInput.actions.FindAction("SetSignal2");
            signalAction3 = playerInput.actions.FindAction("SetSignal3");
            signalAction4 = playerInput.actions.FindAction("SetSignal4");
            signalAction5 = playerInput.actions.FindAction("SetSignal5");
            signalAction6 = playerInput.actions.FindAction("SetSignal6");

            signalAction1.performed += EquipPurifier;
            signalAction2.performed += EquipPurifier;
            signalAction3.performed += EquipPurifier;
            signalAction4.performed += EquipPurifier;
            signalAction5.performed += EquipPurifier;
            signalAction6.performed += EquipPurifier;
        }

        private void EquipScanner(InputAction.CallbackContext context)
        {
            if(scannerObj != null)scannerObj.SetActive(true);
            if(purifierObj != null)purifierObj.SetActive(false);
        }

        private void EquipPurifier(InputAction.CallbackContext context)
        {
            if (scannerObj != null) scannerObj.SetActive(false);
            if (purifierObj != null) purifierObj.SetActive(true);
        }

        private void OnDestroy()
        {
            equipScanner.performed -= EquipScanner;
            equipPurifier.performed -= EquipPurifier;

            signalAction1.performed -= EquipPurifier;
            signalAction2.performed -= EquipPurifier;
            signalAction3.performed -= EquipPurifier;
            signalAction4.performed -= EquipPurifier;
            signalAction5.performed -= EquipPurifier;
            signalAction6.performed -= EquipPurifier;
        }
    }
}
