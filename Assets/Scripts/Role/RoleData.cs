using UnityEngine;

namespace Game
{
    [CreateAssetMenu(fileName = "RoleData", menuName = "Config/RoleData")]
    public class RoleData : ScriptableObject
    {
        [Header("Base")]
        public RoleType roleType = RoleType.None;
        public string roleName = "default";

        [Header("Speed")]
        public float walkSpeed = 6f;
        public float runSpeed = 10f;

        [Header("Force")]
        public float jumpForce = 6f;
    }
}
