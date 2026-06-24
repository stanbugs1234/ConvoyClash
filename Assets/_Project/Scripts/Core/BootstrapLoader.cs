using UnityEngine;
using UnityEngine.SceneManagement;

namespace ConvoyClash.Core
{
    public class BootstrapLoader : MonoBehaviour
    {
        [SerializeField] GameObject _gameManagerPrefab;
        [SerializeField] GameObject _audioManagerPrefab;

        static bool _initialized;

        async void Awake()
        {
            if (_initialized) { Destroy(gameObject); return; }
            _initialized = true;
            DontDestroyOnLoad(gameObject);

            Instantiate(_gameManagerPrefab);
            Instantiate(_audioManagerPrefab);

            await InitializeFirebase();

            SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Additive);
        }

        async System.Threading.Tasks.Task InitializeFirebase()
        {
#if FIREBASE_AVAILABLE
            var dependencyStatus = await Firebase.FirebaseApp.CheckAndFixDependenciesAsync();
            if (dependencyStatus != Firebase.DependencyStatus.Available)
                Debug.LogError($"Firebase dependency error: {dependencyStatus}");
#else
            await System.Threading.Tasks.Task.CompletedTask;
#endif
        }
    }
}
