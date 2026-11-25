using UnityEngine;

namespace Game
{
    [System.Serializable]
    public class CamData
    {
        [Header("Base")]
        public float sensitivity = 200f;
        public float springLength = 5f;
        public float fallowHighOff = 1f;
        public float posSmooth = 0.02f;
        public float lookSmooth = 0.02f;
        public float minAngle = -60f;
        public float maxAngle = 90f;

        [Header("Collision")]
        public LayerMask collision;
        public float colliderRadius = 0.2f;
    }

    public class CamController : MonoBehaviour
    {
        [SerializeField] private CamData camData;

        private Vector3SmoothDamp lookDamp;
        private Vector3SmoothDamp posDamp;

        private float yaw; // 左右
        private float pitch; // 上下

        private void Start()
        {
            posDamp = new Vector3SmoothDamp(transform.position);
            lookDamp = new Vector3SmoothDamp(Vector3.zero);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void Tick(Transform target, float dt)
        {
            float x = Input.GetAxis("Mouse X");
            float y = Input.GetAxis("Mouse Y");

            yaw += x * dt * camData.sensitivity;
            pitch -= y * dt * camData.sensitivity;

            pitch = Mathf.Clamp(pitch, camData.minAngle, camData.maxAngle);

            Vector3 start = target.position + Vector3.up * camData.fallowHighOff;
            Quaternion rotate = Quaternion.Euler(pitch, yaw, 0);

            Vector3 dir = rotate * Vector3.back;
            Vector3 pos = start + dir * camData.springLength;
            if (Physics.SphereCast(start, camData.colliderRadius, dir, out var hit, camData.springLength, camData.collision))
            {
                pos = hit.point + hit.normal * camData.colliderRadius;
            }

            posDamp.Tick(pos, camData.posSmooth, dt);
            lookDamp.Tick(start, camData.lookSmooth, dt );

            transform.position = posDamp.Current;
            transform.LookAt(lookDamp.Current);
        }
    }
}
