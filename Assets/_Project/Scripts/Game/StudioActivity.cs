using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    [Serializable]
    internal sealed class StudioActivity : StudioLearningEntry
    {
        public string id, skill, prompt, audio, transcript, answer, explanation, model;
        public string[] options, criteria;
        public int min, max;
        internal bool Listening => skill == "Listening";
        internal bool Valid
        {
            get
            {
                if (!Guid.TryParseExact(id,"D",out _) || !StudioLearningContent.Fits(title,52) ||
                    !StudioLearningContent.Fits(prompt,Listening ? 80 : 160)) return false;
                if (Listening) return Guid.TryParseExact(audio,"D",out _) && StudioLearningContent.Fits(transcript,320) &&
                    StudioLearningContent.Fits(explanation,220) && options?.Length == 3 && options.Contains(answer) &&
                    options.All(x => StudioLearningContent.Fits(x,60)) && options.Distinct(StringComparer.OrdinalIgnoreCase).Count()==3;
                return (skill == "Speaking" || (skill == "Writing" && min >= 1 && min <= max && max <= 180)) &&
                    StudioLearningContent.Fits(model,1200) && criteria?.Length >= 2 && criteria.Length <= 5 &&
                    criteria.All(x => StudioLearningContent.Fits(x,100)) && criteria.Distinct(StringComparer.OrdinalIgnoreCase).Count()==criteria.Length;
            }
        }

        private static string ClipPath(string folder,string key) => Path.Combine(folder,"studio-"+key+".pcm");
        internal static async Task CacheAudio(HttpClient client,string root,string folder,StudioActivity[] items,CancellationToken stop)
        {
            if (items == null) return;
            if (items.Length > 100 || items.Any(a=>a == null || !a.Valid)) throw new InvalidDataException();
            foreach (string key in items.Where(a=>a.Listening).Select(a=>a.audio).Distinct())
            {
                string path = ClipPath(folder,key);
                if (File.Exists(path) && ValidLength(new FileInfo(path).Length)) continue;
                using var response = await client.GetAsync(root+"audio/"+key,stop);
                response.EnsureSuccessStatusCode();
                byte[] bytes = await response.Content.ReadAsByteArrayAsync();
                if (!ValidLength(bytes.Length) || response.Content.Headers.ContentType?.MediaType != "application/octet-stream")
                    throw new InvalidDataException();
                string temp = path+"."+Guid.NewGuid().ToString("N");
                try
                {
                    File.WriteAllBytes(temp,bytes);
                    if (File.Exists(path)) File.Replace(temp,path,null);
                    else File.Move(temp,path);
                }
                finally { if (File.Exists(temp)) File.Delete(temp); }
            }
        }

        private static bool ValidLength(long length) => length>=16000 && length<=1440000 && length%2==0;
        internal static AudioClip LoadClip(string key)
        {
            if (!Guid.TryParseExact(key,"D",out _)) return null;
            try
            {
                string path = ClipPath(Application.persistentDataPath,key);
                if (!File.Exists(path) || !ValidLength(new FileInfo(path).Length)) return null;
                byte[] bytes=File.ReadAllBytes(path);
                float[] samples=new float[bytes.Length/2];
                for (int i=0;i<samples.Length;i++) samples[i]=BitConverter.ToInt16(bytes,i*2)/32768f;
                AudioClip clip=AudioClip.Create("Studio-"+key,samples.Length,1,16000,false);
                clip.SetData(samples,0);
                return clip;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { return null; }
        }
    }
}
