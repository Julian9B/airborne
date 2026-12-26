namespace Airborne.Features.Shared
{
    using Airborne.Features.Camera;
    using Airborne.Features.Crew;
    using Airborne.Features.Locations;
    using Airborne.Features.PlayerAirships;
    using Airborne.Features.Vehicles;
    using System;
    using UnityEngine;

    public class GameManager : MonoBehaviour
    {
        public static GameManager instance;

        public static event Action GameUiToggleRequested;
        public static event Action GameUiShowRequested;
        public static event Action<bool> PauseStateChanged;
        public static event Action CrashOccurred;

        [HideInInspector] public Airship airship;
        [HideInInspector] public Location startingLocation;

        [HideInInspector] public bool InFlight { get; private set; } = false;
        [HideInInspector] public bool FreeCam { get; private set; } = false;
        public bool IsPaused { get; private set; }

        [SerializeField] private PlayerAirshipManager PlayerAirship;
        [SerializeField] private CameraController cameraTarget;
        [SerializeField] private Airships airshipDatabase;

        [SerializeField] private Airship defaultAirship;
        [SerializeField] private bool alwaysDefault = false;

        public float worldScale = 0.1f;

        [HideInInspector] public Vehicle mainVehicle = Vehicle.Airship;

        private const string NAME_KEY = "shipName";

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
        }

        private void Update()
        {
            if (InFlight && PlayerAirship.Health <= 0)
                Crash();
        }

        // -----------------------------
        // GAME STATE
        // -----------------------------

        public void TogglePause()
        {
            IsPaused = !IsPaused;
            Time.timeScale = IsPaused ? 0 : 1;
            PauseStateChanged?.Invoke(IsPaused);
        }

        public void ToggleUi()
        {
            GameUiToggleRequested?.Invoke();
        }

        public void ToggleFreeCam()
        {
            FreeCam = !FreeCam;

            if (FreeCam)
                cameraTarget.EnterFreeCam();
            else
                cameraTarget.ExitFreeCam();
        }

        public void StartFlight()
        {
            InFlight = true;
            PlayerAirship.Reset();
        }

        public void StopFlight()
        {
            GameUiShowRequested?.Invoke();

            if (IsPaused)
                TogglePause();

            if (FreeCam)
                ToggleFreeCam();

            InFlight = false;
            PlayerAirship.Reset();
        }

        // -----------------------------
        // AIRSHIP LOADING
        // -----------------------------

        public void GetAirship()
        {
            if (defaultAirship == null)
            {
                throw new InvalidOperationException("Default airship is not configured.");
            }

            string shipName = PlayerPrefs.GetString(NAME_KEY);
            Airship airshipToLoad = defaultAirship;

            if (!alwaysDefault && !string.IsNullOrEmpty(shipName) && shipName != defaultAirship.shipName)
            {
                if (airshipDatabase == null || airshipDatabase.airships == null)
                {
                    throw new InvalidOperationException("Airship database is not configured.");
                }

                foreach (Airship candidate in airshipDatabase.airships)
                {
                    if (candidate == null)
                    {
                        throw new InvalidOperationException("Airship database contains a missing entry.");
                    }
                }

                Airship savedAirship = Array.Find(airshipDatabase.airships, candidate => candidate.shipName == shipName);
                if (savedAirship == null)
                {
                    Debug.LogWarning($"Saved airship '{shipName}' was not found. Loading the default airship.");
                }
                else
                {
                    airshipToLoad = savedAirship;
                }
            }

            LoadAirship(airshipToLoad);
        }

        public void LoadAirship(Airship selectedAirship)
        {
            foreach (Transform airship in PlayerAirship.transform)
                Destroy(airship.gameObject);

            airship = selectedAirship;
            CrewManager.instance.Init(airship.crewCapacity);

            Instantiate(airship.prefab, PlayerAirship.transform);

            if (PlayerPrefs.GetString(NAME_KEY) != airship.shipName)
                PlayerPrefs.SetString(NAME_KEY, selectedAirship.shipName);
        }

        public void LoadAirshipPosition()
        {
            PlayerAirship.transform.position = cameraTarget.transform.position;
        }

        // -----------------------------
        // CRASH
        // -----------------------------

        private void Crash()
        {
            StopFlight();
            CrashOccurred?.Invoke();
        }
    }
}
