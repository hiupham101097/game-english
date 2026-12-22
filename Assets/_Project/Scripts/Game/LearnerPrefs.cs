using System;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    // Slot zero keeps the original keys, including older save formats.
    internal static class LearnerPrefs
    {
        internal const int Count = 3;
        private const string ActiveKey = "EnglishAdventure.ActiveLearner.v1";
        internal static int Active
        {
            get
            {
                if (CloudPlayer.Current != null) return CloudPlayer.Current.Slot;
                int value = PlayerPrefs.GetInt(ActiveKey);
                return value >= 0 && value < Count ? value : 0;
            }
        }

        internal static void SwitchTo(int slot)
        {
            if (slot < 0 || slot >= Count) throw new ArgumentOutOfRangeException(nameof(slot));
            if (CloudPlayer.Current != null) { CloudPlayer.Current.Slot = slot; Save(); return; }
            PlayerPrefs.SetInt(ActiveKey, slot);
            PlayerPrefs.Save();
        }

        private static string Scoped(string key, int slot) => slot == 0 ? key : $"Learner{slot}.{key}";
        private static System.Collections.Generic.Dictionary<string,string> Data => CloudPlayer.Current?.Values;
        private static string Read(string k, string fallback) => Data == null ? PlayerPrefs.GetString(k, fallback) :
            Data.TryGetValue(k, out string value) ? value : fallback;
        internal static string ReadSlot(string key, int slot) => Read(Scoped(key, slot), "");
        internal static string GetString(string key, string fallback = "") => Read(Scoped(key, Active), fallback);
        internal static int GetInt(string key, int fallback = 0) => Data == null ? PlayerPrefs.GetInt(Scoped(key, Active), fallback) :
            int.TryParse(GetString(key), out int value) ? value : fallback;
        internal static bool HasKey(string key) => Data?.ContainsKey(Scoped(key, Active)) ?? PlayerPrefs.HasKey(Scoped(key, Active));
        internal static void SetInt(string key, int value)
        {
            if (Data == null) PlayerPrefs.SetInt(Scoped(key, Active), value);
            else SetString(key, value.ToString());
        }
        internal static void SetString(string key, string value)
        {
            if (Data == null) PlayerPrefs.SetString(Scoped(key, Active), value);
            else Data[Scoped(key, Active)] = value ?? "";
        }
        internal static void DeleteKey(string key)
        {
            if (Data == null) PlayerPrefs.DeleteKey(Scoped(key, Active));
            else Data.Remove(Scoped(key, Active));
        }
        internal static void Save()
        {
            if (CloudPlayer.Current == null) PlayerPrefs.Save();
            else CloudPlayer.Current.Save();
        }
    }
}
