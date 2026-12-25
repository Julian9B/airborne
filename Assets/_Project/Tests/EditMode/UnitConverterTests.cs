namespace Airborne.Tests.EditMode
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using Airborne.Features.Units;
    using NUnit.Framework;
    using UnityEditor;
    using UnityEngine;
    using Object = UnityEngine.Object;

    public class UnitConverterTests
    {
        private UnitSystem previousSystem;
        private UnitSystem system;
        private UnitSystem otherSystem;
        private UnitSystems database;
        private GameObject managerObject;
        private UnitSystemManager manager;

        [SetUp]
        public void SetUp()
        {
            previousSystem = UnitConverter.CurrentSystem;
            system = CreateSystem("Test");
            otherSystem = CreateSystem("Other");
            UnitConverter.CurrentSystem = system;

            database = ScriptableObject.CreateInstance<UnitSystems>();
            database.systems = new List<UnitSystem> { system, otherSystem };
            managerObject = new GameObject("Test UnitSystemManager");
            managerObject.SetActive(false);
            manager = managerObject.AddComponent<UnitSystemManager>();
            typeof(UnitSystemManager).GetField("database", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(manager, database);
        }

        [TearDown]
        public void TearDown()
        {
            UnitConverter.CurrentSystem = previousSystem;
            Object.DestroyImmediate(managerObject);
            Object.DestroyImmediate(database);
            Object.DestroyImmediate(system);
            Object.DestroyImmediate(otherSystem);
        }

        [TestCase(UnitEnum.Length, 0f, 0f)]
        [TestCase(UnitEnum.Length, 10f, 5f)]
        [TestCase(UnitEnum.Length, -10f, -5f)]
        public void ToDisplay_ValidUnit_ConvertsBaseValue(UnitEnum unitType, float value, float expected)
        {
            Assert.That(UnitConverter.ToDisplay(unitType, value), Is.EqualTo(expected).Within(0.00001f));
        }

        [Test]
        public void UnitName_ValidUnit_ReturnsDisplayName()
        {
            Assert.That(UnitConverter.UnitName(UnitEnum.Length), Is.EqualTo("Length"));
        }

        [TestCase(-1)]
        [TestCase(999)]
        public void Conversion_UnknownUnitType_ThrowsArgumentOutOfRangeException(int value)
        {
            var unitType = (UnitEnum)value;
            Assert.Throws<ArgumentOutOfRangeException>(() => UnitConverter.ToDisplay(unitType, 10f));
            Assert.Throws<ArgumentOutOfRangeException>(() => UnitConverter.UnitName(unitType));
        }

        [Test]
        public void Conversion_NoCurrentSystem_ThrowsInvalidOperationException()
        {
            UnitConverter.CurrentSystem = null;
            AssertInvalidConversion();
        }

        [Test]
        public void Conversion_NullUnitList_ThrowsInvalidOperationException()
        {
            system.units = null;
            AssertInvalidConversion();
        }

        [Test]
        public void Conversion_MissingUnit_ThrowsInvalidOperationException()
        {
            system.units.RemoveAt(0);
            AssertInvalidConversion();
        }

        [Test]
        public void Conversion_NullUnit_ThrowsInvalidOperationException()
        {
            system.units.Add(null);
            AssertInvalidConversion();
        }

        [Test]
        public void Conversion_DuplicateUnit_ThrowsInvalidOperationException()
        {
            system.units.Add(new Unit { unitEnum = UnitEnum.Length, displayName = "m", multiplierToBase = 1f });
            AssertInvalidConversion();
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        [TestCase(float.NegativeInfinity)]
        public void Conversion_InvalidMultiplier_ThrowsInvalidOperationException(float multiplier)
        {
            system.units[0].multiplierToBase = multiplier;
            AssertInvalidConversion();
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase(" ")]
        public void Conversion_MissingDisplayName_ThrowsInvalidOperationException(string displayName)
        {
            system.units[0].displayName = displayName;
            AssertInvalidConversion();
        }

        [Test]
        public void SetSystem_ValidSystems_UpdatesStateAndNotifiesOncePerChange()
        {
            int changes = 0;
            UnitSystem notified = null;
            manager.OnSystemChanged += value => { changes++; notified = value; };

            manager.SetSystem(0);
            Assert.That(manager.CurrentSystem, Is.SameAs(system));
            Assert.That(UnitConverter.CurrentSystem, Is.SameAs(system));
            Assert.That(notified, Is.SameAs(system));
            Assert.That(changes, Is.EqualTo(1));

            manager.SetSystem("Test");
            Assert.That(changes, Is.EqualTo(1));
            manager.SetSystem("Other");
            Assert.That(manager.CurrentSystem, Is.SameAs(otherSystem));
            Assert.That(UnitConverter.CurrentSystem, Is.SameAs(otherSystem));
            Assert.That(notified, Is.SameAs(otherSystem));
            Assert.That(changes, Is.EqualTo(2));
        }

        [TestCase("missing")]
        [TestCase("null-list")]
        [TestCase("null-unit")]
        [TestCase("duplicate")]
        [TestCase("unknown")]
        [TestCase("multiplier")]
        [TestCase("name")]
        public void SetSystem_InvalidConfiguration_RejectsWithoutChangingState(string defect)
        {
            manager.SetSystem(0);
            int changes = 0;
            manager.OnSystemChanged += value => changes++;
            switch (defect)
            {
                case "missing": otherSystem.units.RemoveAt(0); break;
                case "null-list": otherSystem.units = null; break;
                case "null-unit": otherSystem.units.Add(null); break;
                case "duplicate": otherSystem.units.Add(otherSystem.units[0]); break;
                case "unknown": otherSystem.units[0].unitEnum = (UnitEnum)999; break;
                case "multiplier": otherSystem.units[0].multiplierToBase = 0f; break;
                case "name": otherSystem.units[0].displayName = ""; break;
                default: Assert.Fail($"Unknown defect: {defect}"); break;
            }

            Assert.Throws<InvalidOperationException>(() => manager.SetSystem(1));
            Assert.Throws<InvalidOperationException>(() => manager.SetSystem("Other"));
            Assert.That(manager.CurrentSystem, Is.SameAs(system));
            Assert.That(UnitConverter.CurrentSystem, Is.SameAs(system));
            Assert.That(changes, Is.Zero);
        }

        [Test]
        public void SetSystem_NullSystem_RejectsWithoutChangingState()
        {
            manager.SetSystem(0);
            database.systems[1] = null;
            Assert.Throws<InvalidOperationException>(() => manager.SetSystem(1));
            Assert.That(manager.CurrentSystem, Is.SameAs(system));
            Assert.That(UnitConverter.CurrentSystem, Is.SameAs(system));
        }

        [Test]
        public void SetSystem_CurrentSystemBecomesInvalid_RejectsReapplication()
        {
            manager.SetSystem(0);
            system.units.RemoveAt(0);
            Assert.Throws<InvalidOperationException>(() => manager.SetSystem(0));
        }

        [TestCase("Metric")]
        [TestCase("Imperial")]
        [TestCase("Aviation")]
        public void SetSystem_ProjectAsset_ContainsValidCompleteConfiguration(string assetName)
        {
            var asset = AssetDatabase.LoadAssetAtPath<UnitSystem>($"Assets/_Project/_Features/Units/Data/{assetName}.asset");
            Assert.That(asset, Is.Not.Null);
            database.systems.Add(asset);
            Assert.DoesNotThrow(() => manager.SetSystem(2));
            foreach (UnitEnum unitType in Enum.GetValues(typeof(UnitEnum)))
            {
                Assert.That(UnitConverter.UnitName(unitType), Is.Not.Empty);
                Assert.That(float.IsNaN(UnitConverter.ToDisplay(unitType, 1f)), Is.False);
            }
        }

        private static UnitSystem CreateSystem(string name)
        {
            var result = ScriptableObject.CreateInstance<UnitSystem>();
            result.systemName = name;
            result.units = new List<Unit>();
            foreach (UnitEnum unitType in Enum.GetValues(typeof(UnitEnum)))
            {
                result.units.Add(new Unit { unitEnum = unitType, displayName = unitType.ToString(), multiplierToBase = 2f });
            }

            return result;
        }

        private static void AssertInvalidConversion()
        {
            Assert.Throws<InvalidOperationException>(() => UnitConverter.ToDisplay(UnitEnum.Length, 10f));
            Assert.Throws<InvalidOperationException>(() => UnitConverter.UnitName(UnitEnum.Length));
        }
    }
}
