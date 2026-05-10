using System;
using Shared.Core.Common;
using Shared.Core.Domain;

namespace Progression.Configs
{
    [Serializable]
    public sealed class TargetDefinition
    {
        public AsteroidType AsteroidType;
        public IntRange CountRange = new(3, 6);
    }
}
