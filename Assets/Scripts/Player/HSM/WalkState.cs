using UnityEngine;
using Game.Player.Control;

namespace Game.Player.HSM
{
    public class WalkState : GroundedState
    {
        Vector3 current;
        Vector3 next;
        Vector3 hor;

        float hitWallCounter;

        public WalkState(string stateName, PlayerController player, StateMachine machine) : base(stateName, player, machine)
        {
        }

        protected override void Enter()
        {
            base.Enter();

            player.StateChange(stateName);

            hitWallCounter = 0f;
        }

        protected override State Transition()
        {
            if (hitWallCounter > 0.25f || player.InputDir.sqrMagnitude < 0.001f)
            {
                return player.Idle;
            }

            return base.Transition();
        }

        protected override void Update(float dt)
        {
            base.Update(dt);

            if (player.IsGoHitWall)
            {
                hitWallCounter += dt;
            }

            current = player.Velocity;
            next = current;
            next += player.InputDir * player.MovementParams.speedAddForce * dt;
            hor = new Vector3(next.x, 0f, next.z);
            hor = Vector3.ClampMagnitude(hor, player.RoleData.walkSpeed);
            next = new Vector3(hor.x, next.y, hor.z);
            player.Velocity = next;
        }
    }
}
