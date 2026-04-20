using UnityEngine;
using static ZazzzarDev.LudumDare59.CComponents.GooData;

namespace ZazzzarDev.LudumDare59.Enemies
{
    [CreateAssetMenu(fileName = "_GooActions", menuName = "Scriptable Objects/GooActions")]
    public class GooActions : ScriptableObject
    {
        [Header("Goo Actions")]
        public MaxSizeAction maxSizeAction = MaxSizeAction.None;
        public IncreaseSizeAction increaseSizeAction = IncreaseSizeAction.None;
        public TakeDamageAction takeDamageAction = TakeDamageAction.None;
        public DeathAction deathAction = DeathAction.None;
        public WrongSignalAction wrongSignalAction = WrongSignalAction.None;

        [Header("Spawn Action")]
        public GameObject spawnObject;
        //public Transform spawnPosition;

        [Header("Split Action")]
        public GameObject splitObject;
        public int numOfSplitObjects = 2;

        [Header("Grow/Shrink Action")]
        public float scaleChange = 0.2f;

        [Header("Mutate Action")]
        public GameObject mutateObject;

        [Header("Explode Action")]
        public GameObject explodeObject;
        public int numOfExplodeObjects = 2;
        public float launchSpeed = 10;
        public float directionVariance = 1;
    }
}
