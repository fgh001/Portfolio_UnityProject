using UnityEngine;

namespace Game.HSM
{
    public class IdleState : GroundedState
    {
        private Vector3 velocity;

        public IdleState(string stateName, Player player, StateMachine machine) : base(stateName, player, machine)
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
                return player._WalkState;
            }

            return base.Transition();
        }

        protected override void Update(float dt)
        {
            base.Update(dt);

            float speedReduceForce = player._MovementData.speedReduceForce;
            velocity.x = Mathf.MoveTowards(velocity.x, 0f, dt * speedReduceForce);
            velocity.z = Mathf.MoveTowards(velocity.z, 0f, dt * speedReduceForce);
            player.Velocity = velocity;
        }
    }
}
