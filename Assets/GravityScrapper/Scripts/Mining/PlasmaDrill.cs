using UnityEngine;

namespace GravityScrapper
{
    public class PlasmaDrill : MonoBehaviour
    {
        public Camera aimCamera;
        public float range = 8f;
        public float cooldown = 0.35f;
        public LayerMask miningMask = ~0;
        float nextFire;

        void Update()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            if (Input.GetMouseButtonDown(0)) Fire();
#endif
        }

        public void Fire()
        {
            if (Time.time < nextFire || !aimCamera) return;
            nextFire = Time.time + cooldown;
            if (Physics.Raycast(aimCamera.transform.position, aimCamera.transform.forward, out RaycastHit hit, range, miningMask))
            {
                OreVein vein = hit.collider.GetComponentInParent<OreVein>();
                if (vein) vein.Mine(hit.point, aimCamera.transform.forward);
                else
                {
                    Rigidbody rb = hit.rigidbody;
                    if (rb) rb.AddForceAtPosition(aimCamera.transform.forward * 8f, hit.point, ForceMode.Impulse);
                }
            }
        }
    }
}
