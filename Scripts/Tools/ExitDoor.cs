using UnityEngine;
using ZazzzarDev.LudumDare59.Managers;

namespace ZazzzarDev.LudumDare59.Tools
{
    public class ExitDoor : MonoBehaviour
    {
        public LevelManager.LoadableScenes nextScene;
        public Collider2D exitCollider;
        public SpriteRenderer spriteRenderer;
        public Sprite closedDoorSprite;
        public Sprite openDoorSprite;
        public LayerMask layerMask;


        private void Update()
        {
            if (LevelManager.Instance.CheckWinCondition())
            {
                spriteRenderer.sprite = openDoorSprite;
                if (exitCollider.IsTouchingLayers(layerMask))
                {
                    LevelManager.Instance.LoadScene(nextScene);
                }
            }
            else
            {
                spriteRenderer.sprite = closedDoorSprite;
            }
        }
    }
}
