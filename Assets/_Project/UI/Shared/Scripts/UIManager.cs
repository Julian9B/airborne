namespace Airborne.UI.Shared
{
    using Airborne.Core.Camera;
    using Airborne.Features.Shared;
    using UnityEngine;

    public class UIManager : MonoBehaviour
    {
        [SerializeField] private GameObject gameUi;
        [SerializeField] private GameObject crashScreen;
        [SerializeField] private GameObject pauseUi;

        [HideInInspector] public GameObject activePopup;

        private void Awake()
        {
            CameraInputState.SetZoomBlocked(activePopup != null);
            GameManager.GameUiToggleRequested += ToggleCanvas;
            GameManager.GameUiShowRequested += ShowCanvas;
            GameManager.PauseStateChanged += SetPauseUiVisible;
            GameManager.CrashOccurred += ShowCrashScreen;

            if (GameManager.instance != null)
            {
                SetPauseUiVisible(GameManager.instance.IsPaused);
            }
        }

        private void OnDestroy()
        {
            GameManager.GameUiToggleRequested -= ToggleCanvas;
            GameManager.GameUiShowRequested -= ShowCanvas;
            GameManager.PauseStateChanged -= SetPauseUiVisible;
            GameManager.CrashOccurred -= ShowCrashScreen;
            CameraInputState.SetZoomBlocked(false);
        }

        private void ToggleCanvas()
        {
            gameObject.SetActive(!gameObject.activeSelf);
        }

        private void ShowCanvas()
        {
            gameObject.SetActive(true);
        }

        private void SetPauseUiVisible(bool isPaused)
        {
            if (pauseUi != null)
            {
                pauseUi.SetActive(isPaused);
            }
        }

        private void ShowCrashScreen()
        {
            if (activePopup != null)
            {
                TogglePopup(activePopup);
            }

            if (gameUi != null)
            {
                gameUi.SetActive(false);
            }

            if (crashScreen != null)
            {
                crashScreen.SetActive(true);
            }
        }

        public void ToggleVisibility(GameObject targetUI)
        {
            if (targetUI != null)
            {
                targetUI.SetActive(!targetUI.activeSelf);
                TogglePopup(activePopup);
            }
        }

        public void TogglePopup(GameObject targetPopup)
        {
            if (targetPopup != null)
            {
                if(targetPopup == activePopup)
                {
                    targetPopup.SetActive(false);
                    activePopup = null;
                    CameraInputState.SetZoomBlocked(false);
                    return;
                }

                if(activePopup != null)
                {
                    activePopup.SetActive(false);
                }

                targetPopup.SetActive(true);
                activePopup = targetPopup;
                CameraInputState.SetZoomBlocked(true);
            }

        }

        public void Quit() {
            Application.Quit();
        }
    }
}