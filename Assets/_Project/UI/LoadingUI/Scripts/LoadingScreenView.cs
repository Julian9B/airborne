namespace Airborne.UI.Loading
{
    using Airborne.Core.SceneManagement;
    using UnityEngine;
    using UnityEngine.UI;

    public class LoadingScreenView : MonoBehaviour
    {
        [SerializeField] private GameObject loadingScreen;
        [SerializeField] private Image logoFill;

        private void OnEnable()
        {
            SceneLoader.SceneLoadingStarted += Show;
            SceneLoader.SceneLoadingProgressChanged += SetProgress;
            SceneLoader.SceneLoadingCompleted += Hide;

            if (SceneLoader.Instance != null && SceneLoader.Instance.IsLoading)
            {
                Show();
                SetProgress(SceneLoader.Instance.LoadingProgress);
            }
        }

        private void OnDisable()
        {
            SceneLoader.SceneLoadingStarted -= Show;
            SceneLoader.SceneLoadingProgressChanged -= SetProgress;
            SceneLoader.SceneLoadingCompleted -= Hide;
        }

        public void Show()
        {
            loadingScreen.SetActive(true);
            logoFill.fillAmount = 0f;
        }

        public void SetProgress(float progress)
        {
            logoFill.fillAmount = Mathf.Clamp01(progress);
        }

        public void Hide()
        {
            loadingScreen.SetActive(false);
        }
    }
}
