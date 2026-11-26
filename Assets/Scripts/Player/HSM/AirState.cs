using Game.Player.Control;

namespace Game.Player.HSM
{
    public class AirState : RooState
    {
        public AirState(string stateName, PlayerController player, StateMachine machine) : base(stateName, player, machine)
        {
        }

        protected override State Transition()
        {
            if (player.Character.velocity.y < 0)
            {
                return player.Fall;
            }

            if (player.IsGround)
            {
                return player.Idle;
            }

            return base.Transition();
        }
    }
}
