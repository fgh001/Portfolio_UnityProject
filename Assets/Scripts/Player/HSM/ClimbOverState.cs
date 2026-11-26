using Game.Player.Control;

namespace Game.Player.HSM
{
    public class ClimbOverState : GroundedState
    {
        public ClimbOverState(string stateName, PlayerController player, StateMachine machine) : base(stateName, player, machine)
        {
        }
    }
}
