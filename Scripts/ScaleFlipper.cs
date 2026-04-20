using UnityEngine;

namespace ZazzzarDev.LudumDare59
{
    public class ScaleFlipper : MonoBehaviour
    {
        public Transform[] thingsToFlip;
        public Rigidbody2D velocityFlipRb2D;
        public Transform rotationFlipTf;

        void Update()
        {
            if(velocityFlipRb2D != null)
            {
                if(velocityFlipRb2D.linearVelocity.x > 0)
                {
                    foreach (Transform tf in thingsToFlip)
                    {
                        tf.localScale = new Vector3(1, 1, 1);
                    }
                }
                else if (velocityFlipRb2D.linearVelocity.x < 0)
                {
                    foreach (Transform tf in thingsToFlip)
                    {
                        tf.localScale = new Vector3(-1, 1, 1);
                    }
                }
            }

            if(rotationFlipTf != null)
            {
                //Debug.Log(rotationFlipTf.rotation.eulerAngles.z);
                if ((rotationFlipTf.rotation.eulerAngles.z < 90 || rotationFlipTf.rotation.eulerAngles.z > 270) && rotationFlipTf.rotation.y != 180)
                {
                    foreach (Transform tf in thingsToFlip)
                    {
                        tf.localScale = new Vector3(1, 1, 1);
                    }
                }
                else if ((rotationFlipTf.rotation.eulerAngles.z > 90 && rotationFlipTf.rotation.eulerAngles.z < 270) || rotationFlipTf.rotation.y == 180)
                {
                    foreach (Transform tf in thingsToFlip)
                    {
                        tf.localScale = new Vector3(1, -1, 1);
                    }
                }
            }
        }
    }
}
