using UnityEngine;

namespace GravityScrapper
{
    public class MeteorShower : MonoBehaviour
    {
        public GameObject meteorPrefab;
        public Transform player;
        public float interval = 9f;
        public float warningTime = 2.5f;
        public int maxActive = 8;
        float next;
        readonly System.Collections.Generic.List<GameObject> active = new();

        void Start() { next = Time.time + interval; }

        void Update()
        {
            active.RemoveAll(x => !x);
            if (Time.time < next || active.Count >= maxActive || !player) return;
            next = Time.time + interval;
            Vector3 target = player.position + Random.insideUnitSphere * 5f;
            target.y = player.position.y;
            Vector3 spawn = target + new Vector3(Random.Range(-12f,12f), 22f, Random.Range(-12f,12f));
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = "Meteor impact warning";
            marker.transform.position = target + Vector3.down * 1.5f;
            marker.transform.localScale = new Vector3(2.2f,0.05f,2.2f);
            Destroy(marker, warningTime);
            Invoke(nameof(SpawnMeteor), warningTime);
        }

        void SpawnMeteor()
        {
            if (!player) return;
            Vector3 target = player.position + Random.insideUnitSphere * 5f;
            target.y = player.position.y;
            GameObject m = meteorPrefab ? Instantiate(meteorPrefab, target + Vector3.up * 22f, Random.rotation) : GameObject.CreatePrimitive(PrimitiveType.Sphere);
            if (!meteorPrefab) { m.transform.position = target + Vector3.up * 22f; m.transform.localScale = Vector3.one * 2.1f; }
            var rb = m.GetComponent<Rigidbody>() ?? m.AddComponent<Rigidbody>();
            rb.useGravity = false; rb.mass = 30f; rb.velocity = Vector3.down * 16f;
            active.Add(m);
            var impact = m.AddComponent<MeteorImpact>();
            impact.explosionRadius = 6f; impact.explosionForce = 22f;
            Destroy(m, 8f);
        }
    }

    public class MeteorImpact : MonoBehaviour
    {
        public float explosionRadius = 6f;
        public float explosionForce = 22f;
        bool hit;
        void OnCollisionEnter(Collision c)
        {
            if (hit) return; hit = true;
            foreach (var col in Physics.OverlapSphere(transform.position, explosionRadius))
                if (col.attachedRigidbody) col.attachedRigidbody.AddExplosionForce(explosionForce, transform.position, explosionRadius, 2f, ForceMode.Impulse);
            Destroy(gameObject, 0.2f);
        }
    }
}
