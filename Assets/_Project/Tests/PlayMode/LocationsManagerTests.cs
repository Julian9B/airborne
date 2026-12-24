namespace Airborne.Tests.PlayMode
{
    using System.Reflection;
    using Airborne.Features.Camera;
    using Airborne.Features.Locations;
    using Airborne.Features.Origins;
    using Airborne.Features.Shared;
    using Airborne.UI.Locations;
    using NUnit.Framework;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;
    using LocationsDatabase = Airborne.Features.Locations.Locations;

    public class LocationsManagerTests
    {
        private GameObject panelObject;
        private GameObject cameraObject;
        private GameObject labelObject;
        private GameObject buttonObject;
        private GameObject gameManagerObject;
        private LocationsManager manager;
        private CameraController cameraTarget;
        private TextMeshProUGUI label;
        private Button button;
        private GameManager gameManager;
        private GameManager previousGameManager;
        private LocationsDatabase database;
        private Origin origin;
        private Location firstLocation;
        private Location secondLocation;

        [SetUp]
        public void SetUp()
        {
            previousGameManager = GameManager.instance;
            gameManagerObject = new GameObject("Test GameManager");
            gameManagerObject.SetActive(false);
            gameManager = gameManagerObject.AddComponent<GameManager>();
            GameManager.instance = gameManager;

            origin = ScriptableObject.CreateInstance<Origin>();
            origin.originName = "Test origin";
            firstLocation = CreateLocation("First", new Vector3(1f, 10f, 2f));
            secondLocation = CreateLocation("Second", new Vector3(3f, 20f, 4f));
            database = ScriptableObject.CreateInstance<LocationsDatabase>();
            database.locations = new[] { firstLocation, secondLocation };

            cameraObject = new GameObject("Test camera target");
            cameraObject.SetActive(false);
            cameraTarget = cameraObject.AddComponent<CameraController>();
            labelObject = new GameObject("Test label", typeof(RectTransform));
            label = labelObject.AddComponent<TextMeshProUGUI>();
            buttonObject = new GameObject("Test button", typeof(RectTransform));
            button = buttonObject.AddComponent<Button>();

            panelObject = new GameObject("Test locations panel");
            panelObject.SetActive(false);
            manager = panelObject.AddComponent<LocationsManager>();
            SetField("locationDatabase", database);
            SetField("nameLabel", label);
            SetField("selectButton", button);
            SetField("cameraTarget", cameraTarget);
            panelObject.SetActive(true);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(panelObject);
            Object.DestroyImmediate(buttonObject);
            Object.DestroyImmediate(labelObject);
            Object.DestroyImmediate(cameraObject);
            Object.DestroyImmediate(gameManagerObject);
            Object.DestroyImmediate(database);
            Object.DestroyImmediate(firstLocation);
            Object.DestroyImmediate(secondLocation);
            Object.DestroyImmediate(origin);
            GameManager.instance = previousGameManager;
        }

        [Test]
        public void OnEnable_MultipleLocations_DisplaysFirstLocation()
        {
            AssertDisplayed(firstLocation);
        }

        [Test]
        public void NextLocation_AtLastLocation_WrapsToFirst()
        {
            manager.NextLocation();
            AssertDisplayed(secondLocation);

            manager.NextLocation();
            AssertDisplayed(firstLocation);
        }

        [Test]
        public void PreviousLocation_AtFirstLocation_WrapsToLast()
        {
            manager.PreviousLocation();
            AssertDisplayed(secondLocation);

            manager.PreviousLocation();
            AssertDisplayed(firstLocation);
        }

        [Test]
        public void NextAndPreviousLocation_OneLocation_KeepDisplayingIt()
        {
            database.locations = new[] { firstLocation };

            manager.NextLocation();
            AssertDisplayed(firstLocation);
            manager.PreviousLocation();
            AssertDisplayed(firstLocation);
        }

        [Test]
        public void SelectStartingLocation_AfterNavigation_SelectsCurrentLocationBeforeOtherListeners()
        {
            Location observedSelection = null;
            button.onClick.AddListener(() => observedSelection = gameManager.startingLocation);
            manager.NextLocation();
            manager.PreviousLocation();
            manager.NextLocation();

            button.onClick.Invoke();

            Assert.That(gameManager.startingLocation, Is.SameAs(secondLocation));
            Assert.That(observedSelection, Is.SameAs(secondLocation));
        }

        [Test]
        public void OnDisable_ButtonClicked_RemovesOnlyItsOwnListener()
        {
            int otherListenerCalls = 0;
            button.onClick.AddListener(() => otherListenerCalls++);
            gameManager.startingLocation = secondLocation;
            panelObject.SetActive(false);

            button.onClick.Invoke();

            Assert.That(gameManager.startingLocation, Is.SameAs(secondLocation));
            Assert.That(otherListenerCalls, Is.EqualTo(1));
        }

        [Test]
        public void OnEnable_AfterRepeatedReopening_SelectsCurrentLocationAndUnsubscribesOnDisable()
        {
            for (int i = 0; i < 3; i++)
            {
                panelObject.SetActive(false);
                panelObject.SetActive(true);
                AssertDisplayed(firstLocation);
                manager.NextLocation();
                button.onClick.Invoke();
                Assert.That(gameManager.startingLocation, Is.SameAs(secondLocation));
            }

            panelObject.SetActive(false);
            gameManager.startingLocation = firstLocation;
            button.onClick.Invoke();
            Assert.That(gameManager.startingLocation, Is.SameAs(firstLocation));
        }

        private Location CreateLocation(string locationName, Vector3 startingPoint)
        {
            var location = ScriptableObject.CreateInstance<Location>();
            location.locationName = locationName;
            location.origin = origin;
            location.startingPoint = startingPoint;
            return location;
        }

        private void SetField(string fieldName, object value)
        {
            var field = typeof(LocationsManager).GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(field, Is.Not.Null, $"Missing field: {fieldName}");
            field.SetValue(manager, value);
        }

        private void AssertDisplayed(Location location)
        {
            Assert.That(label.text, Is.EqualTo($"{location.locationName}, {origin.originName}"));
            Assert.That(cameraTarget.transform.position, Is.EqualTo(location.startingPoint));
        }
    }
}
