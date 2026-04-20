using UnityEngine;
using ECCS_Controller = ZazzzarDev.ECCS.Core.ECCS_Controller;

namespace ZazzzarDev.ECCS.Core
{
    //[CreateAssetMenu(fileName = "ECCS_Behaviour", menuName = "Scriptable Objects/ECCS_Behaviour")]
    public abstract class ECCS_Behaviour : ScriptableObject 
    {
        public bool IsInitialised { get; protected set; }
        public ECCS_Controller Controller { get; protected set; }
        public ECCS_Behaviour TemplateSource { get; protected set; }

        /////////////////////////////////////////////////////
        // Default Initialisation / Interaction functions ///
        /////////////////////////////////////////////////////

        public virtual bool Initialise(ECCS_Controller controller, ECCS_Behaviour templateSource) 
        { 
            Controller = controller;
            TemplateSource = templateSource;
            return IsInitialised = InitialiseBehaviour(); 
        }
        public virtual void ResetBehaviour() { IsInitialised = false; Controller = null; }
        public void SetTemplateSource(ECCS_Behaviour source)
        {
            if(source.GetType() == this.GetType()) this.TemplateSource = source;
            else { Debug.LogError("Attempted to set source from incompatible ECCS_Behaviour template: " + source.name, this); }
        }
        public virtual void UnsubscribeAll() { }
        
        ///////////////////////////////////////
        // Forced Implementation Functions  ///
        ///////////////////////////////////////
        protected abstract bool InitialiseBehaviour();
        public abstract void UpdateBehaviour();
        public abstract void FixedUpdateBehaviour();

        public virtual bool BehaviourCondition()
        {
            return IsInitialised;
        }

        
    }
}
