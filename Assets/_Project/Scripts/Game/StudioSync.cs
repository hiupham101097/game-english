using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal static class StudioSync
    {
        private static string Root => CloudPlayer.Host + "/api/game/";

        internal static async void Start(HttpClient client)
        {
            try
            {
                string folder = Application.persistentDataPath;
                var stop = Application.exitCancellationToken;
                var results = await Task.WhenAll(Fetch(client, folder, false, stop), Fetch(client, folder, true, stop));
                Debug.Log("Studio sync: " + string.Join(", ", results));
            }
            catch (Exception e) { Debug.LogWarning("Studio sync: " + e.GetType().Name); }
        }

        private static async Task<string> Fetch(HttpClient client, string folder, bool quests, CancellationToken stop)
        {
            string kind = quests ? "guardians" : "learning";
            try
            {
                using var response = await client.GetAsync(Root + kind, stop);
                if (response.StatusCode == HttpStatusCode.NoContent) return kind + " unpublished";
                if (response.StatusCode != HttpStatusCode.OK) return kind + " status " + (int)response.StatusCode;
                string raw = await response.Content.ReadAsStringAsync();
                stop.ThrowIfCancellationRequested();
                if (!quests)
                {
                    var catalog = JsonUtility.FromJson<StudioLearningContent>(raw);
                    if (catalog?.schemaVersion != 1) return kind + " invalid";
                    await StudioActivity.CacheAudio(client,Root,folder,catalog.activities,stop);
                }
                string result = Apply(folder, quests, raw);
                if (quests && result == "updated") GuardianQuest.Reload();
                return kind + " " + result;
            }
            catch (Exception e) { return kind + " " + e.GetType().Name; }
        }

        internal static string Apply(string folder, bool quests, string raw)
        {
            if (string.IsNullOrWhiteSpace(raw) || Encoding.UTF8.GetByteCount(raw) > (quests ? 256 * 1024 : 4 * 1024 * 1024))
                return "invalid";
            try
            {
                if (quests)
                {
                    if (!GuardianQuest.ValidPublished(raw)) return "invalid";
                }
                else
                {
                    var data = JsonUtility.FromJson<StudioLearningContent>(raw);
                    if (data?.schemaVersion != 1 || data.questions == null || data.plans == null ||
                        data.activities?.Length > 100 || (data.activities != null && !data.activities.All(a => a != null && a.Valid)) ||
                        data.questions.Length > 250 || data.plans.Length > 250 ||
                        !data.questions.All(q => q != null && q.Valid && StudioLearningContent.Fits(q.title, 52)) ||
                        !data.plans.All(p => p != null && p.Valid && StudioLearningContent.Fits(p.title, 52))) return "invalid";
                }
            }
            catch (ArgumentException) { return "invalid"; }
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, quests ? "StudioGuardians.json" : "StudioLearning.json");
            if (File.Exists(path) && File.ReadAllText(path) == raw) return "unchanged";
            string temp = path + "." + Guid.NewGuid().ToString("N");
            try
            {
                File.WriteAllText(temp, raw);
                if (File.Exists(path)) File.Replace(temp, path, path + ".bak");
                else File.Move(temp, path);
                return "updated";
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }
    }
}
