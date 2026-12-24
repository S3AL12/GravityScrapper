using UnityEngine;

namespace GravityScrapper
{
    [RequireComponent(typeof(Rigidbody))]
    public class DroneRaider : MonoBehaviour
    {
        public Transform target;
        public float noticeRange = 22f;
        public float speed = 4.5f;
        public float ramCooldown = 2f;
        float nextRam;
        Rigidbody body;
        void Awake() { body = GetComponent<Rigidbody>(); body.useGravity = false; }
        void FixedUpdate()
        {
            if (!target) return;
            Vector3 delta = target.position - transform.position;
            if (delta.magnitude > noticeRange) return;
            Vector3 dir = delta.normalized;
            body.AddForce(dir * speed, ForceMode.Acceleration);
            if (delta.magnitude < 2.5f && Time.time >= nextRam)
            {
                nextRam = Time.time + ramCooldown;
                var playerBody = target.GetComponent<Rigidbody>();
                if (playerBody) playerBody.AddForce(dir * 10f + Vector3.up * 3f, ForceMode.Impulse);
            }
            if (dir.sqrMagnitude > 0.01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.fixedDeltaTime * 4f);
        }
    }
}
