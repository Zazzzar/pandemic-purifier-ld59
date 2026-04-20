using System.Collections.Generic;
using UnityEngine;
using ECCS_Behaviour = ZazzzarDev.ECCS.Core.ECCS_Behaviour;
using ECCS_CComponent = ZazzzarDev.ECCS.Core.ECCS_ControllableComponent;

namespace ZazzzarDev.ECCS.Core
{
    public class ECCS_Controller : MonoBehaviour
    {
        [Header("Run-Time")]
        [SerializeField] private bool _hasInitialised = false;
        public bool HasInitialised { get => _hasInitialised; protected set => _hasInitialised = value; }

        [SerializeField] private bool _isActive = false;
        public bool IsActive { get => _isActive; protected set => _isActive = value; }
        [SerializeField] private List<ECCS_Behaviour> activeBehaviours = new List<ECCS_Behaviour>(); 

        [Header("Setup")]
        [SerializeField] private bool _selfInitialise = true;
        [SerializeField] private ECCS_Behaviour[] _initialBehaviours;

        
        private List<ECCS_CComponent> cComponents;


        public bool Initialise()
        {
            cComponents = new List<ECCS_CComponent>();
            if (InitialiseControllableComponents() == false)  return HasInitialised = false;
            if (ActivateControllableComponents() == false) return HasInitialised = false;
            if (_initialBehaviours.Length == 0) return HasInitialised = true;
            
            SetupBehaviours();

            return HasInitialised = true;
        }

        private bool InitialiseControllableComponents()
        {
            GetComponents<ECCS_CComponent>(cComponents);
            if (cComponents.Count == 0) return true;

            foreach (ECCS_CComponent component in cComponents)
            {
                if (component.Initialise() == false) return false;
            }

            // Initalisation complete, return true
            return true;
        }
        private bool ActivateControllableComponents()
        {
            if (cComponents.Count == 0) return true;

            foreach (ECCS_CComponent component in cComponents)
            {
                if (component.HasInitialised == false) return false;
                else component.Enable();
            }

            // Activation complete, return true
            return true;
        }
        private void DeactivateControllableComponents()
        {
            if (cComponents.Count == 0) return;

            foreach (ECCS_CComponent component in cComponents)
            {
                component.Disable();
            }
        }
        private void ResetControllableComponents()
        {
            if (cComponents.Count == 0) return;
            foreach (ECCS_CComponent component in cComponents)
            {
                component.ResetComponent();
            }
            cComponents.Clear();
        }

        public T GetCComponent<T>() where T : ECCS_ControllableComponent
        {
            if(cComponents.Count == 0) return default;
            foreach (ECCS_CComponent cComponent in cComponents)
            {
                if(cComponent.GetType() == typeof(T))
                {
                    return (T)cComponent;
                }
            }
            return null;
        }
        public T GetCComponent<T>(string componentTag) where T : ECCS_ControllableComponent
        {
            if (cComponents.Count == 0) return default;
            foreach (ECCS_CComponent cComponent in cComponents)
            {
                if (cComponent.GetType() == typeof(T) && cComponent.optionalTag == componentTag)
                {
                    return (T)cComponent;
                }
            }
            return null;
        }
        public T GetCComponent<T>(string componentTag, int componentID) where T : ECCS_ControllableComponent
        {
            if (cComponents.Count == 0) return default;
            foreach (ECCS_CComponent cComponent in cComponents)
            {
                if (cComponent.GetType() == typeof(T) && cComponent.optionalTag == componentTag && cComponent.iD == componentID)
                {
                    return (T)cComponent;
                }
            }
            return null;
        }        
        public T GetCComponent<T>(int componentID) where T : ECCS_ControllableComponent
        {
            if (cComponents.Count == 0) return default;
            foreach (ECCS_CComponent cComponent in cComponents)
            {
                if (cComponent.GetType() == typeof(T) && cComponent.iD == componentID)
                {
                    return (T)cComponent;
                }
            }
            return null;
        }
        public ECCS_CComponent GetCComponent(string componentTag)
        {
            if (cComponents.Count == 0) return null;
            foreach (ECCS_CComponent cComponent in cComponents)
            {
                if (cComponent.optionalTag == componentTag)
                {
                    return cComponent;
                }
            }
            return null;
        }
        public ECCS_CComponent GetCComponent(string componentTag, int componentID)
        {
            if (cComponents.Count == 0) return null;
            foreach (ECCS_CComponent cComponent in cComponents)
            {
                if (cComponent.optionalTag == componentTag && cComponent.iD == componentID)
                {
                    return cComponent;
                }
            }
            return null;
        }

        private bool SetupBehaviours()
        {
            bool value = true;
            foreach(ECCS_Behaviour behaviour in _initialBehaviours) 
            {
                if (value == true) value = AddBehaviour(behaviour);
                else break;
            }
            if (value == false)
            {
                Debug.LogError("Failed to Setup Behaviours: " + gameObject.name, this);
                ResetBehaviours();
            }
            return value;
        }
        private bool SetupBehaviour(ECCS_Behaviour behaviourTemplate)
        {
            ECCS_Behaviour newBehaviour = Instantiate(behaviourTemplate);
            if (newBehaviour.Initialise(this, behaviourTemplate) == false) { Debug.LogError("Behaviour setup failed: " + behaviourTemplate.name, this); return false; }
            newBehaviour.SetTemplateSource(behaviourTemplate);
            activeBehaviours.Add(newBehaviour);

            return true;
        }

