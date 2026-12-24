namespace Airborne.Tests.EditMode
{
    using System;
    using Airborne.Features.Crew;
    using Airborne.Features.PlayerAirships;
    using Airborne.Features.Shared;
    using NUnit.Framework;
    using UnityEngine;
    using Object = UnityEngine.Object;

    public class CrewManagerTests
    {
        private GameObject crewObject;
        private GameObject gameObject;
        private CrewManager crew;
        private GameManager previousGameManager;
        private Airship airship;
        private CrewTask engines;
        private CrewTask repairs;

        [SetUp]
        public void SetUp()
        {
            previousGameManager = GameManager.instance;
            gameObject = new GameObject("Test GameManager");
            gameObject.SetActive(false);
            var gameManager = gameObject.AddComponent<GameManager>();
            airship = ScriptableObject.CreateInstance<Airship>();
            airship.crewAssignment = 3;
            gameManager.airship = airship;
            GameManager.instance = gameManager;

            crewObject = new GameObject("Test CrewManager");
            crewObject.SetActive(false);
            crew = crewObject.AddComponent<CrewManager>();
            engines = new CrewTask { taskId = "engines" };
            repairs = new CrewTask { taskId = "repairs" };
            crew.tasks.Add(engines);
            crew.tasks.Add(repairs);
            crew.Init(10);
        }

        [TearDown]
        public void TearDown()
        {
            GameManager.instance = previousGameManager;
            Object.DestroyImmediate(crewObject);
            Object.DestroyImmediate(gameObject);
            Object.DestroyImmediate(airship);
        }

        [Test]
        public void Init_ValidCapacity_ResetsAssignmentsAndAvailableCrew()
        {
            crew.AssignCrew("engines");
            crew.AssignCrew("repairs");

            crew.Init(7);

            Assert.That(crew.TotalCrew, Is.EqualTo(7));
            Assert.That(crew.UnassignedCrew, Is.EqualTo(7));
            Assert.That(engines.assigned, Is.Zero);
            Assert.That(repairs.assigned, Is.Zero);
            Assert.That(crew.GetAssigned("engines"), Is.Zero);
        }

        [Test]
        public void AssignCrew_InsufficientUnassignedCrew_LeavesStateUnchanged()
        {
            Assert.That(crew.AssignCrew("engines"), Is.True);
            Assert.That(crew.AssignCrew("engines"), Is.True);
            Assert.That(crew.AssignCrew("repairs"), Is.True);
            Assert.That(crew.AssignCrew("repairs"), Is.False);

            Assert.That(crew.TotalCrew, Is.EqualTo(10));
            Assert.That(crew.UnassignedCrew, Is.EqualTo(1));
            Assert.That(engines.assigned, Is.EqualTo(6));
            Assert.That(repairs.assigned, Is.EqualTo(3));
            Assert.That(crew.GetAssigned("engines"), Is.EqualTo(0.6f).Within(0.00001f));
        }

        [Test]
        public void RemoveCrew_EnoughAssignedCrew_ReturnsCrewToUnassigned()
        {
            crew.AssignCrew("engines");
            crew.AssignCrew("engines");

            Assert.That(crew.RemoveCrew("engines"), Is.True);
            Assert.That(engines.assigned, Is.EqualTo(3));
            Assert.That(crew.UnassignedCrew, Is.EqualTo(7));
            Assert.That(crew.GetAssigned("engines"), Is.EqualTo(0.3f).Within(0.00001f));
        }

        [Test]
        public void RemoveCrew_NotEnoughAssignedCrew_LeavesStateUnchanged()
        {
            crew.AssignCrew("engines");
            Assert.That(crew.RemoveCrew("repairs"), Is.False);

            airship.crewAssignment = 4;
            Assert.That(crew.RemoveCrew("engines"), Is.False);
            Assert.That(engines.assigned, Is.EqualTo(3));
            Assert.That(crew.UnassignedCrew, Is.EqualTo(7));
        }

        [Test]
        public void GetAssigned_ZeroTotalCrew_ReturnsZero()
        {
            crew.Init(0);

            Assert.That(crew.GetAssigned("engines"), Is.Zero);
            Assert.That(crew.AssignCrew("engines"), Is.False);
            Assert.That(crew.RemoveCrew("engines"), Is.False);
        }

        [TestCase("AssignCrew", null)]
        [TestCase("RemoveCrew", null)]
        [TestCase("GetAssigned", null)]
        public void TaskOperation_NullId_ThrowsArgumentNullException(string operation, string taskId)
        {
            var exception = Assert.Throws<ArgumentNullException>(() => InvokeOperation(operation, taskId));
            Assert.That(exception.ParamName, Is.EqualTo("taskId"));
            AssertStateUnchanged();
        }

        [TestCase("AssignCrew", "")]
        [TestCase("RemoveCrew", "")]
        [TestCase("GetAssigned", "")]
        [TestCase("AssignCrew", "  ")]
        [TestCase("RemoveCrew", "  ")]
        [TestCase("GetAssigned", "  ")]
        [TestCase("AssignCrew", "unknown")]
        [TestCase("RemoveCrew", "unknown")]
        [TestCase("GetAssigned", "unknown")]
        public void TaskOperation_InvalidId_ThrowsArgumentException(string operation, string taskId)
        {
            var exception = Assert.Throws<ArgumentException>(() => InvokeOperation(operation, taskId));
            Assert.That(exception.ParamName, Is.EqualTo("taskId"));
            AssertStateUnchanged();
        }

        [Test]
        public void AssignCrew_UnknownIdWithoutAvailableCrew_StillThrows()
        {
            crew.Init(0);
            Assert.Throws<ArgumentException>(() => crew.AssignCrew("unknown"));
            Assert.That(crew.UnassignedCrew, Is.Zero);
        }

        [TestCase("AssignCrew")]
        [TestCase("RemoveCrew")]
        [TestCase("GetAssigned")]
        public void TaskOperation_BeforeInitialization_ThrowsInvalidOperationException(string operation)
        {
            crew.taskLookup = null;
            var exception = Assert.Throws<InvalidOperationException>(() => InvokeOperation(operation, "engines"));
            Assert.That(exception.Message, Does.Contain("initialized"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("  ")]
        public void Init_InvalidTaskId_ThrowsWithoutChangingExistingState(string taskId)
        {
            crew.AssignCrew("engines");
            crew.tasks.Add(new CrewTask { taskId = taskId });

            Assert.Throws<InvalidOperationException>(() => crew.Init(20));
            Assert.That(crew.TotalCrew, Is.EqualTo(10));
            Assert.That(crew.UnassignedCrew, Is.EqualTo(7));
            Assert.That(engines.assigned, Is.EqualTo(3));
            Assert.That(crew.GetAssigned("engines"), Is.EqualTo(0.3f).Within(0.00001f));
        }

        [Test]
        public void Init_DuplicateTaskId_ThrowsWithoutChangingExistingState()
        {
            crew.AssignCrew("engines");
            crew.tasks.Add(new CrewTask { taskId = "engines" });

            var exception = Assert.Throws<InvalidOperationException>(() => crew.Init(20));
            Assert.That(exception.Message, Does.Contain("engines"));
            Assert.That(crew.TotalCrew, Is.EqualTo(10));
            Assert.That(crew.UnassignedCrew, Is.EqualTo(7));
            Assert.That(engines.assigned, Is.EqualTo(3));
            Assert.That(crew.GetAssigned("engines"), Is.EqualTo(0.3f).Within(0.00001f));
        }

        [Test]
        public void Init_NullTask_ThrowsWithoutChangingExistingState()
        {
            crew.AssignCrew("engines");
            crew.tasks.Add(null);

            Assert.Throws<InvalidOperationException>(() => crew.Init(20));
            Assert.That(crew.TotalCrew, Is.EqualTo(10));
            Assert.That(crew.UnassignedCrew, Is.EqualTo(7));
            Assert.That(engines.assigned, Is.EqualTo(3));
        }

        private void InvokeOperation(string operation, string taskId)
        {
            switch (operation)
            {
                case "AssignCrew":
                    crew.AssignCrew(taskId);
                    break;
                case "RemoveCrew":
                    crew.RemoveCrew(taskId);
                    break;
                case "GetAssigned":
                    crew.GetAssigned(taskId);
                    break;
                default:
                    throw new ArgumentException($"Unknown test operation: {operation}", nameof(operation));
            }
        }

        private void AssertStateUnchanged()
        {
            Assert.That(crew.TotalCrew, Is.EqualTo(10));
            Assert.That(crew.UnassignedCrew, Is.EqualTo(10));
            Assert.That(engines.assigned, Is.Zero);
            Assert.That(repairs.assigned, Is.Zero);
        }
    }
}
