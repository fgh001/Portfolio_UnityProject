using UnityEngine;
using Game.Player.Control;

namespace Game.Player.HSM
{
    #region Air

    public class FallState : AirState
    {
        Vector3 current;
        Vector3 next;
        Vector3 hor;

        public FallState(string stateName, PlayerController player, StateMachine machine) : base(stateName, player, machine)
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
            next += player.InputDir * player.MovementParams.speedAddForce * dt * player.AirMoveSpeedProportion;
            hor = new Vector3(next.x, 0f, next.z);
            hor = Vector3.ClampMagnitude(hor, player.RoleData.walkSpeed);
            next = new Vector3(hor.x, next.y, hor.z);
            player.Velocity = next;
        }
    }

    #endregion
}
