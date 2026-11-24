using UnityEngine;

namespace Game.HSM
{
    #region Air

    public class FallState : AirState
    {
        Vector3 current;
        Vector3 next;
        Vector3 hor;

        public FallState(string stateName, Player player, StateMachine machine) : base(stateName, player, machine)
        {
        }

        protected override void Enter()
        {
            base.Enter();

            player.StateChange(stateName);
        }

        protected override void Update(float dt)
        {
            base.Update(dt);

            current = player.Velocity;
            next = current;
            next += player.InputDir * player._MovementData.speedAddForce * dt * player.RoleData.airMoveSpeedProportion;
            hor = new Vector3(next.x, 0f, next.z);
            hor = Vector3.ClampMagnitude(hor, player.RoleData.walkSpeed);
            next = new Vector3(hor.x, next.y, hor.z);
            player.Velocity = next;
        }
    }

    #endregion
}
