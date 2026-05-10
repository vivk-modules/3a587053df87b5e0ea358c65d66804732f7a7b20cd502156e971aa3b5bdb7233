using System;

namespace Shared.Core.Common
{
    [Serializable]
    public struct FloatRange
    {
        public float Min;
        public float Max;

        public FloatRange(float min, float max)
        {
            Min = min;
            Max = max;
        }

        public bool IsValid => Min <= Max;
    }
}
