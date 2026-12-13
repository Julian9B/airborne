namespace Airborne
{
    using UnityEngine;
    using UnityEngine.UI;

    public class LoadingScreenView : MonoBehaviour
    {
        [SerializeField] private GameObject loadingScreen;
        [SerializeField] private Image logoFill;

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
