using UnityEngine;

namespace Game.HSM
{
    public class GroundedState : RooState
    {
        protected bool triggerJump;

        public GroundedState(string stateName, Player player, StateMachine machine) : base(stateName, player, machine)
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
                return player._JumpState;
            }

            if (!player.IsGround)
            {
                return player._FallState;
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
