using UnityEngine;

namespace GravityScrapper
{
    public class OreVein : MonoBehaviour
    {
        public int oreValue = 3;
        public int chunksToSpawn = 5;
        public float blastForce = 7f;
        public GameObject chunkPrefab;
        public bool depleted;

        public void Mine(Vector3 hitPoint, Vector3 direction)
        {
            if (depleted) return;
            depleted = true;
            int count = Mathf.Max(1, chunksToSpawn);
            for (int i = 0; i < count; i++)
            {
                GameObject chunk = chunkPrefab
                    ? Instantiate(chunkPrefab, transform.position + Random.insideUnitSphere * 0.45f, Random.rotation)
                    : GameObject.CreatePrimitive(PrimitiveType.Sphere);

                if (!chunkPrefab)
                {
                    chunk.transform.position = transform.position + Random.insideUnitSphere * 0.45f;
                    chunk.transform.localScale = Vector3.one * Random.Range(0.25f, 0.48f);
                    var renderer = chunk.GetComponent<Renderer>();
                    renderer.material = new Material(Shader.Find("Standard"));
                    renderer.material.color = new Color(0.2f, 0.9f, 1f);
                    chunk.AddComponent<OreChunk>();
                    var collider = chunk.GetComponent<Collider>();
                    collider.material = new PhysicMaterial { bounciness = 0.35f, dynamicFriction = 0.25f, staticFriction = 0.25f };
                }

                Rigidbody rb = chunk.GetComponent<Rigidbody>();
                if (!rb) rb = chunk.AddComponent<Rigidbody>();
                rb.mass = Random.Range(0.4f, 1.5f);
                rb.useGravity = false;
                rb.AddExplosionForce(blastForce, hitPoint - direction * 0.5f, 3f, 1.5f, ForceMode.Impulse);
                rb.AddTorque(Random.insideUnitSphere * 5f, ForceMode.Impulse);
                OreChunk ore = chunk.GetComponent<OreChunk>();
                if (!ore) ore = chunk.AddComponent<OreChunk>();
                ore.value = Mathf.Max(1, oreValue / count);
            }
            gameObject.SetActive(false);
        }
    }
}
