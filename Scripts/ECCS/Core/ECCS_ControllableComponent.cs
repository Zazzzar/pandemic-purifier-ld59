using UnityEngine;

namespace ZazzzarDev.ECCS.Core
{
    public abstract class ECCS_ControllableComponent : MonoBehaviour
    {
        [Header("Run-Time")]        
        [SerializeField] private bool _hasInitialised = false;
        public bool HasInitialised { get => _hasInitialised; protected set => _hasInitialised = value; }

        [SerializeField] private bool _isActive = false;
        public bool IsActive { get => _isActive; protected set => _isActive = value; }


        [Header("Setup")]
        public string optionalTag;        
        public int iD;
        [SerializeField] protected bool _selfInitialise = false;

        
        /////////////////////////////////////////////////////
        // Default Initialisation / Interaction functions ///
        /////////////////////////////////////////////////////
        public virtual bool Initialise()
        {
            return HasInitialised = ComponentSetup();
        }
        public virtual void ResetComponent() { IsActive = false; HasInitialised = false; }
        public virtual void Disable() { IsActive = false;}
        public virtual void Enable() 
        { 
            if (HasInitialised == false) Debug.LogWarning(this + " in " + gameObject.name + " cannot be enabled is it is not initialised", this);
            else if (IsActive == false) IsActive = true; 
        }
        protected virtual void Start()
        {
            if(_selfInitialise)
            {
                if (Initialise() == false) Debug.LogError(gameObject.name + ": Component failed initialisation", this);
                Enable();
            }
        }

        ///////////////////////////////////////
        // Forced Implementation Functions  ///
        ///////////////////////////////////////
        protected abstract bool ComponentSetup();

    }
}

