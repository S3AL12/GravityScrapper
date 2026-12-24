using UnityEngine;

namespace GravityScrapper
{
    public class GameDirector : MonoBehaviour
    {
        public Transform player;
        public bool spawnRaiders = true;
        public int raiderCount = 4;
        public float worldRadius = 24f;

        void Start()
        {
            if (!player)
            {
                var mech = FindObjectOfType<MechController>();
                if (mech) player = mech.transform;
            }
            var gravity = new GameObject("Local Low Gravity Field");
            gravity.transform.position = Vector3.zero;
            gravity.AddComponent<GravityField>();
            var meteor = new GameObject("Meteor Shower Director").AddComponent<MeteorShower>();
            meteor.player = player;
            if (spawnRaiders && player)
            {
                for (int i = 0; i < raiderCount; i++)
                {
                    var drone = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    drone.name = "Scrap Raider Drone";
                    drone.transform.position = player.position + Random.onUnitSphere * worldRadius;
                    drone.transform.localScale = Vector3.one * 1.1f;
                    var rb = drone.AddComponent<Rigidbody>(); rb.mass = 2f;
                    var raider = drone.AddComponent<DroneRaider>(); raider.target = player;
                }
            }
        }
    }
}
