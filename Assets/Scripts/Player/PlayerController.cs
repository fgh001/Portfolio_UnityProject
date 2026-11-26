using Game.Player.HSM;
using System;
using UnityEngine;

namespace Game.Player.Control
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Role Info")]
        [SerializeField] private RoleType _roleType;

        [Header("Proportion")]
        [SerializeField] private float _airMoveSpeedProportion = 0.2f;

        [Header("Movement")]
        [SerializeField] private MovementParams _movement;
        [SerializeField] private ClimbCheckParams _climbCheck;

        [Header("Physic")]
        [SerializeField] private GroundCheckParams _groundCheck;

        public float AirMoveSpeedProportion => _airMoveSpeedProportion;
        public Vector3 InputDir => _inpurDir;
        public InputBuffer InputBuffer => _inputBuffer;
        public MovementParams MovementParams => _movement;

        public RoleData RoleData { get; private set; }
        public CharacterController Character {  get; private set; }

        public Vector3 Velocity
        {
            get { return _velocity; }
            set { _velocity = value; }
        }

        public bool CcInGround {  get; set; }
        public bool IsGround {  get; private set; }
        public bool IsHitWall {  get; private set; }
        public bool IsGoHitWall {  get; private set; }
        public bool IsGoForward {  get; private set; }
        public bool IsClimb {  get; private set; }

        public StateMachine Machine { get; private set; }
        public IdleState Idle { get; private set; }
        public WalkState Walk { get; private set; }
        public FallState Fall { get; private set; }
        public JumpState Jump { get; private set; }
        public ClimbUpState ClimbUp { get; private set; }
        public ClimbOverState ClimbOver { get; private set; }

        public event Action<string> OnStateChange;

        // 世界半径（CC胶囊底面半径）
        private float _ccWorldRadius => Character.radius * Mathf.Max(Character.transform.lossyScale.x, Character.transform.lossyScale.z);
        // 世界总高度（包含上下半球）
        private float _ccWorldHeight => Character.height * Character.transform.lossyScale.y;

        private Vector3 _velocity;
        private Vector3 _inpurDir;

        private CamController _camController;
        private InputBuffer _inputBuffer;

        private void Start()
        {
            _inputBuffer = GetComponent<InputBuffer>();
            _camController = Camera.main.GetComponent<CamController>();

            RoleData = GameManager.Instance.Config.GetRoleData(_roleType);

            Character = GetComponent<CharacterController>();

            Machine = new StateMachine();
            Idle = new IdleState("Idle", this, Machine);
            Walk = new WalkState("Walk", this, Machine);
            Jump = new JumpState("Jump", this, Machine);
            Fall = new FallState("Fall", this, Machine);
            ClimbUp = new ClimbUpState("ClimbUp", this, Machine);
            ClimbOver = new ClimbOverState("ClimbOver", this, Machine);

            Machine.InitState(Idle);
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            GroundCheck();
            InputDirUpdate();
            Machine.Update(dt);
            _camController.Tick(transform, Time.deltaTime);
        }

        public void StateChange(string name)
        {
            OnStateChange?.Invoke(name);
        }

        public ClimbType GetClimbType()
        {
            float fwdLen = _ccWorldRadius * _climbCheck.fwdCheckLenProportion;
            if (fwdLen <= 0f) return ClimbType.None;

            GetCapsule(out Vector3 capsuleTop, out Vector3 capsuleBottom, out float radius);

            // 1、前方胶囊扫描：没命中可翻越块就直接退出
            if (!Physics.CapsuleCast(capsuleBottom, capsuleTop, radius, transform.forward, out RaycastHit hitInfo, fwdLen, _climbCheck.climbLayer))
                return ClimbType.None;

            // 2、取缘：命中块上最近的边沿点为前缘，平行对边上取后缘
            LedgeMarker marker = hitInfo.collider.GetComponentInParent<LedgeMarker>();
            if (marker == null || !marker.TryGetLedge(hitInfo.point, fwdLen + _ccWorldRadius, _ccWorldRadius * 0.5f, out LedgeMarker.Ledge ledge))
                return ClimbType.None;

            // 3、高度：前缘高于脚底，且不能超过向上检测范围
            float height = ledge.front.y - transform.position.y;
            if (height <= 0f || height > _ccWorldHeight * _climbCheck.upCheckLenProportion)
                return ClimbType.None;

            // 4、高度不到半身 → 矮障碍，直接翻越
            if (height <= _ccWorldHeight * 0.5f) return ClimbType.ClimbOver;

            // 5、高台：厚度放得下一整个胶囊，且站上台面后胶囊不被挡，才算能攀爬
            bool canStand = false;
            if (ledge.hasBack)
            {
                Vector3 inward = ledge.back - ledge.front;
                inward.y = 0f;
                if (inward.magnitude >= radius * 2f)
                {
                    Vector3 stand = ledge.front + inward * 0.5f;
                    float feetY = ledge.front.y + 0.02f;   // 抬高一点，避开台面自身
                    canStand = !Physics.CheckCapsule(
                        new Vector3(stand.x, feetY + radius, stand.z),
                        new Vector3(stand.x, feetY + _ccWorldHeight - radius, stand.z),
                        radius, _climbCheck.climbLayer);
                }
            }
            return canStand ? ClimbType.ClimbUp1m : ClimbType.None;
        }

        private void InputDirUpdate()
        {
            Transform camTransform = _camController.transform;
            _inpurDir = _inputBuffer.InputY * camTransform.forward + _inputBuffer.InputX * camTransform.right;
            _inpurDir.y = 0f;

            IsGoForwardCheck();
        }

        private void IsGoForwardCheck()
        {
            Vector3 fwd = transform.forward;
            Vector3 input = _inpurDir;

            fwd.y = 0f;
            input.y = 0f;

            float dot = Vector3.Dot(fwd.normalized, input.normalized);
            IsGoForward = dot >= Mathf.Cos(20f * Mathf.Deg2Rad);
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
            IsGround = Physics.CheckSphere(_groundCheck.start.position, _groundCheck.radius, _groundCheck.ground);
        }

        private void OnDrawGizmos()
        {
            if (_groundCheck != null)
            {
                Gizmos.color = IsGround ? Color.red : Color.yellow;
                Gizmos.DrawSphere(_groundCheck.start.position, _groundCheck.radius);
            }
        }
    }
}
