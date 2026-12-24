using UnityEngine;

namespace GravityScrapper
{
    [RequireComponent(typeof(Rigidbody))]
    public class MechController : MonoBehaviour
    {
        [Header("Movement")]
        public float acceleration = 17f;
        public float maxSpeed = 10f;
        public float airDrag = 0.35f;
        public float rotationSpeed = 7f;
        [Header("Jetpack")]
        public float boostForce = 19f;
        public float boostCooldown = 1.2f;
        public float stability = 1f;

        Rigidbody body;
        float nextBoost;
        Vector2 moveInput;
        bool boostRequested;
        public Rigidbody Body => body;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.useGravity = false;
            body.drag = airDrag;
            body.angularDrag = 3f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }

        public void SetMoveInput(Vector2 input) => moveInput = Vector2.ClampMagnitude(input, 1f);
        public void RequestBoost() => boostRequested = true;

        void Update()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (keyboard.sqrMagnitude > 0.01f) moveInput = Vector2.ClampMagnitude(keyboard, 1f);
            if (Input.GetKeyDown(KeyCode.Space)) RequestBoost();
#endif
        }

        void FixedUpdate()
        {
            Vector3 desired = transform.right * moveInput.x + transform.forward * moveInput.y;
            body.AddForce(desired * acceleration, ForceMode.Acceleration);
            Vector3 planar = new Vector3(body.velocity.x, 0f, body.velocity.z);
            if (planar.magnitude > maxSpeed)
            {
                Vector3 limited = planar.normalized * maxSpeed;
                body.velocity = new Vector3(limited.x, body.velocity.y, limited.z);
            }
            if (boostRequested && Time.time >= nextBoost)
            {
                body.AddForce((transform.forward * 0.35f + Vector3.up) * boostForce * Mathf.Clamp(stability, 0.5f, 1.8f), ForceMode.Impulse);
                nextBoost = Time.time + boostCooldown;
            }
            boostRequested = false;
            Quaternion upright = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
            body.MoveRotation(Quaternion.Slerp(body.rotation, upright, Time.fixedDeltaTime * rotationSpeed * stability));
        }
    }
}
