using UnityEngine;
using ZazzzarDev.ECCS.Core;

namespace ZazzzarDev.LudumDare59.Tools
{
    public class SignalSetting : ECCS_ControllableComponent
    {
        public int currentSignal = -1;
        public SpriteRenderer spriteRen;
        public Transform spawnPos;
        //public int maxSignal = 6;

        protected override bool ComponentSetup()
        {
            if(spriteRen == null) return false;
            return true;
        }


    }
}
