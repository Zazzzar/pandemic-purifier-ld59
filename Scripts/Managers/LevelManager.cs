using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace ZazzzarDev.LudumDare59.Managers
{
    public class LevelManager : MonoBehaviour
    {
        private int levelId;
        public static LevelManager Instance = null;

        public bool hasWinCondition = false;

        private HashSet<GameObject> enemies = new HashSet<GameObject>();



        public enum LoadableScenes
        {
            //_boot = 0,
            MainMenu,
            Level0,
            Level1,
            Level2,
            Level3,
            Level4,
            Level5,
            Level6,
            Level7,
            Level8,
            Credits
        }

        private void Awake()
        {
            levelId = SceneManager.GetActiveScene().buildIndex;

            if (Instance == null || Instance.levelId != levelId)
            {
                Instance = this;
            }
            //else Destroy(gameObject);
        }

        private void Update()
        {
            //if (Instance != this) return;
            if (hasWinCondition && CheckWinCondition())
            {
                WinLevel();
            }
        }


        public void LoadScene(int id)
        {
            SceneManager.LoadScene(id, LoadSceneMode.Single);
        }
        public void LoadScene(LoadableScenes scene)
        {
            LoadScene((int)scene);
        }

        public void AddEnemy(GameObject gameObject)
        {
            enemies.Add(gameObject);
        }

        public void RemoveEnemy(GameObject gameObject)
        {
            enemies.Remove(gameObject);
        }

        public bool CheckWinCondition()
        {
            return enemies.Count == 0;
        }

        public void WinLevel()
        {
            //Debug.LogWarning("YOU WIN!!!");
        }
        public void LoseLevel()
        {
            LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
