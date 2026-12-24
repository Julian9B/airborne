namespace Airborne.UI.Locations
{
    using Airborne.Features.Camera;
    using Airborne.Features.Locations;
    using Airborne.Features.Shared;
    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;

    public class LocationsManager : MonoBehaviour
    {
        [SerializeField] private Locations locationDatabase;
        [SerializeField] private TextMeshProUGUI nameLabel;
        [SerializeField] private Button selectButton;
        [SerializeField] private CameraController cameraTarget;

        private int currentIndex;

        void OnEnable()
        {
            LoadLocation(0);
            selectButton.onClick.AddListener(SelectStartingLocation);
        }

        void OnDisable()
        {
            selectButton.onClick.RemoveListener(SelectStartingLocation);
        }

        public void PreviousLocation()
        {
            if(currentIndex > 0)
            {
                LoadLocation(currentIndex - 1);
            }
            else
            {
                LoadLocation(locationDatabase.locations.Length - 1);
            }
        }

        public void NextLocation()
        {
            if(currentIndex < locationDatabase.locations.Length - 1)
            {
                LoadLocation(currentIndex + 1);
            }
            else
            {
                LoadLocation(0);
            }
        }

        private void LoadLocation (int index)
        {
            Location location = locationDatabase.locations[index];
            currentIndex = index;

            cameraTarget.SetPosition(location.startingPoint);

            nameLabel.text = $"{location.locationName}, {location.origin.originName}";
        }

        private void SelectStartingLocation()
        {
            GameManager.instance.startingLocation = locationDatabase.locations[currentIndex];
        }
    }
}
