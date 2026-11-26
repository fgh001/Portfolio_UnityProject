using UnityEngine;
using Game.Player.Control;

namespace Game.Player.HSM
{
    public class RooState : State
    {
        CharacterController character;
        CollisionFlags flags;
        Vector3 realV;
        Vector3 currentV;
        Quaternion targetRot;

        public RooState(string stateName, PlayerController player, StateMachine machine) : base(stateName, player, machine)
        {
        }

        protected override void Enter()
        {
            base.Enter();

            character = player.Character;

            Debug.Log(stateName);
        }

        protected override State Transition()
        {
            if (player.InputBuffer.Consume("Jump") && !player.IsClimb && player.InputDir.sqrMagnitude > 0.001f)
            {
                ClimbType climbType = player.GetClimbType();
                switch (climbType)
                {
                    case ClimbType.None:
                        return player.Jump;

                    case ClimbType.ClimbUp1m:
                        return player.ClimbUp;

                    case ClimbType.ClimbOver:
                        return player.ClimbOver;

                    default:
                        return player.Jump;
                }
            }

            return base.Transition();
        }

        protected override void Update(float dt)
        {
            base.Update(dt);

            currentV = player.Velocity + WorldManager.Gravity * dt;
            flags = character.Move(player.Velocity * dt);
            player.CcInGround = (flags & CollisionFlags.Below) != 0;
            realV = character.velocity;
            if ((flags & CollisionFlags.Sides) != 0)
            {
                // 侧面被挡：以真实位移为准（= 自动变成"沿墙滑行"）
                currentV.x = realV.x;
                currentV.z = realV.z;
            }
            if (player.CcInGround && currentV.y < 0f)
            {
                currentV.y = -2f;                   // 贴地，不再累积负速度
            }
            if ((flags & CollisionFlags.Above) != 0 && currentV.y > 0f)
            {
                currentV.y = 0f;                    // 撞头，上升速度清零
            }

            player.Velocity = currentV;

            if (player.InputDir.sqrMagnitude > 0.0001f)          // 没输入时不能调用 LookRotation
            {
                targetRot = Quaternion.LookRotation(player.InputDir, Vector3.up);
                player.transform.rotation = Quaternion.Slerp(player.transform.rotation, targetRot, player.MovementParams.rotateSpeed * dt);
            }
        }
    }
}
