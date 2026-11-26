using Game.Player.Control;
using UnityEngine;

namespace Game.Player.HSM
{
    public class IdleState : GroundedState
    {
        private Vector3 velocity;

        public IdleState(string stateName, PlayerController player, StateMachine machine) : base(stateName, player, machine)
        {
        }

        protected override void Enter()
        {
            base.Enter();

            player.StateChange(stateName);
        }

        protected override State Transition()
        {
            //Debug.Log(player.IsGoHitWall);

            if (!player.IsGoHitWall && player.InputDir.sqrMagnitude > 0.001f)
            {
                return player.Walk;
            }

            return base.Transition();
        }

        protected override void Update(float dt)
        {
            base.Update(dt);

            float speedReduceForce = player.MovementParams.speedReduceForce;
            velocity.x = Mathf.MoveTowards(velocity.x, 0f, dt * speedReduceForce);
            velocity.z = Mathf.MoveTowards(velocity.z, 0f, dt * speedReduceForce);
            player.Velocity = velocity;
        }
    }
}
