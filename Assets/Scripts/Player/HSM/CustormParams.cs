using UnityEngine;

namespace Game.HSM
{
    public class CustormParams
    {

    }

    [System.Serializable]
    public class GroundCheckParams
    {
        public Transform start;
        public float radius = 0.25f;
        public LayerMask ground;
    }

    [System.Serializable]
    public class MovementParams
    {
        public float speedAddForce = 15f;
        public float speedReduceForce = 30f;
        public float rotateSpeed = 30f;
        public float airSpeedLower = 0.2f;
    }

    [System.Serializable]
    public class ClimbCheckParams
    {
        public float fwdCheckLenProportion = 0.5f;
        public float upCheckLenProportion = 1f;
    }
}
