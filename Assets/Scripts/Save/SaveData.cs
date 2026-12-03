using UnityEngine;

namespace ArrowPlus.Save
{
    /// <summary>Progress and settings stored on the phone only (no account, no internet).</summary>
    public static class SaveData
    {
        const string KUnlocked = "ap_unlocked", KHints = "ap_hints", KWands = "ap_wands", KSound = "ap_sound", KHaptics = "ap_haptics";
        public static int Unlocked { get => Mathf.Clamp(PlayerPrefs.GetInt(KUnlocked, 1), 1, 1000); set => PlayerPrefs.SetInt(KUnlocked, Mathf.Clamp(value, 1, 1000)); }
        public static int Hints { get => PlayerPrefs.GetInt(KHints, 3); set => PlayerPrefs.SetInt(KHints, Mathf.Max(0, value)); }
        public static int Wands { get => PlayerPrefs.GetInt(KWands, 1); set => PlayerPrefs.SetInt(KWands, Mathf.Max(0, value)); }
        public static bool Sound { get => PlayerPrefs.GetInt(KSound, 1) == 1; set => PlayerPrefs.SetInt(KSound, value ? 1 : 0); }
        public static bool Haptics { get => PlayerPrefs.GetInt(KHaptics, 1) == 1; set => PlayerPrefs.SetInt(KHaptics, value ? 1 : 0); }

        /// <summary>Call on a win. Opens the next level; chest every 10 levels gives +1 hint; every 25 gives a wand.</summary>
        public static void OnLevelWon(int level)
        {
            if (level >= Unlocked) Unlocked = level + 1;
            if (level % 10 == 0) Hints++;
            if (level % 25 == 0) Wands++;
            PlayerPrefs.Save();
        }
    }
}
