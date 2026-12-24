using UnityEngine;

namespace GravityScrapper
{
    [RequireComponent(typeof(SphereCollider))]
    public class GravityField : MonoBehaviour
    {
        public float radius = 28f;
        public float acceleration = 3.5f;
        public Vector3 gravityDirection = Vector3.down;
        public bool invertOnInterval;
        public float flipEverySeconds = 14f;
        float nextFlip;

        void Awake()
        {
            var c = GetComponent<SphereCollider>();
            c.isTrigger = true; c.radius = radius;
            nextFlip = Time.time + flipEverySeconds;
        }

        void Update()
        {
            if (invertOnInterval && Time.time >= nextFlip)
            {
                gravityDirection = -gravityDirection;
                nextFlip = Time.time + flipEverySeconds;
            }
        }

        void OnTriggerStay(Collider other)
        {
            var rb = other.attachedRigidbody;
            if (rb && !rb.isKinematic) rb.AddForce(gravityDirection.normalized * acceleration, ForceMode.Acceleration);
        }
    }
}
