namespace MorePlayers.Harness.Reporting
{
    internal sealed class Check
    {
        public Check(string stage, string name, bool passed, string detail)
        {
            Stage = stage;
            Name = name;
            Passed = passed;
            Detail = detail;
        }

        public string Stage { get; }

        public string Name { get; }

        public bool Passed { get; }

        public string Detail { get; }
    }
}
