namespace Game.HSM
{
    public class AirState : RooState
    {
        public AirState(string stateName, Player player, StateMachine machine) : base(stateName, player, machine)
        {
        }

        protected override State Transition()
        {
            if (player.Character.velocity.y < 0)
            {
                return player._FallState;
            }

            if (player.IsGround)
            {
                return player._IdleState;
            }

            return base.Transition();
        }
    }
}
