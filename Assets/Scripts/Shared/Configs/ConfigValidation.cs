using Shared.Core.Common;
using UnityEngine;

namespace Shared.Configs
{
    public static class ConfigValidation
    {
        public static void RequireText(string value, string fieldName, Object owner)
        {
            if (string.IsNullOrWhiteSpace(value))
                Debug.LogWarning($"{owner.name}: {fieldName} must not be empty.", owner);
        }

        public static void ValidateRange(IntRange range, string fieldName, Object owner)
        {
            if (!range.IsValid)
                Debug.LogWarning($"{owner.name}: {fieldName} Min must be <= Max.", owner);
        }

        public static void ValidateRange(FloatRange range, string fieldName, Object owner)
        {
            if (!range.IsValid)
                Debug.LogWarning($"{owner.name}: {fieldName} Min must be <= Max.", owner);
        }

        public static IntRange ClampTargetTypeCountRange(IntRange range, int availableTargetCount)
        {
            int maxAvailable = Mathf.Clamp(availableTargetCount, 1, 4);
            int min = Mathf.Clamp(range.Min, 1, maxAvailable);
            int max = Mathf.Clamp(range.Max, min, maxAvailable);
            return new IntRange(min, max);
        }
    }
}
