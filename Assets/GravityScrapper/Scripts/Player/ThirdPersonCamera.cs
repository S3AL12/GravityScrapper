using UnityEngine;

namespace GravityScrapper
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 3.2f, -6.5f);
        public float sensitivity = 2.5f;
        public float followSmooth = 12f;
        float yaw;
        float pitch = 14f;
        Vector2 lookDelta;
        public void AddLook(Vector2 delta) => lookDelta += delta;

        void Start()
        {
            if (target) yaw = target.eulerAngles.y;
#if UNITY_EDITOR || UNITY_STANDALONE
            Cursor.lockState = CursorLockMode.Locked;
#endif
        }

        void LateUpdate()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            lookDelta += new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
#endif
            yaw += lookDelta.x * sensitivity;
            pitch = Mathf.Clamp(pitch - lookDelta.y * sensitivity, -12f, 55f);
            lookDelta = Vector2.zero;
            if (!target) return;
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 wanted = target.position + rotation * offset;
            transform.position = Vector3.Lerp(transform.position, wanted, Time.deltaTime * followSmooth);
            transform.rotation = Quaternion.LookRotation(target.position + Vector3.up * 1.2f - transform.position, Vector3.up);
        }
    }
}
