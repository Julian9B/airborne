namespace Airborne
{
    using System.Collections;
    using UnityEngine;
    using UnityEngine.SceneManagement;

    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private string initialScene = "MainGame";
        [SerializeField] private LoadingScreenView loadingScreenView;

        public static SceneLoader Instance { get; private set; }

        private bool isLoading;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Start()
        {
            LoadScene(initialScene);
        }

        public void LoadScene(string sceneName)
        {
            if (isLoading)
            {
                Debug.LogWarning("A scene is already loading.");
                return;
            }

            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogError("Cannot load a scene with an empty name.");
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"Scene '{sceneName}' is not enabled in Build Settings.");
                return;
            }

            isLoading = true;
            StartCoroutine(LoadSceneRoutine(sceneName));
        }

        private IEnumerator LoadSceneRoutine(string sceneName)
        {
            if (loadingScreenView == null)
            {
                Debug.LogError("SceneLoader requires a LoadingScreenView reference.");
                isLoading = false;
                yield break;
            }

            loadingScreenView.Show();

            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
            if (operation == null)
            {
                Debug.LogError($"Scene '{sceneName}' could not be loaded. Check that it is enabled in Build Settings.");
                loadingScreenView.Hide();
                isLoading = false;
                yield break;
            }

            operation.allowSceneActivation = false;

            while (operation.progress < 0.9f)
            {
                loadingScreenView.SetProgress(operation.progress / 0.9f);
                yield return null;
            }

            loadingScreenView.SetProgress(1f);
            operation.allowSceneActivation = true;

            while (!operation.isDone)
            {
                yield return null;
            }

            loadingScreenView.Hide();
            isLoading = false;
        }
    }
}
