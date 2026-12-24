using UnityEngine;

namespace GravityScrapper
{
    public class ContractManager : MonoBehaviour
    {
        public string[] contractNames = { "Crystal Rush", "Meteor Salvage", "Deep Crater Survey" };
        public int[] targets = { 25, 12, 3 };
        public int activeContract;
        public int progress;
        public int reward = 250;
        public string CurrentName => contractNames[Mathf.Clamp(activeContract,0,contractNames.Length-1)];
        public int Target => targets[Mathf.Clamp(activeContract,0,targets.Length-1)];
        public void AddProgress(int amount)
        {
            progress += Mathf.Max(0,amount);
            if (progress >= Target)
            {
                if (GameSession.Instance) GameSession.Instance.credits += reward;
                activeContract = (activeContract + 1) % contractNames.Length;
                progress = 0;
            }
        }
    }
}
