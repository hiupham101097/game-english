using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal sealed class CloudPlayer
    {
        internal static string Host => Application.productName == "English Adventure World Phase 1 QA"
            ? "http://127.0.0.1:18791" : "https://english-adventure-studio.hieupham101097.workers.dev";
        internal static CloudPlayer Current;
        internal static bool Guest;
        internal static bool Enabled => Application.platform == RuntimePlatform.WindowsPlayer &&
            Application.productName == "English Adventure World";
        [Serializable] internal class Entry { public string key, value; }
        [Serializable] internal class Snapshot
        {
            public int revision, active;
            public bool dirty;
            public Entry[] items = Array.Empty<Entry>();
        }
        [Serializable] private class Login { public string username, password, confirm; }
        [Serializable] private class Reply { public string username, message; }
        internal string User, Status;
        internal int Slot;
        internal readonly Dictionary<string,string> Values = new Dictionary<string,string>();
        internal Snapshot Local, Remote;
        private int revision, generation;
        private bool dirty, stopped, blocked;
        private Task sending;
        private string Cache => "CloudPlayer.v1." + User;
        private readonly HttpClient client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false })
            { Timeout = TimeSpan.FromSeconds(15), MaxResponseContentBufferSize = 4 * 1024 * 1024 };

        internal async Task<string> Connect(string name, string password, string confirm)
        {
            client.DefaultRequestHeaders.Add("Origin", Host);
            client.DefaultRequestHeaders.Add("X-Studio-Write", "1");
            var data = new Login { username = name, password = password, confirm = confirm };
            using var response = await client.PostAsync(Host + "/api/auth/" + (confirm == null ? "login" : "register"),
                Json(JsonUtility.ToJson(data)));
            var reply = JsonUtility.FromJson<Reply>(await response.Content.ReadAsStringAsync());
            if (!response.IsSuccessStatusCode)
            {
                client.Dispose();
                return reply.message ?? "Không thể đăng nhập.";
            }
            client.DefaultRequestHeaders.Add("Cookie", response.Headers.GetValues("Set-Cookie").First().Split(';')[0]);
            User = reply.username;
            Remote = JsonUtility.FromJson<Snapshot>(await client.GetStringAsync(Host + "/api/progress"));
            if (PlayerPrefs.HasKey(Cache)) Local = JsonUtility.FromJson<Snapshot>(PlayerPrefs.GetString(Cache));
            return null;
        }

        internal bool Conflict => Local != null && Local.dirty && Local.revision != Remote.revision;
        internal void Enter(bool useLocal)
        {
            var source = useLocal ? Local : Remote;
            Slot = source.active;
            foreach (var entry in source.items) Values[entry.key] = entry.value;
            revision = Remote.revision;
            Current = this;
            Status = "Đã đồng bộ";
            if (useLocal) Save();
            else CacheState();
            Local = Remote = null;
            StudioSync.Start(client);
        }

        private static StringContent Json(string body) => new StringContent(body, Encoding.UTF8, "application/json");
        private string CacheState()
        {
            var snapshot = new Snapshot { revision = revision, active = Slot, dirty = dirty,
                items = Values.Select(pair => new Entry {key=pair.Key,value=pair.Value}).ToArray() };
            string raw = JsonUtility.ToJson(snapshot);
            PlayerPrefs.SetString(Cache, raw);
            PlayerPrefs.Save();
            return raw;
        }
        internal void Save()
        {
            dirty = true;
            generation++;
            CacheState();
            Retry();
        }
        private float retryAt;
        internal void Retry()
        {
            if (dirty && !blocked && !stopped && (sending == null || sending.IsCompleted) && Time.realtimeSinceStartup >= retryAt)
                sending = Upload();
        }
        private async Task Upload()
        {
            while (dirty && !stopped)
            {
                int version = generation;
                Status = "Đang đồng bộ…";
                try
                {
                    using var response = await client.PutAsync(Host + "/api/progress", Json(CacheState()));
                    int code = (int)response.StatusCode;
                    if (code == 409 || code == 401 || code == 413 || code == 422)
                    {
                        blocked = true;
                        Status = code == 409 ? "Hai bản lưu khác nhau. Đăng nhập lại để chọn." :
                            code == 401 ? "Phiên đã hết. Hãy đăng nhập lại." : "Chưa tải được bản lưu lên máy chủ.";
                        return;
                    }
                    response.EnsureSuccessStatusCode();
                    revision++;
                    dirty = version != generation;
                    CacheState();
                    Status = "Đã đồng bộ";
                }
                catch (Exception)
                {
                    Status = "Đã lưu trên máy · Sẽ thử lại";
                    retryAt = Time.realtimeSinceStartup + 15;
                    return;
                }
            }
        }
        internal async Task Close()
        {
            stopped = true;
            if (sending != null) await sending;
            try { using var logout = await client.PostAsync(Host + "/api/auth/logout",Json("{}")); }
            catch (HttpRequestException) { }
            catch (TaskCanceledException) { }
            finally { client.Dispose(); if (Current == this) Current = null; }
        }
    }
}
