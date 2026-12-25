namespace Airborne.Features.Units
{
    using System;
    using System.Collections.Generic;

    public static class UnitConverter
    {
        public static UnitSystem CurrentSystem;

        public static float ToDisplay(UnitEnum unitEnum, float baseValue)
        {
            return baseValue / GetUnit(unitEnum).multiplierToBase;
        }

        public static string UnitName(UnitEnum unitEnum)
        {
            return GetUnit(unitEnum).displayName;
        }

        internal static void ValidateSystem(UnitSystem system)
        {
            if (system == null)
            {
                throw new InvalidOperationException("A unit system must be set before converting units.");
            }

            if (system.units == null)
            {
                throw new InvalidOperationException($"Unit system '{system.systemName}' has no units list.");
            }

            var unitTypes = new HashSet<UnitEnum>();
            foreach (var unit in system.units)
            {
                ValidateUnit(unit, system);
                if (!unitTypes.Add(unit.unitEnum))
                {
                    throw new InvalidOperationException($"Unit system '{system.systemName}' has duplicate unit type '{unit.unitEnum}'.");
                }
            }

            foreach (UnitEnum unitEnum in Enum.GetValues(typeof(UnitEnum)))
            {
                if (!unitTypes.Contains(unitEnum))
                {
                    throw new InvalidOperationException($"Unit system '{system.systemName}' is missing unit type '{unitEnum}'.");
                }
            }
        }

        private static Unit GetUnit(UnitEnum unitEnum)
        {
            if (!Enum.IsDefined(typeof(UnitEnum), unitEnum))
            {
                throw new ArgumentOutOfRangeException(nameof(unitEnum), unitEnum, "Unknown unit type.");
            }

            if (CurrentSystem == null)
            {
                throw new InvalidOperationException("A unit system must be set before converting units.");
            }

            if (CurrentSystem.units == null)
            {
                throw new InvalidOperationException($"Unit system '{CurrentSystem.systemName}' has no units list.");
            }

            Unit match = null;
            foreach (var unit in CurrentSystem.units)
            {
                if (unit == null)
                {
                    throw new InvalidOperationException($"Unit system '{CurrentSystem.systemName}' contains a null unit.");
                }

                if (unit.unitEnum == unitEnum)
                {
                    if (match != null)
                    {
                        throw new InvalidOperationException($"Unit system '{CurrentSystem.systemName}' has duplicate unit type '{unitEnum}'.");
                    }

                    match = unit;
                }
            }

            if (match == null)
            {
                throw new InvalidOperationException($"Unit system '{CurrentSystem.systemName}' is missing unit type '{unitEnum}'.");
            }

            ValidateUnit(match, CurrentSystem);
            return match;
        }

        private static void ValidateUnit(Unit unit, UnitSystem system)
        {
            if (unit == null)
            {
                throw new InvalidOperationException($"Unit system '{system.systemName}' contains a null unit.");
            }

            if (!Enum.IsDefined(typeof(UnitEnum), unit.unitEnum))
            {
                throw new InvalidOperationException($"Unit system '{system.systemName}' contains unknown unit type '{unit.unitEnum}'.");
            }

            if (float.IsNaN(unit.multiplierToBase) || float.IsInfinity(unit.multiplierToBase) || unit.multiplierToBase <= 0f)
            {
                throw new InvalidOperationException($"Unit system '{system.systemName}' has an invalid multiplier for '{unit.unitEnum}'.");
            }

            if (string.IsNullOrWhiteSpace(unit.displayName))
            {
                throw new InvalidOperationException($"Unit system '{system.systemName}' has no display name for '{unit.unitEnum}'.");
            }
        }
    }
}
