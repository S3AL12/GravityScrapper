using UnityEngine;

namespace GravityScrapper
{
    public static class SaveSystem
    {
        const string OreKey = "GS_Ore";
        const string CreditsKey = "GS_Credits";
        const string BagKey = "GS_Bag";
        public static void Save()
        {
            if (!GameSession.Instance) return;
            PlayerPrefs.SetInt(OreKey, GameSession.Instance.ore);
            PlayerPrefs.SetInt(CreditsKey, GameSession.Instance.credits);
            PlayerPrefs.SetInt(BagKey, GameSession.Instance.bagCapacity);
            PlayerPrefs.Save();
        }
        public static void Load()
        {
            if (!GameSession.Instance) return;
            GameSession.Instance.ore = PlayerPrefs.GetInt(OreKey,0);
            GameSession.Instance.credits = PlayerPrefs.GetInt(CreditsKey,0);
            GameSession.Instance.bagCapacity = PlayerPrefs.GetInt(BagKey,30);
        }
        public static void Reset()
        {
            PlayerPrefs.DeleteKey(OreKey); PlayerPrefs.DeleteKey(CreditsKey); PlayerPrefs.DeleteKey(BagKey);
        }
    }
}
