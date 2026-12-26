namespace Airborne.Tests.PlayMode
{
    using System.Collections;
    using System.Reflection;
    using Airborne.Features.Crew;
    using Airborne.Features.PlayerAirships;
    using Airborne.Features.Shared;
    using NUnit.Framework;
    using UnityEngine;
    using UnityEngine.TestTools;
    using Object = UnityEngine.Object;

    public class PlayerAirshipManagerTests
    {
        private GameObject playerObject;
        private GameObject crewObject;
        private GameObject gameObject;
        private GameObject partsObject;
        private GameObject mastObject;
        private PlayerAirshipManager player;
        private Rigidbody body;
        private CrewManager crew;
        private Airship airship;
        private GameManager previousGameManager;
        private CrewManager previousCrewManager;

        [SetUp]
        public void SetUp()
        {
            previousGameManager = GameManager.instance;
            previousCrewManager = CrewManager.instance;
            gameObject = new GameObject("Test GameManager");
            gameObject.SetActive(false);
            var game = gameObject.AddComponent<GameManager>();
            airship = ScriptableObject.CreateInstance<Airship>();
            airship.crewAssignment = 5;
            game.airship = airship;
            GameManager.instance = game;

            crewObject = new GameObject("Test CrewManager");
            crewObject.SetActive(false);
            crew = crewObject.AddComponent<CrewManager>();
            crew.tasks.Add(new CrewTask { taskId = "mooring" });
            crew.tasks.Add(new CrewTask { taskId = "buoyancy" });
            crew.tasks.Add(new CrewTask { taskId = "repairs" });
            crew.Init(10);
            CrewManager.instance = crew;

            playerObject = new GameObject("Test player airship");
            player = playerObject.AddComponent<PlayerAirshipManager>();
            player.enabled = false;
            body = playerObject.GetComponent<Rigidbody>();
            body.useGravity = false;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(partsObject);
            Object.DestroyImmediate(mastObject);
            Object.DestroyImmediate(playerObject);
            Object.DestroyImmediate(crewObject);
            Object.DestroyImmediate(gameObject);
            Object.DestroyImmediate(airship);
            CrewManager.instance = previousCrewManager;
            GameManager.instance = previousGameManager;
        }

        [Test]
        public void Reset_BeforeFirstFrame_RestoresFlightAndMooringState()
        {
            SetProperty("Health", 0.4f);
            SetProperty("Gas", 0.2f);
            SetProperty("Ballast", 0.3f);
            SetProperty("Fuel", 0.1f);
            SetProperty("Throttle", 2f);
            SetProperty("TargetThrottle", 3);
            SetProperty("Airspeed", 4f);
            SetProperty("Buoyancy", 5f);
            player.mooringPosition = Vector3.one;
            player.cableStartPosition = Vector3.one;
            player.ToggleMooringCable();
            player.Capture();
            player.Dock();
            player.Repair();
            SetProperty("Gas", 0.2f);
            SetProperty("Ballast", 0.3f);
            SetProperty("Fuel", 0.1f);
            SetProperty("Throttle", 2f);
            SetProperty("TargetThrottle", 3);
            playerObject.transform.SetPositionAndRotation(new Vector3(1f, 4f, 2f), Quaternion.Euler(10f, 20f, 30f));
            body.linearVelocity = new Vector3(1f, 2f, 3f);
            body.angularVelocity = new Vector3(1f, 2f, 3f);

            player.Reset();

            Assert.That(player.Health, Is.EqualTo(1f));
            Assert.That(player.Gas, Is.EqualTo(1f));
            Assert.That(player.Ballast, Is.EqualTo(1f));
            Assert.That(player.Fuel, Is.EqualTo(1f));
            Assert.That(player.Throttle, Is.Zero);
            Assert.That(player.TargetThrottle, Is.Zero);
            Assert.That(player.Airspeed, Is.Zero);
            Assert.That(player.Buoyancy, Is.Zero);
            Assert.That(player.Altitude, Is.EqualTo(4f));
            Assert.That(player.CableOut, Is.False);
            Assert.That(player.Captured, Is.False);
            Assert.That(player.Docked, Is.False);
            Assert.That(player.mooringPosition, Is.EqualTo(Vector3.zero));
            Assert.That(player.cableStartPosition, Is.EqualTo(Vector3.zero));
            Assert.That(body.linearVelocity, Is.EqualTo(Vector3.zero));
            Assert.That(body.angularVelocity, Is.EqualTo(Vector3.zero));
            Assert.That(Quaternion.Angle(playerObject.transform.rotation, Quaternion.identity), Is.LessThan(0.001f));
            Assert.That(GetField<bool>(player, "repairing"), Is.False);
        }

        [Test]
        public void Reset_InactiveObjectBeforeAwake_InitializesRigidbody()
        {
            playerObject.SetActive(false);
            SetField(player, "rb", null);
            Assert.DoesNotThrow(() => player.Reset());
            Assert.That(GetField<Rigidbody>(player, "rb"), Is.SameAs(body));
        }

        [Test]
        public void Mooring_ValidCycle_RefillsAndRetractsCable()
        {
            player.ToggleMooringCable();
            player.Capture();
            SetProperty("Gas", 0.2f);
            SetProperty("Ballast", 0.3f);
            SetProperty("Fuel", 0.4f);
            SetProperty("Throttle", 2f);
            SetProperty("TargetThrottle", 3);
            player.Dock();

            Assert.That(player.CableOut && player.Captured && player.Docked, Is.True);
            Assert.That(player.Gas, Is.EqualTo(1f));
            Assert.That(player.Ballast, Is.EqualTo(1f));
            Assert.That(player.Fuel, Is.EqualTo(1f));
            Assert.That(player.Throttle, Is.Zero);
            Assert.That(player.TargetThrottle, Is.Zero);

            player.ToggleMooringCable();
            Assert.That(player.CableOut, Is.False);
            Assert.That(player.Captured, Is.False);
            Assert.That(player.Docked, Is.False);
        }

        [Test]
        public void Mooring_InvalidOrRepeatedTransitions_PreserveConsistentState()
        {
            player.Capture();
            player.Dock();
            player.Uncapture();
            player.Undock();
            Assert.That(player.CableOut || player.Captured || player.Docked, Is.False);

            player.ToggleMooringCable();
            player.Capture();
            player.Capture();
            player.Dock();
            SetProperty("Fuel", 0.4f);
            player.Dock();
            Assert.That(player.Fuel, Is.EqualTo(0.4f));
            player.Uncapture();
            Assert.That(player.CableOut, Is.True);
            Assert.That(player.Captured || player.Docked, Is.False);
            player.Uncapture();
            player.Undock();
            Assert.That(player.CableOut, Is.True);
        }

        [UnityTest]
        public IEnumerator PullMooringCable_NotCaptured_DoesNotApplyForce()
        {
            crew.AssignCrew("mooring");
            player.mooringPosition = Vector3.right * 10f;
            player.cableStartPosition = Vector3.zero;
            player.PullMooringCable();
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.That(body.linearVelocity.sqrMagnitude, Is.LessThan(0.000001f));
        }

        [UnityTest]
        public IEnumerator PullMooringCable_CapturedWithCrew_AppliesForceTowardMast()
        {
            crew.AssignCrew("mooring");
            player.ToggleMooringCable();
            player.Capture();
            player.mooringPosition = Vector3.right * 10f;
            player.cableStartPosition = Vector3.zero;
            player.PullMooringCable();
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.That(body.linearVelocity.x, Is.GreaterThan(0f));
        }

        [UnityTest]
        public IEnumerator ReleaseResources_AssignedCrew_UsesExpectedRateAndStopsAtZero()
        {
            crew.AssignCrew("buoyancy");
            SetField(player, "releasingSpeed", 1f);
            yield return null;
            float delta = Time.deltaTime;
            Assert.That(delta, Is.GreaterThan(0f));
            player.ReleaseGas();
            player.ReleaseBallast();
            float expected = Mathf.MoveTowards(1f, 0f, 0.5f * delta);
            Assert.That(player.Gas, Is.EqualTo(expected).Within(0.000001f));
            Assert.That(player.Ballast, Is.EqualTo(expected).Within(0.000001f));

            SetProperty("Gas", 0.5f * delta / 2f);
            SetProperty("Ballast", 0.5f * delta / 2f);
            player.ReleaseGas();
            player.ReleaseBallast();
            Assert.That(player.Gas, Is.Zero);
            Assert.That(player.Ballast, Is.Zero);
        }

        [UnityTest]
        public IEnumerator ReleaseResources_NoCrewOrDocked_DoesNotRelease()
        {
            SetField(player, "releasingSpeed", 1f);
            yield return null;
            player.ReleaseGas();
            player.ReleaseBallast();
            Assert.That(player.Gas, Is.EqualTo(1f));
            Assert.That(player.Ballast, Is.EqualTo(1f));

            crew.AssignCrew("buoyancy");
            player.ToggleMooringCable();
            player.Capture();
            player.Dock();
            player.ReleaseGas();
            player.ReleaseBallast();
            Assert.That(player.Gas, Is.EqualTo(1f));
            Assert.That(player.Ballast, Is.EqualTo(1f));
        }

        [Test]
        public void MooringParts_ContactAndReset_KeepCableAndStateInSync()
        {
            partsObject = new GameObject("Test airship parts");
            partsObject.SetActive(false);
            var parts = partsObject.AddComponent<AirshipPartsManager>();
            var cableObject = new GameObject("Cable");
            cableObject.transform.SetParent(partsObject.transform);
            var line = cableObject.AddComponent<LineRenderer>();
            line.positionCount = 2;
            var start = new GameObject("Start").transform;
            start.SetParent(partsObject.transform);
            start.position = new Vector3(2f, 3f, 4f);
            var end = new GameObject("End").AddComponent<CollisionNotifier>();
            end.transform.SetParent(partsObject.transform);
            var probe = new GameObject("Probe").AddComponent<CollisionNotifier>();
            probe.transform.SetParent(partsObject.transform);
            SetField(parts, "cable", line);
            SetField(parts, "cableStart", start);
            SetField(parts, "cableEnd", end);
            SetField(parts, "mooringProbe", probe);
            partsObject.SetActive(true);
            parts.enabled = false;
            mastObject = new GameObject("MooringPoint");
            mastObject.transform.position = new Vector3(5f, 6f, 7f);
            var mast = mastObject.AddComponent<BoxCollider>();
            SetField(parts, "cableLength", 1f);

            Invoke(parts, "CableContact", mast);
            Assert.That(player.Captured, Is.False);
            player.ToggleMooringCable();
            Invoke(parts, "CableContact", mast);
            Assert.That(player.Captured, Is.True);
            Assert.That(player.mooringPosition, Is.EqualTo(mastObject.transform.position));
            Invoke(parts, "ProbeContact", mast);
            Assert.That(player.Docked, Is.True);

            end.transform.position = start.position + Vector3.right;
            Invoke(parts, "UpdateDistance");
            Assert.That(player.Docked || player.Captured, Is.False);
            Assert.That(player.CableOut, Is.True);
            Invoke(parts, "CableContact", mast);
            Invoke(parts, "ProbeContact", mast);
            Assert.That(player.Docked, Is.True);
            end.transform.position = start.position + Vector3.right * 4f;
            Invoke(parts, "UpdateDistance");
            Assert.That(player.Docked || player.Captured, Is.False);
            Invoke(parts, "CableContact", mast);
            Invoke(parts, "ProbeContact", mast);
            Assert.That(player.Docked, Is.True);

            player.Reset();
            Assert.That(GetField<float>(parts, "cableLength"), Is.Zero);
            Assert.That(end.transform.position, Is.EqualTo(start.position));
            Assert.That(line.GetPosition(1), Is.EqualTo(start.position));
            Assert.That(player.CableOut || player.Captured || player.Docked, Is.False);

            SetField(parts, "cableLength", 1f);
            Invoke(parts, "CableContact", mast);
            Assert.That(player.Captured, Is.False);
        }

        private void SetProperty(string name, object value)
        {
            var property = typeof(PlayerAirshipManager).GetProperty(name, BindingFlags.Instance | BindingFlags.Public);
            Assert.That(property, Is.Not.Null, $"Missing property: {name}");
            property.SetValue(player, value);
        }

        private static void SetField(object target, string name, object value)
        {
            var field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(field, Is.Not.Null, $"Missing field: {name}");
            field.SetValue(target, value);
        }

        private static T GetField<T>(object target, string name)
        {
            var field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(field, Is.Not.Null, $"Missing field: {name}");
            return (T)field.GetValue(target);
        }

        private static void Invoke(object target, string name, params object[] arguments)
        {
            var method = target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(method, Is.Not.Null, $"Missing method: {name}");
            method.Invoke(target, arguments);
        }
    }
}
