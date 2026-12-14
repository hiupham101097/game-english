using System.Diagnostics;

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;
#endif

namespace EnglishAdventure.Diagnostics
{
    internal enum PlaytestEvent
    {
        BootstrapOpened,
        MenuOpened,
        VillageOpened,
        MovementInputStarted,
        MiraInRange,
        MiraInteracted,
        LearningOpened
    }

    internal static class PlaytestTrace
    {
        [Conditional("UNITY_EDITOR")]
        public static void Mark(PlaytestEvent action)
        {
#if UNITY_EDITOR
            if (trace == null)
                return;

            if (trace.events.Count < MaxEvents)
                trace.events.Add(new Entry { action = action.ToString(), elapsedMs = clock.ElapsedMilliseconds });
            else
                trace.truncated = true;
#endif
        }

#if UNITY_EDITOR
        private const int MaxEvents = 200;
        private const string ArmKey = "EnglishAdventure.RecordNextPlaytest";
        private const string MenuPath = "Tools/English Adventure/Record Next Playtest";
        private static readonly Stopwatch clock = new Stopwatch();
        private static Trace trace;

        [Serializable]
        private sealed class Trace
        {
            public int schemaVersion = 1;
            public long durationMs;
            public bool truncated;
            public List<Entry> events = new List<Entry>();
        }

        [Serializable]
        private struct Entry
        {
            public string action;
            public long elapsedMs;
        }

        [MenuItem(MenuPath)]
        private static void ToggleRecording() => SessionState.SetBool(ArmKey, !SessionState.GetBool(ArmKey, false));

        [MenuItem(MenuPath, true)]
        private static bool ValidateToggle()
        {
            Menu.SetChecked(MenuPath, SessionState.GetBool(ArmKey, false));
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }

        [InitializeOnLoadMethod]
        private static void Subscribe()
        {
            EditorApplication.playModeStateChanged -= SaveOnExit;
            EditorApplication.playModeStateChanged += SaveOnExit;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void StartIfArmed()
        {
            trace = null;
            clock.Reset();
            if (!SessionState.GetBool(ArmKey, false))
                return;

            SessionState.EraseBool(ArmKey);
            trace = new Trace();
            clock.Start();
            Debug.Log("Recording the current English Adventure playtest.");
        }

        private static void SaveOnExit(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingPlayMode || trace == null)
                return;

            Trace completed = trace;
            trace = null;
            clock.Stop();
            completed.durationMs = clock.ElapsedMilliseconds;

            try
            {
                string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", ".playtest"));
                Directory.CreateDirectory(folder);
                string name = "session-" + Guid.NewGuid().ToString("N") + ".json";
                string file = Path.Combine(folder, name);
                File.WriteAllText(file, JsonUtility.ToJson(completed, true));
                Debug.Log("Playtest trace saved to " + file);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                Debug.LogError("Could not save the playtest trace. " + error.Message);
            }
        }
#endif
    }
}
