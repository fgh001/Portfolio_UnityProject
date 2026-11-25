using Game.HSM;
using System;
using UnityEngine;

namespace Game
{
    public class Player : MonoBehaviour
    {
        [Header("Role Info")]
        [SerializeField] private RoleType roleType;

        [Header("Movement")]
        [SerializeField] private MovementParams movementData;
        [SerializeField] private ClimbCheckParams climbCheckParams;

        [Header("Physic")]
        [SerializeField] private GroundCheckParams groundCheck;

        public RoleData RoleData { get; private set; }
        public Vector3 Velocity
        {
            get { return velocity; }
            set { velocity = value; }
        }
        public Vector3 InputDir => inpurDir;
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

        private float ccRadius => Character.radius;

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
            InputDirUpdate();
            _StateMachine.Update(dt);
            camController.Tick(transform, Time.deltaTime);
        }

        public void StateChange(string name)
        {
            OnStateChange?.Invoke(name);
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

        private ClimbType CheckOnceClimbType()
        {
            float fwdLen = ccRadius * climbCheckParams.fwdCheckLenProportion;
            if (fwdLen == 0f) return ClimbType.None;

            return ClimbType.JumpUp;
        }

        private void GetCapsule(out Vector3 start, out Vector3 end, out float radius)
        {
            Vector3 scale = transform.lossyScale;
            radius = Character.radius * Mathf.Max(scale.x, scale.z);

            float half = Mathf.Max(Character.height * 0.5f - radius, 0f);
            Vector3 worldCenter = transform.TransformPoint(Character.center);

            start = worldCenter + Vector3.up * half;
            end = worldCenter - Vector3.up * half;
        }

        private void GroundCheck()
        {
            IsGround = Physics.CheckSphere(groundCheck.start.position, groundCheck.radius, groundCheck.ground);
        }

        private void OnDrawGizmos()
        {
            if (groundCheck != null)
            {
                Gizmos.color = IsGround ? Color.red : Color.yellow;
                Gizmos.DrawSphere(groundCheck.start.position, groundCheck.radius);
            }
        }
    }
}
