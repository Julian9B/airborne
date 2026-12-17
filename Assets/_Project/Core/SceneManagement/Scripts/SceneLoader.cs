namespace Airborne.Core.SceneManagement
{
    using System;
    using System.Collections;
    using UnityEngine;
    using UnityEngine.SceneManagement;

    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private string initialScene = "MainGame";

        public static event Action SceneLoadingStarted;
        public static event Action<float> SceneLoadingProgressChanged;
        public static event Action SceneLoadingCompleted;

        public static SceneLoader Instance { get; private set; }

        public bool IsLoading { get; private set; }
        public float LoadingProgress { get; private set; }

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
            if (IsLoading)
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

            IsLoading = true;
            LoadingProgress = 0f;
            SceneLoadingStarted?.Invoke();
            StartCoroutine(LoadSceneRoutine(sceneName));
        }

        private IEnumerator LoadSceneRoutine(string sceneName)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
            if (operation == null)
            {
                Debug.LogError($"Scene '{sceneName}' could not be loaded. Check that it is enabled in Build Settings.");
                CompleteLoading();
                yield break;
            }

            operation.allowSceneActivation = false;

            while (operation.progress < 0.9f)
            {
                UpdateLoadingProgress(operation.progress / 0.9f);
                yield return null;
            }

            UpdateLoadingProgress(1f);
            operation.allowSceneActivation = true;

            while (!operation.isDone)
            {
                yield return null;
            }

            CompleteLoading();
        }

        private void UpdateLoadingProgress(float progress)
        {
            LoadingProgress = progress;
            SceneLoadingProgressChanged?.Invoke(LoadingProgress);
        }

        private void CompleteLoading()
        {
            IsLoading = false;
            SceneLoadingCompleted?.Invoke();
        }
    }
}
