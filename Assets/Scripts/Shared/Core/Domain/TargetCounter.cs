namespace Shared.Core.Domain
{
    public sealed class TargetCounter
    {
        public TargetCounter(int required)
        {
            Required = required;
        }

        public int Required { get; }
        public int Counted { get; private set; }
        public int Destroyed { get; private set; }
        public int Escaped { get; private set; }
        public bool IsComplete => Counted >= Required;

        public void CountDestroyed()
        {
            Counted++;
            Destroyed++;
        }

        public void CountEscaped()
        {
            Counted++;
            Escaped++;
        }
    }
}
