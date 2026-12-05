namespace VVK.Gameplay.Player
{
    public interface IPlayerMovementAbility
    {
        void Tick(in PlayerAbilityExecutionContext context);
        void OnGrounded();
    }
}