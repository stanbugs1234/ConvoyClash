using UnityEngine;
using UnityEngine.SceneManagement;

namespace ConvoyClash.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            ServiceLocator.Register(this);
        }

        public void LoadScene(string sceneName, LoadSceneMode mode = LoadSceneMode.Additive)
        {
            SceneManager.LoadSceneAsync(sceneName, mode);
        }

        public void UnloadScene(string sceneName)
        {
            SceneManager.UnloadSceneAsync(sceneName);
        }

        public void GoToMainMenu()
        {
            SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Additive);
        }

        public void StartMatchmaking()
        {
            SceneManager.LoadSceneAsync("Battle", LoadSceneMode.Additive);
        }

        void OnDestroy()
        {
            if (Instance == this)
                ServiceLocator.Unregister<GameManager>();
        }
    }
}
