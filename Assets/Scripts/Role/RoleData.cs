using UnityEngine;

namespace Game
{
    [CreateAssetMenu(fileName = "RoleData", menuName = "Config/RoleData")]
    public class RoleData : ScriptableObject
    {
        [Header("Base Info")]
        public RoleType roleType = RoleType.None;
        public string roleName = "default";
        public float roleHigh = 2f;

        [Header("Speed")]
        public float walkSpeed = 1f;
        public float airMoveSpeedProportion = 0.5f;

        [Header("Force")]
        public float jumpForce = 1f;
        public float sprintForce = 1f;
    }
}
