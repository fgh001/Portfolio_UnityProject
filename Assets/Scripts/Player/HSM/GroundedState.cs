using UnityEngine;
using Game.Player.Control;

namespace Game.Player.HSM
{
    public class GroundedState : RooState
    {
        protected bool triggerJump;

        public GroundedState(string stateName, PlayerController player, StateMachine machine) : base(stateName, player, machine)
        {
        }

        protected override void Enter()
        {
            base.Enter();

            triggerJump = false;
        }

        protected override State Transition()
        {
            if (triggerJump && timeTiemr <= 0)
            {
                return player.Jump;
            }

            if (!player.IsGround)
            {
                return player.Fall;
            }

            return base.Transition();
        }

        protected override void Update(float dt)
        {
            base.Update(dt);

            if (Input.GetKeyDown(KeyCode.Space))
            {
                triggerJump = true;
                timeTiemr = 0.05f;
            }
        }
    }
}
