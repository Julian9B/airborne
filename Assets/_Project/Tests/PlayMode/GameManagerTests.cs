namespace Airborne.Tests.PlayMode
{
    using System;
    using System.Reflection;
    using Airborne.Features.Crew;
    using Airborne.Features.PlayerAirships;
    using Airborne.Features.Shared;
    using NUnit.Framework;
    using UnityEngine;
    using UnityEngine.TestTools;
    using Object = UnityEngine.Object;

    public class GameManagerTests
    {
        private const string NAME_KEY = "shipName";

        private GameObject managerObject;
        private GameObject crewObject;
        private GameObject playerObject;
        private GameObject defaultPrefab;
        private GameObject otherPrefab;
        private GameManager manager;
        private CrewManager crew;
        private GameManager previousGameManager;
        private CrewManager previousCrewManager;
        private Airship defaultAirship;
        private Airship otherAirship;
        private Airships database;
        private bool hadSavedName;
        private string savedName;

        [SetUp]
        public void SetUp()
        {
            hadSavedName = PlayerPrefs.HasKey(NAME_KEY);
            savedName = PlayerPrefs.GetString(NAME_KEY);
            previousGameManager = GameManager.instance;
            previousCrewManager = CrewManager.instance;

            managerObject = new GameObject("Test GameManager");
            managerObject.SetActive(false);
            manager = managerObject.AddComponent<GameManager>();
            GameManager.instance = manager;
            crewObject = new GameObject("Test CrewManager");
            crewObject.SetActive(false);
            crew = crewObject.AddComponent<CrewManager>();
            CrewManager.instance = crew;
            playerObject = new GameObject("Test player airship");
            playerObject.SetActive(false);
            var player = playerObject.AddComponent<PlayerAirshipManager>();

            defaultPrefab = new GameObject("Default prefab");
            defaultPrefab.SetActive(false);
            otherPrefab = new GameObject("Other prefab");
            otherPrefab.SetActive(false);
            defaultAirship = ScriptableObject.CreateInstance<Airship>();
            defaultAirship.name = "Default asset";
            defaultAirship.shipName = "Default ship";
            defaultAirship.crewCapacity = 10;
            defaultAirship.prefab = defaultPrefab;
            otherAirship = ScriptableObject.CreateInstance<Airship>();
            otherAirship.shipName = "Other ship";
            otherAirship.crewCapacity = 20;
            otherAirship.prefab = otherPrefab;
            database = ScriptableObject.CreateInstance<Airships>();
            database.airships = new[] { defaultAirship, otherAirship };

            SetField("PlayerAirship", player);
            SetField("defaultAirship", defaultAirship);
            SetField("airshipDatabase", database);
            PlayerPrefs.DeleteKey(NAME_KEY);
        }

        [TearDown]
        public void TearDown()
        {
            if (hadSavedName)
            {
                PlayerPrefs.SetString(NAME_KEY, savedName);
            }
            else
            {
                PlayerPrefs.DeleteKey(NAME_KEY);
            }

            GameManager.instance = previousGameManager;
            CrewManager.instance = previousCrewManager;
            Object.DestroyImmediate(playerObject);
            Object.DestroyImmediate(managerObject);
            Object.DestroyImmediate(crewObject);
            Object.DestroyImmediate(defaultPrefab);
            Object.DestroyImmediate(otherPrefab);
            Object.DestroyImmediate(defaultAirship);
            Object.DestroyImmediate(otherAirship);
            Object.DestroyImmediate(database);
        }

        [Test]
        public void GetAirship_NoSavedSelection_LoadsAndSavesDefault()
        {
            manager.GetAirship();
            AssertLoaded(defaultAirship, defaultPrefab);
        }

        [Test]
        public void GetAirship_EmptySavedSelection_LoadsAndSavesDefault()
        {
            PlayerPrefs.SetString(NAME_KEY, "");
            manager.GetAirship();
            AssertLoaded(defaultAirship, defaultPrefab);
        }

        [Test]
        public void GetAirship_KnownSavedSelection_LoadsSelectedAirship()
        {
            PlayerPrefs.SetString(NAME_KEY, otherAirship.shipName);
            manager.GetAirship();
            AssertLoaded(otherAirship, otherPrefab);
        }

        [Test]
        public void GetAirship_SavedDefaultName_LoadsDefaultEvenWhenNotInDatabase()
        {
            database.airships = new[] { otherAirship };
            PlayerPrefs.SetString(NAME_KEY, defaultAirship.shipName);
            manager.GetAirship();
            AssertLoaded(defaultAirship, defaultPrefab);
        }

        [Test]
        public void GetAirship_AssetNameMatchesOtherShip_LoadsByShipName()
        {
            defaultAirship.name = otherAirship.shipName;
            PlayerPrefs.SetString(NAME_KEY, otherAirship.shipName);
            manager.GetAirship();
            AssertLoaded(otherAirship, otherPrefab);
        }

        [Test]
        public void GetAirship_ForcedDefault_LoadsAndSavesDefault()
        {
            SetField("alwaysDefault", true);
            PlayerPrefs.SetString(NAME_KEY, otherAirship.shipName);
            manager.GetAirship();
            AssertLoaded(defaultAirship, defaultPrefab);
        }

        [Test]
        public void GetAirship_UnknownSavedSelection_LogsWarningAndReplacesItWithDefault()
        {
            PlayerPrefs.SetString(NAME_KEY, "Removed ship");
            LogAssert.Expect(LogType.Warning, "Saved airship 'Removed ship' was not found. Loading the default airship.");
            manager.GetAirship();
            AssertLoaded(defaultAirship, defaultPrefab);
        }

        [Test]
        public void GetAirship_MissingDefault_ThrowsWithoutChangingSavedSelection()
        {
            SetField("defaultAirship", null);
            PlayerPrefs.SetString(NAME_KEY, otherAirship.shipName);
            Assert.Throws<InvalidOperationException>(() => manager.GetAirship());
            AssertUnchanged(otherAirship.shipName);
        }

        [Test]
        public void GetAirship_MissingDatabase_ThrowsWithoutChangingSavedSelection()
        {
            SetField("airshipDatabase", null);
            PlayerPrefs.SetString(NAME_KEY, otherAirship.shipName);
            Assert.Throws<InvalidOperationException>(() => manager.GetAirship());
            AssertUnchanged(otherAirship.shipName);
        }

        [Test]
        public void GetAirship_MissingDatabaseArray_ThrowsWithoutChangingSavedSelection()
        {
            database.airships = null;
            PlayerPrefs.SetString(NAME_KEY, otherAirship.shipName);
            Assert.Throws<InvalidOperationException>(() => manager.GetAirship());
            AssertUnchanged(otherAirship.shipName);
        }

        [Test]
        public void GetAirship_MissingDatabaseEntry_ThrowsWithoutChangingSavedSelection()
        {
            database.airships = new[] { otherAirship, null };
            PlayerPrefs.SetString(NAME_KEY, otherAirship.shipName);
            Assert.Throws<InvalidOperationException>(() => manager.GetAirship());
            AssertUnchanged(otherAirship.shipName);
        }

        private void SetField(string fieldName, object value)
        {
            var field = typeof(GameManager).GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(field, Is.Not.Null, $"Missing field: {fieldName}");
            field.SetValue(manager, value);
        }

        private void AssertLoaded(Airship expected, GameObject prefab)
        {
            Assert.That(manager.airship, Is.SameAs(expected));
            Assert.That(PlayerPrefs.GetString(NAME_KEY), Is.EqualTo(expected.shipName));
            Assert.That(crew.TotalCrew, Is.EqualTo(expected.crewCapacity));
            Assert.That(crew.UnassignedCrew, Is.EqualTo(expected.crewCapacity));
            Assert.That(playerObject.transform.childCount, Is.EqualTo(1));
            Assert.That(playerObject.transform.GetChild(0).name, Is.EqualTo(prefab.name + "(Clone)"));
        }

        private void AssertUnchanged(string expectedSavedName)
        {
            Assert.That(manager.airship, Is.Null);
            Assert.That(PlayerPrefs.GetString(NAME_KEY), Is.EqualTo(expectedSavedName));
            Assert.That(playerObject.transform.childCount, Is.Zero);
        }
    }
}