        private void ResetBehaviours()
        {
            foreach (ECCS_Behaviour behaviour in activeBehaviours)
            {
                behaviour.ResetBehaviour();
            }
            activeBehaviours.Clear();
        }
        public bool AddBehaviour(ECCS_Behaviour behaviourTemplate)
        {
            if (ListContainsBehaviourInstanceOfTemplate(activeBehaviours, behaviourTemplate) == false) return SetupBehaviour(behaviourTemplate);
            else
            {
                Debug.LogWarning(behaviourTemplate.name + " already added to " + gameObject.name, this);
                return false;
            }
        }
        public void RemoveBehaviour(ECCS_Behaviour behaviourTemplate)
        {
            if (activeBehaviours.Count == 0) return;
            
            ECCS_Behaviour behaviourToRemove = null;

            if(TryGetBehaviourInstanceInList(activeBehaviours, behaviourTemplate, out behaviourToRemove))
            { 
                behaviourToRemove.ResetBehaviour();
                activeBehaviours.Remove(behaviourToRemove);
            }
        }

        private bool ListContainsBehaviourInstanceOfTemplate(List<ECCS_Behaviour> searchList, ECCS_Behaviour behaviourTemplate)
        {
            if(searchList == null || searchList.Count == 0) return false;
            foreach(ECCS_Behaviour instance in searchList)
            {
                if(instance.TemplateSource == behaviourTemplate) return true;
            }
            return false;
        }
        private bool TryGetBehaviourInstanceInList(List<ECCS_Behaviour> searchList, ECCS_Behaviour behaviourTemplate, out ECCS_Behaviour foundInstance)
        {
            if (searchList == null || searchList.Count == 0)
            {
                foundInstance = null;
                return false;
            }
            foreach (ECCS_Behaviour instance in searchList)
            {
                if (instance.TemplateSource == behaviourTemplate)
                {
                    foundInstance = instance;
                    return true;
                }
            }
            foundInstance = null;
            return false;
        }

        public T GetActiveBehaviour<T>() where T : ECCS_Behaviour
        {
            if (activeBehaviours.Count == 0) return null;
            foreach (ECCS_Behaviour behaviour in activeBehaviours)
            {
                if (behaviour.GetType() == typeof(T))
                {
                    return behaviour as T;
                }
            }
            return null;
        }
        public bool TryGetActiveBehaviour<T>(out T foundBehaviour) where T : ECCS_Behaviour
        {
            if (activeBehaviours.Count == 0) { foundBehaviour = null; return false; }
            foreach (ECCS_Behaviour behaviour in activeBehaviours)
            {
                if (behaviour.GetType() == typeof(T))
                {
                    foundBehaviour = behaviour as T;
                    return true;
                }
            }
            foundBehaviour = null;
            return false;
        }

        public List<ECCS_Behaviour> GetActiveBehavioursList()
        {
            List<ECCS_Behaviour> list = new List<ECCS_Behaviour>(activeBehaviours);
            return list;
        }
        public bool TryGetActiveBehavioursList(out List<ECCS_Behaviour> behaviourList)
        {
            List<ECCS_Behaviour> list = new List<ECCS_Behaviour>(activeBehaviours);
            if(list == null || list.Count == 0)
            {
                behaviourList = list;
                return false;
            }
            behaviourList = list;
            return true;
        }

        public void ResetController()
        {
            HasInitialised = false;
            ResetBehaviours();
            ResetControllableComponents();
        }
        public void Enable() 
        {
            if (HasInitialised) { IsActive = true; ActivateControllableComponents(); }
            else Debug.LogError("Attempted to enable " + gameObject.name + "'s Controller, failed as not initialised", this); 
        }
        public void Disable() { IsActive = false; DeactivateControllableComponents(); }


        private void Start()
        {
            if (_selfInitialise)
            {
                if (Initialise() == false)
                {
                    Debug.LogError(gameObject.name + ": Component failed initialisation", this);
                    return;
                }

                IsActive = true;

            }
        }

        private void Update()
        {
            if (HasInitialised == false || IsActive == false) return;

            foreach (ECCS_Behaviour behaviour in activeBehaviours)
            {
                if (behaviour.IsInitialised) { behaviour.UpdateBehaviour(); }
                else Debug.LogError(behaviour.name + " is not set up in " + gameObject.name, this);
            }
        }

        private void FixedUpdate()
        {
            if (HasInitialised == false || IsActive == false) return;

            foreach (ECCS_Behaviour behaviour in activeBehaviours)
            {
                if (behaviour.IsInitialised) { behaviour.FixedUpdateBehaviour(); }
                else Debug.LogError(behaviour.name + " is not set up in " + gameObject.name, this);
            }
        }

        private void OnDestroy()
        {
            if (activeBehaviours.Count > 0)
            {
                foreach (ECCS_Behaviour behaviour in activeBehaviours)
                {
                    behaviour.UnsubscribeAll();
                }
            }
        }
    }
}
