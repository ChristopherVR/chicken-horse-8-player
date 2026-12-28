using System.Collections;

namespace MorePlayers.Harness.Stages
{
    /// <summary>A part of a run that ends where the next one can start.</summary>
    internal interface IStage
    {
        string Name { get; }

        IEnumerator Run();
    }
}
