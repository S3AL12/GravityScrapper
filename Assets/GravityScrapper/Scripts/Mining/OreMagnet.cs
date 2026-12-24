using UnityEngine;

namespace GravityScrapper
{
    public class OreMagnet : MonoBehaviour
    {
        public float radius = 9f;
        public float pullForce = 24f;
        public float collectDistance = 1.5f;
        public Transform intake;
        public bool active;

        void Update()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            if (Input.GetKeyDown(KeyCode.E)) Toggle();
#endif
            if (!active) return;
            Collider[] hits = Physics.OverlapSphere(transform.position, radius);
            foreach (Collider hit in hits)
            {
                OreChunk ore = hit.GetComponentInParent<OreChunk>();
                if (!ore) continue;
                Rigidbody rb = ore.GetComponent<Rigidbody>();
                Vector3 destination = intake ? intake.position : transform.position;
                Vector3 delta = destination - ore.transform.position;
                if (delta.magnitude < collectDistance)
                {
                    if (GameSession.Instance) GameSession.Instance.Collect(ore.value);
                    Destroy(ore.gameObject);
                }
                else if (rb) rb.AddForce(delta.normalized * pullForce / Mathf.Max(1f, delta.magnitude * 0.25f), ForceMode.Acceleration);
            }
        }

        public void Toggle() => active = !active;
    }
}
