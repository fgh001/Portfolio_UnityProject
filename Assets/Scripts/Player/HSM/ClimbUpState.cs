using Game.Player.Control;

namespace Game.Player.HSM
{
    public class ClimbUpState : GroundedState
    {
        public ClimbUpState(string stateName, PlayerController player, StateMachine machine) : base(stateName, player, machine)
        {
        }
    }
}
