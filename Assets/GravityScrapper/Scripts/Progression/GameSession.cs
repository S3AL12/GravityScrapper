using UnityEngine;

namespace GravityScrapper
{
    public class GameSession : MonoBehaviour
    {
        public static GameSession Instance { get; private set; }
        public int ore;
        public int credits;
        public int bagCapacity = 30;
        public int magnetLevel = 1;
        public int thrusterLevel = 1;
        public int bagLevel = 1;
        public int FreeSpace => Mathf.Max(0, bagCapacity - ore);

        void Awake()
        {
            if (Instance && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void Collect(int amount)
        {
            int accepted = Mathf.Min(Mathf.Max(0, amount), FreeSpace);
            ore += accepted;
            credits += accepted * 5;
        }

        public bool UpgradeMagnet()
        {
            int cost = 100 * magnetLevel;
            if (credits < cost) return false;
            credits -= cost; magnetLevel++;
            var magnet = FindObjectOfType<OreMagnet>();
            if (magnet) { magnet.radius += 2f; magnet.pullForce += 8f; }
            return true;
        }

        public bool UpgradeThruster()
        {
            int cost = 120 * thrusterLevel;
            if (credits < cost) return false;
            credits -= cost; thrusterLevel++;
            var mech = FindObjectOfType<MechController>();
            if (mech) { mech.stability += 0.15f; mech.boostForce += 2f; }
            return true;
        }

        public bool UpgradeBag()
        {
            int cost = 90 * bagLevel;
            if (credits < cost) return false;
            credits -= cost; bagLevel++; bagCapacity += 20;
            return true;
        }
    }
}
