using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    internal sealed class MicrophonePractice : MonoBehaviour
    {
        private const int SampleRate = 16000;
        private const int LimitSeconds = 60;
        private FoundationUi ui;
        private LocalSpeechReview review;
        private Text status;
        private Button start;
        private Button stop;
        private Button replay;
        private Button submit;
        private Action<SpokenResult> showResult;
        private string level;
        private string target;
        private string[] criteria;
        private bool readAloud;
        private bool transcriptOnly;
        private int soundPractice = -1;
        private AudioClip capture;
        private AudioClip preview;
        private byte[] wav;
        private float started;
        private int shownSeconds;
        private CancellationTokenSource cancellation;

        internal void Setup(FoundationUi ui, Text status, Button start, Button stop, Button replay, Button submit,
            string level, string target, bool readAloud, Action<SpokenResult> showResult, string[] criteria, bool transcriptOnly,
            int soundPractice = -1)
        {
            this.ui = ui;
            this.status = status;
            this.start = start;
            this.stop = stop;
            this.replay = replay;
            this.submit = submit;
            this.level = level;
            this.target = target;
            this.criteria = criteria;
            this.readAloud = readAloud;
            this.transcriptOnly = transcriptOnly;
            this.soundPractice = soundPractice;
            this.showResult = showResult;
            review = new LocalSpeechReview();
            start.onClick.AddListener(Begin);
            stop.onClick.AddListener(Finish);
            replay.onClick.AddListener(() => ui.PlayPracticeAudio(preview));
            submit.onClick.AddListener(Check);
            SetButtons(recording: false, ready: false);
        }

        private void Begin()
        {
            if (soundPractice < 0 && !review.Available(readAloud || transcriptOnly))
            {
                status.text = "Bộ kiểm tra trên máy chưa sẵn sàng. Mở game từ thư mục bản tổng.";
                return;
            }
            if (Microphone.devices.Length == 0)
            {
                UpdateStatus("Game chưa thấy micro. Kiểm tra thiết bị và quyền micro trong Windows.");
                return;
            }
            ClearPreview();
            try
            {
                capture = Microphone.Start(null, false, LimitSeconds + 2, SampleRate);
            }
            catch (Exception error) when (error is UnityException || error is ArgumentException)
            {
                capture = null;
            }
            if (capture == null)
            {
                ReleaseCapture();
                SetButtons(recording: false, ready: false);
                UpdateStatus("Không bật được micro. Kiểm tra thiết bị và thử lại.");
                return;
            }

            started = Time.unscaledTime;
            shownSeconds = 0;
            UpdateStatus("Đang thu âm · 0 giây");
            SetButtons(recording: true, ready: false);
            stop.Select();
        }

        private void Update()
        {
            if (capture == null) return;
            int seconds = Mathf.FloorToInt(Time.unscaledTime - started);
            if (seconds >= LimitSeconds)
            {
                Finish();
                return;
            }
            if (seconds >= 3 && Microphone.GetPosition(null) <= 0)
            {
                ReleaseCapture();
                SetButtons(recording: false, ready: false);
                UpdateStatus("Micro chưa thu được tín hiệu. Kiểm tra thiết bị hoặc quyền micro.");
                start.Select();
                return;
            }
            if (shownSeconds == seconds) return;
            shownSeconds = seconds;
            UpdateStatus($"Đang thu âm · {seconds} giây");
        }

        private void Finish()
        {
            if (capture == null) return;
            int count = Mathf.Min(Microphone.GetPosition(null), capture.samples);
            int rate = capture.frequency;
            int channels = capture.channels;
            float[] input = count >= rate / 2 ? new float[count * channels] : null;
            bool copied = input != null && capture.GetData(input, 0);
            ReleaseCapture();
            if (!copied)
            {
                UpdateStatus("Bản ghi quá ngắn. Hãy nói một câu rồi chọn dừng thu.");
                SetButtons(recording: false, ready: false);
                start.Select();
                return;
            }

            float[] mono = Resample(input, rate, channels);
            if (!EnoughSignal(mono))
            {
                UpdateStatus("Bản ghi quá nhỏ. Nói gần micro hơn rồi thu lại.");
                SetButtons(recording: false, ready: false);
                start.Select();
                return;
            }
            preview = AudioClip.Create("Bản ghi của bạn", mono.Length, 1, SampleRate, false);
            preview.SetData(mono, 0);
            wav = ToWave(mono);
            UpdateStatus("Bản ghi sẵn sàng. Bạn có thể nghe lại hoặc kiểm tra.");
            SetButtons(recording: false, ready: true);
            submit.Select();
        }

        private void Check()
        {
            if (wav == null || cancellation != null) return;
            ui.StopPracticeAudio();
            if (soundPractice >= 0)
            {
                showResult(new SpokenResult("Luyện âm", SpeechAcoustics.Practice(wav,soundPractice), ""));
                return;
            }
            start.gameObject.SetActive(false);
            replay.gameObject.SetActive(false);
            submit.gameObject.SetActive(false);
            UpdateStatus(transcriptOnly ? "Đang nhận dạng lời nói…" : "Đang nhận dạng và đối chiếu…");
            cancellation = new CancellationTokenSource();
            StartCoroutine(AwaitReview(transcriptOnly ? review.Transcribe(wav, cancellation.Token) : criteria == null
                ? review.Check(wav, level, target, readAloud, cancellation.Token)
                : review.CheckWithRubric(wav, level, target, criteria, cancellation.Token)));
        }

        private IEnumerator AwaitReview(Task<SpokenResult> result)
        {
            while (!result.IsCompleted) yield return null;
            cancellation.Dispose();
            cancellation = null;
            if (result.Status == TaskStatus.RanToCompletion)
            {
                showResult(result.Result);
                yield break;
            }
            if (result.Exception != null)
                Debug.LogWarning("Local speech review did not complete: " + result.Exception.GetBaseException().GetType().Name);
            UpdateStatus("Chưa kiểm tra được bản ghi. Bạn có thể thử lại.");
            SetButtons(recording: false, ready: wav != null);
            submit.Select();
        }

        private void SetButtons(bool recording, bool ready)
        {
            start.gameObject.SetActive(!recording);
            start.GetComponentInChildren<Text>().text = ready ? "Thu lại" : "Bắt đầu thu";
            stop.gameObject.SetActive(recording);
            replay.gameObject.SetActive(ready);
            submit.gameObject.SetActive(ready);
        }

        private void UpdateStatus(string message) => status.text = message;

        private void OnDisable()
        {
            if (cancellation != null)
            {
                cancellation.Cancel();
                cancellation.Dispose();
                cancellation = null;
            }
            ReleaseCapture();
            ClearPreview();
        }

        private void ReleaseCapture()
        {
            if (capture == null) return;
            Microphone.End(null);
            Destroy(capture);
            capture = null;
        }

        private void ClearPreview()
        {
            if (preview != null)
            {
                if (ui != null) ui.StopPracticeAudio();
                Destroy(preview);
            }
            preview = null;
            wav = null;
        }

        internal static float[] Resample(float[] input, int originalRate, int channels)
        {
            int frames = input.Length / channels;
            var output = new float[(int)((long)frames * SampleRate / originalRate)];
            for (int i = 0; i < output.Length; ++i)
            {
                int from = (int)((long)i * originalRate / SampleRate);
                int to = Math.Min(frames, Math.Max(from + 1, (int)((long)(i + 1) * originalRate / SampleRate)));
                float sum = 0;
                for (int sample = from * channels; sample < to * channels; ++sample) sum += input[sample];
                output[i] = sum / ((to - from) * channels);
            }
            return output;
        }

        internal static bool EnoughSignal(float[] samples)
        {
            if (samples.Length < SampleRate / 2) return false;
            const int window = SampleRate / 40;
            int voiced = 0;
            for (int start = 0; start + window <= samples.Length; start += window)
            {
                float power = 0;
                for (int i = start; i < start + window; ++i) power += samples[i] * samples[i];
                if (power / window >= .000016f && ++voiced >= 5) return true;
            }
            return false;
        }

        internal static byte[] ToWave(float[] samples)
        {
            using var stream = new MemoryStream(44 + samples.Length * 2);
            using var writer = new BinaryWriter(stream, Encoding.ASCII, leaveOpen: true);
            writer.Write(Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + samples.Length * 2);
            writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(SampleRate);
            writer.Write(SampleRate * 2);
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write(Encoding.ASCII.GetBytes("data"));
            writer.Write(samples.Length * 2);
            foreach (float sample in samples)
                writer.Write((short)Mathf.RoundToInt(Mathf.Clamp(sample, -1f, 1f) * short.MaxValue));
            return stream.ToArray();
        }
    }
}
