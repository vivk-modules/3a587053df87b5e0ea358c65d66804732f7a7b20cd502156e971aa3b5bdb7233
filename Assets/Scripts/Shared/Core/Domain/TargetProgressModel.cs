using System.Collections.Generic;
using System.Linq;

namespace Shared.Core.Domain
{
    public sealed class TargetProgressModel
    {
        public Dictionary<AsteroidType, TargetCounter> Counters { get; } = new();
        public bool IsComplete => Counters.Values.All(counter => counter.IsComplete);

        public static TargetProgressModel FromGeneratedLevel(GeneratedLevelData generatedLevel)
        {
            TargetProgressModel progress = new();

            foreach (GeneratedTargetData target in generatedLevel.Targets)
            {
                progress.Counters[target.AsteroidType] = new TargetCounter(target.RequiredCount);
            }

            return progress;
        }
    }
}
