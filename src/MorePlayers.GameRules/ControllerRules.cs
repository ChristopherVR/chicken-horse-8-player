using MorePlayers.Core.Rules;

namespace MorePlayers.GameRules
{
    /// <summary>Which local players a gamepad or keyboard drives.</summary>
    public sealed class ControllerRules : RuleSet
    {
        public ControllerRules()
        {
            In(nameof(Controller))
                .Constructor.HasMax()
                .Method(nameof(Controller.AddPlayer)).HasMax()
                .Method(nameof(Controller.ClearPlayers)).HasMax()
                .Method(nameof(Controller.AssociateCharacter)).HasMax()
                .Method(nameof(Controller.RemovePlayer)).Has(limit => limit.Mask)
                .Method(nameof(Controller.GetLastPlayerNumber)).HasLastIndex()
                .Method(nameof(Controller.GetLastPlayerNumberAfter)).HasLastIndex();

            In(nameof(KeyboardInput))
                .Method(nameof(KeyboardInput.Reset)).HasMax();

            In(nameof(X360Controller))
                .Method(nameof(X360Controller.Reset)).HasMax();

            In(nameof(SwitchController))
                .Method(nameof(SwitchController.Reset)).HasMax();

            In(nameof(ControllerDisconnect))
                .Method(nameof(ControllerDisconnect.SetPromptForPlayer)).HasMax()
                .Method(nameof(ControllerDisconnect.assignControllerToPlayer)).HasMax();
        }
    }
}
