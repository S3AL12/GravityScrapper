using UnityEngine;

namespace GravityScrapper
{
    [RequireComponent(typeof(Rigidbody))]
    public class OreChunk : MonoBehaviour
    {
        public int value = 1;
        public float lifetime = 35f;
        Rigidbody rb;

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.useGravity = false;
            rb.drag = 0.08f;
            rb.angularDrag = 0.08f;
        }

        void Update()
        {
            if (lifetime > 0f && (lifetime -= Time.deltaTime) <= 0f) Destroy(gameObject);
        }
    }
}
