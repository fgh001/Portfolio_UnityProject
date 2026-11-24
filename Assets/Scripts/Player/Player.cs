using Game.HSM;
using System;
using System.Collections;
using UnityEngine;

namespace Game
{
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
    public class FaceWallParams
    {
        public Transform start;
        public float length;
        public LayerMask layerMask;
    }

    [System.Serializable]
    public class ClimbUpParams
    {
        public Transform start;
        public float length = 1f;
        public LayerMask layer;
        public float duration = 0.5f;
    }

    public class Player : MonoBehaviour
    {
        [Header("Role Info")]
        [SerializeField] private RoleType roleType;

        [Header("Movement")]
        [SerializeField] private MovementParams movementData;

        [Header("Physic")]
        [SerializeField] private GroundCheckParams groundCheck;

        [Header("Wall")]
        [SerializeField] private FaceWallParams faceWallData;

        [Header("Climb")]
        [SerializeField] private ClimbUpParams climbUpParams;

        public RoleData RoleData { get; private set; }
        public Vector3 Velocity
        {
            get { return velocity; }
            set { velocity = value; }
        }
        public Vector3 InputDir => inpurDir;

        public ClimbUpParams _ClimbUpParams => climbUpParams;
        public MovementParams _MovementData => movementData;
        public CharacterController Character {  get; private set; }

        public bool CcInGround {  get; set; }
        public bool IsGround {  get; private set; }
        public bool IsHitWall {  get; private set; }
        public bool IsGoHitWall {  get; private set; }
        public bool IsGoForward {  get; private set; }
        public bool IsClimbUp {  get; private set; }
        public bool IsRayClimbUpTarget {  get; private set; }

        public StateMachine _StateMachine { get; private set; }
        public IdleState _IdleState { get; private set; }
        public WalkState _WalkState { get; private set; }
        public FallState _FallState { get; private set; }
        public JumpState _JumpState { get; private set; }
        public ClimbUpState _ClimbUpState { get; private set; }

        public event Action<string> OnStateChange;

        private Vector3 velocity;
        private Vector3 inpurDir;
        private Vector3 climbUpRayPoint;

        private CamController camController;
        private InputBuffer inputBuffer;


        private void Start()
        {
            inputBuffer = GetComponent<InputBuffer>();
            camController = Camera.main.GetComponent<CamController>();

            RoleData = GameManager.Instance.Config.GetRoleData(roleType);

            Character = GetComponent<CharacterController>();

            _StateMachine = new StateMachine();
            _IdleState = new IdleState("Idle", this, _StateMachine);
            _WalkState = new WalkState("Walk", this, _StateMachine);
            _JumpState = new JumpState("Jump", this, _StateMachine);
            _FallState = new FallState("Fall", this, _StateMachine);
            _ClimbUpState = new ClimbUpState("ClimbUp", this, _StateMachine);

            _StateMachine.InitState(_IdleState);
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            GroundCheck();
            IsHitWallRayCheck();
            InputDirUpdate();
            _StateMachine.Update(dt);
            camController.Tick(transform, Time.deltaTime);
        }

        public void StateChange(string name)
        {
            OnStateChange?.Invoke(name);
        }

        private void IsHitWallRayCheck()
        {
            IsHitWall =  Physics.Raycast(faceWallData.start.position, transform.forward, out var hit, faceWallData.length, faceWallData.layerMask);
            if (IsHitWall && inpurDir.sqrMagnitude > 0.001f)
            {
                float angle = Vector3.Angle(-hit.normal, transform.forward);
                IsGoHitWall = angle < 20f;
            }
            else
            {
                IsGoHitWall = false;
            }
        }

        private void InputDirUpdate()
        {
            Transform camTransform = camController.transform;
            inpurDir = inputBuffer.InputY * camTransform.forward + inputBuffer.InputX * camTransform.right;
            inpurDir.y = 0f;

            IsGoForwardCheck();
        }

        private void IsGoForwardCheck()
        {
            Vector3 fwd = transform.forward;
            Vector3 input = inpurDir;

            fwd.y = 0f;
            input.y = 0f;

            float dot = Vector3.Dot(fwd.normalized, input.normalized);
            IsGoForward = dot >= Mathf.Cos(20f * Mathf.Deg2Rad);
        }

        private void ClimbUpRayCheck()
        {
            Vector3 start = climbUpParams.start.position;
            LayerMask layer = climbUpParams.layer;
            if (Physics.CheckSphere(start, 0.05f, layer)) return;

            float length = climbUpParams.length;
            if (Physics.Raycast(start, Vector3.down, out var hit, length, layer))
            {
                climbUpRayPoint = hit.point + Vector3.up * 0.05f;
                IsRayClimbUpTarget = true;
            }
            else
            {
                IsRayClimbUpTarget = false;
            }
        }

        private void GroundCheck()
        {
            IsGround = Physics.CheckSphere(groundCheck.start.position, groundCheck.radius, groundCheck.ground);
        }

        private IEnumerator ClimbUp(Vector3 end)
        {
            if (IsClimbUp) yield break;
            IsClimbUp = true;
            Velocity = Vector3.zero;
            Character.enabled = false;

            Vector3 start = transform.position;
            Vector3 middle = new Vector3(start.x, end.y, start.z);

            float disStartToMid = (middle - start).sqrMagnitude;
            float disMidToEnd = (end - middle).sqrMagnitude;
            float duration = climbUpParams.duration;

            float speedStartToMid = disStartToMid / duration;
            float speedMidToEnd = disMidToEnd / duration;
        }

        private void OnDrawGizmos()
        {
            if (groundCheck != null)
            {
                Gizmos.color = IsGround ? Color.red : Color.yellow;
                Gizmos.DrawSphere(groundCheck.start.position, groundCheck.radius);
            }

            if(faceWallData != null)
            {
                Gizmos.color = IsHitWall ? Color.red : Color.yellow;
                Vector3 pos = faceWallData.start.position;
                Gizmos.DrawLine(pos, pos + transform.forward * faceWallData.length);
            }

            if(climbUpParams != null)
            {
                Gizmos.color = Color.green;
                Vector3 start = climbUpParams.start.position;
                Vector3 pos = climbUpParams.start.position + Vector3.down * climbUpParams.length;
                Gizmos.DrawLine(start, pos);
            }
        }
    }
}
