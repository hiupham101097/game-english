using System;
using System.Collections.Generic;
using System.Linq;

namespace EnglishAdventure.Presentation
{
    // The microphone emits 16 kHz mono PCM16 with a 44-byte header.
    // These cues are for practice only. None changes the lesson verdict.
    internal static class SpeechAcoustics
    {
        internal static string Direction(int value) => value > 0 ? "lên giọng" :
            value < 0 ? "xuống giọng" : "chưa rõ hướng cao độ";

        internal static string FinalSound(int value) => value > 0
            ? "Có tiếng xát ở cuối, phù hợp với âm /s/."
            : "Chưa nhận rõ /s/. Đưa đầu lưỡi gần lợi trên, để hơi thoát nhẹ qua kẽ răng. Tránh thêm nguyên âm sau /s/.";

        internal static string Coach(byte[] wav, string target)
        {
            var pauses=new List<int>();
            var cues=Analyze(wav,false,pauses);
            string note=cues[0]==0 ? "" : "Cuối câu · " + Direction(cues[0]) + ".";
            int shown=0;
            for(int i=0;i<pauses.Count && shown<2;i+=2)
            {
                if(pauses[i+1]==0) continue;
                note+="\nTrước chỗ ngắt ở "+(pauses[i]/1000.0).ToString("0.0")+" giây · "+Direction(pauses[i+1])+".";
                shown++;
            }
            string last=(target ?? "").TrimEnd(' ','.',',','!','?').Split(' ').Last().ToLowerInvariant();
            if(new[]{"bus","place","face","rice","class","this","police","price","yes","lips","books","thanks","six"}.Contains(last))
                note+="\n“"+last+"” · "+FinalSound(cues[2]);
            return note.Trim();
        }

        internal static readonly (string Model,string Hint,int Cue,int Goal)[] Exercises =
        {
            ("This is my place.", "Giữ nhẹ âm /s/ cuối từ place.",2,1),
            ("I missed the bus.", "Đọc liền cả câu và giữ âm /s/ ở cuối bus.",2,1),
            ("RE-cord", "Danh từ · bản ghi. Chỉ đọc từ record, nhấn âm tiết đầu.",1,1),
            ("re-CORD", "Động từ · ghi âm. Chỉ đọc từ record, nhấn âm tiết sau.",1,2),
            ("PRE-sent", "Danh từ · món quà. Chỉ đọc từ present, nhấn âm tiết đầu.",1,1),
            ("pre-SENT", "Động từ · trình bày. Chỉ đọc từ present, nhấn âm tiết sau.",1,2),
            ("You are ready?", "Hỏi để xác nhận. Thử lên giọng ở cuối câu.",0,1),
            ("You are ready.", "Khẳng định. Thử xuống giọng ở cuối câu.",0,-1),
        };

        internal static string Practice(byte[] wav, int index)
        {
            var exercise=Exercises[index];
            int value=Measure(wav,exercise.Cue==1)[exercise.Cue];
            string heard=exercise.Cue==2 ? FinalSound(value) :
                value==0 ? "Chưa tách được tín hiệu rõ. Thử lại ở nơi yên tĩnh." :
                exercise.Cue==0 ? "Cuối câu có xu hướng " + Direction(value) + "." :
                "Âm tiết " + (value==1 ? "đầu" : "sau") + " nghe nổi bật hơn.";
            string tip=value==exercise.Goal ? "Tín hiệu phù hợp với mẫu luyện." :
                exercise.Cue==1 ? "Thử kéo dài nguyên âm ở phần viết hoa, đọc nhẹ phần còn lại." :
                exercise.Cue==0 ? "Thử " + Direction(exercise.Goal) + " ở phần cuối từ ready." : "";
            return exercise.Model+"\n\n"+heard+" "+tip+"\n\nChỉ nhận xét âm thanh, không chấm nội dung.";
        }

        private struct Frame
        {
            public double Energy, Hz, Noise, Ac;
        }

        private static double Pitch(double[] a, int start, bool isolated)
        {
            // Normalised autocorrelation at 8 kHz. Prefer the first strong peak.
            double best = isolated ? .58 : .65;
            int period = 0;
            for (int lag = 18; lag <= 114; lag++)
            {
                double dot = 0, power = 0;
                for (int i = start+(isolated ? 45 : 0); i < start + (isolated ? 205 : 200); i++)
                {
                    double x = a[i], y = a[i + lag];
                    dot += x*y;
                    power += x*x+y*y;
                }
                double r = 2*dot/(power+1e-10);
                if (r > best && (period == 0 || lag-period < 5 || r > best+.12))
                {
                    period = lag;
                    best = r;
                }
            }
            return period == 0 ? 0 : 8000.0 / period;
        }

        private static double RefinedPitch(double[] samples, int start)
        {
            double best=0;
            int lag=0;
            for(int period=16;period<=116;period++)
            {
                double dot=0,a=0,b=0;
                int offset=start+80-period/2;
                for(int i=offset;i<offset+160;i++)
                {
                    double x=samples[i], y=samples[i+period];
                    dot+=x*y;
                    a+=x*x;
                    b+=y*y;
                }
                double quality=dot/Math.Sqrt(a*b+1e-16)-period*.001;
                if(quality>best){best=quality;lag=period;}
            }
            return best>.49 && lag>16 ? 8000.0/lag : 0;
        }

        // Track contiguous voiced runs independently of the wide-window estimator.
        // A period doubling or a long unvoiced gap must not become a pitch slope.
        private static int Contour(List<Frame> frames,double[] samples,double peak,int end,int fallback)
        {
            var run=new List<double>();
            int previous=-1;
            int Trend()
            {
                if(run.Count<5 || (run.Count==5 && Math.Abs(run[4]-run[0])<5)) return 0;
                var earlier=run.Skip(3).OrderBy(v=>v).ToArray();
                int q=earlier.Length/10;
                double last=run.Take(3).OrderBy(v=>v).ElementAt(1);
                double rise=last-earlier[q], fall=earlier[earlier.Length-1-q]-last;
                // Require a large excursion to override an existing reliable cue.
                if(fallback!=0 && Math.Max(rise,fall)<5) return fallback;
                // Prefer a sustained terminal reversal over the preceding accent.
                double recent=run[4]-run[0];
                if(Math.Abs(recent)>3 && Math.Abs(recent)>Math.Max(rise,fall)*.5 &&
                    Math.Sign(run[2]-run[0])==Math.Sign(recent))
                    return -Math.Sign(recent);
                return Math.Max(rise,fall)<1.25 ? 0 : rise>fall ? 1 : -1;
            }
            int anchor=-1;
            for(int i=Math.Min(frames.Count-1,end+12);i>=Math.Max(0,end-50);i--)
            {
                if(frames[i].Energy<peak*.04 || frames[i].Noise>1) continue;
                double hz=RefinedPitch(samples,i*80);
                if(hz==0) continue;
                if(anchor<0) anchor=i;
                if(anchor-i>=40) break;
                double pitch=12*Math.Log(hz,2);
                if(run.Count>0 && (previous-i>4 || Math.Abs(run.Last()-pitch)>3.5))
                {
                    int trend=Trend();
                    if(trend!=0) return trend;
                    run.Clear();
                }
                run.Add(pitch);
                previous=i;
            }
            int direction=Trend();
            return direction==0 ? fallback : direction;
        }

        internal static int[] Measure(byte[] wav, bool isolated) => Analyze(wav,isolated,null);

        internal static int[] Pauses(byte[] wav)
        {
            var marks=new List<int>();
            Analyze(wav,false,marks);
            return marks.ToArray();
        }

        private static int[] Analyze(byte[] wav, bool isolated,List<int> pauses)
        {
            // 0 means insufficient evidence. Direction: +1 rise, -1 fall.
            // Stress: 1 or 2. Final sibilance: +1 observed, -1 not detected.
            var result = new int[3];
            if (wav == null || wav.Length < 8044 || wav.Length > 3200044 ||
                BitConverter.ToInt32(wav,24)!=16000 || BitConverter.ToInt16(wav,22)!=1 ||
                BitConverter.ToInt16(wav,34)!=16 || BitConverter.ToInt32(wav,36)!=0x61746164) return result;
            int n = (wav.Length-44)/2;
            var x = new double[n];
            int clipped = 0;
            for(int i=0;i<n;i++)
            {
                x[i]=BitConverter.ToInt16(wav,44+i*2)/32768.0;
                if(Math.Abs(x[i])>.995) clipped++;
            }
            if(clipped>n/100) return result;
            var filtered = new double[n/2];
            for(int i=2;i<filtered.Length-2;i++)
                filtered[i]=(x[2*i-2]+4*x[2*i-1]+6*x[2*i]+4*x[2*i+1]+x[2*i+2])/16;
            var frames = new List<Frame>();
            for(int k=0;k+640<=n;k+=160)
            {
                double power=0, diff=0, sum=0;
                for(int i=k+160;i<k+480;i++)
                {
                    power+=x[i]*x[i];
                    sum+=x[i];
                    double delta=x[i]-x[i-1];
                    diff+=delta*delta;
                }
                frames.Add(new Frame {Energy=Math.Sqrt(power/320),Noise=diff/(power+1e-10),
                    Ac=Math.Sqrt(Math.Max(0,power/320-sum*sum/(320*320)))});
            }
            double peak=frames.Max(f=>f.Energy);
            if(peak<.004 || frames.Count(f=>f.Energy>=peak*.5)>frames.Count*.95) return result;
            if(pauses!=null)
            {
                int start=0;
                double acPeak=frames.Max(f=>f.Ac);
                if(acPeak<.004) return result;
                for(int i=0;i<frames.Count && pauses.Count<24;i++)
                {
                    if(frames[i].Ac>=acPeak*.05) continue;
                    int gap=i;
                    while(i<frames.Count && frames[i].Ac<acPeak*.05) i++;
                    if(i-gap<8) continue;
                    if(gap-start>=25 && frames.Skip(i).Take(65).Count(f=>f.Ac>acPeak*.06)>=10)
                    {
                        int first=Math.Max(start,gap-100);
                        int count=(gap-first+Math.Min(i-gap,12))*320;
                        var segment=new byte[44+count+3200];
                        Buffer.BlockCopy(wav,0,segment,0,44);
                        Buffer.BlockCopy(wav,44+first*320,segment,44,count);
                        BitConverter.GetBytes(segment.Length-8).CopyTo(segment,4);
                        BitConverter.GetBytes(segment.Length-44).CopyTo(segment,40);
                        pauses.Add((gap+2)*10);
                        pauses.Add(Measure(segment,false)[0]);
                    }
                    start=i;
                }
            }
            var voiced=new List<int>();
            for(int i=frames.Count-1;i>=0;i--)
            {
                var f=frames[i];
                if(f.Energy<peak*(isolated ? .025 : .04) || f.Noise>1.0) continue;
                f.Hz=Pitch(filtered,i*80,isolated);
                frames[i]=f;
                if(f.Hz>0) voiced.Add(i);
                if(voiced.Count>0 && voiced[0]-i> (isolated?180:65)) break;
            }
            if(voiced.Count<10) return result;
            int end=voiced[0];
            var tail=voiced.Where(i=>end-i<=36).ToArray();
            if(tail.Length>=10)
            {
                double Median(IEnumerable<int> indices)
                {
                    var a=indices.Select(i=>frames[i].Hz).OrderBy(v=>v).ToArray();
                    return a[a.Length/2];
                }
                // Ignore isolated octave jumps at the release of the last consonant.
                int jumps=0;
                for(int i=1;i<Math.Min(12,tail.Length);i++)
                    if(Math.Abs(Math.Log(frames[tail[i]].Hz/frames[tail[i-1]].Hz,2))>.43) jumps++;
                double last=Median(tail.Take(3));
                double previous=Median(tail.Skip(3).Take(4));
                // A quieter final vowel can be separated from the preceding pitch
                // by unvoiced frames. Preserve it when consecutive frames agree.
                bool stableEnding=tail[0]-tail[1]==1 && tail[1]-tail[2]>5 &&
                    Math.Abs(Math.Log(frames[tail[0]].Hz/frames[tail[1]].Hz,2))<.12;
                if(Math.Abs(Math.Log(last/previous,2))>.55 && !stableEnding) last=previous;
                double jump=Math.Abs(Math.Log(frames[tail[0]].Hz/last,2));
                bool brokenEnding=jump>1.4 || (tail[0]-tail[1]>2 && jump>.55 && jump<.96);
                var earlier=tail.Skip(6).Select(i=>frames[i].Hz).OrderBy(h=>h).ToArray();
                double low=earlier[earlier.Length/5], high=earlier[earlier.Length*4/5];
                double prior=last*last>low*high ? low : high;
                double delta=12*Math.Log(last/prior,2);
                if(!brokenEnding && jumps<=2 && Math.Abs(delta)>=1.35 && Math.Abs(delta)<16)
                    result[0]=Math.Sign(delta);
            }
            if(!isolated)
                result[0]=Contour(frames,filtered,peak,end,result[0]);
            int run=0, longest=0, weak=0;
            for(int i=Math.Max(0,end-3);i<Math.Min(frames.Count,end+38);i++)
            {
                var f=frames[i];
                run=f.Energy>peak*.009 && f.Noise>1.25 ? run+1 : 0;
                longest=Math.Max(longest,run);
                if(i<end+20 && f.Energy>peak*.009 && f.Noise>.6) weak++;
            }
            if(longest>=4) result[2]=1;
            else if(longest>0 && weak>=8 && longest<3) result[2]=1;
            else if(longest<3 && frames.Count-end>10) result[2]=-1;

            if(isolated && voiced.Count>=10 && end-voiced.Last()<=105)
                result[1]=Stress(frames,voiced);
            return result;
        }

        private static int Stress(List<Frame> frames,List<int> voiced)
        {
            double peak=voiced.Max(i=>frames[i].Energy);
            var active=voiced.Where(i=>frames[i].Energy>.07*peak).ToArray();
            if(active.Length<9) return 0;
            int start=voiced.Last(), length=voiced[0]-start+1;
            int span=active[0]-active.Last()+1;
            if(span<15) return 0;
            double center=active.Select(i=>frames[i].Hz).OrderBy(v=>v).ElementAt(active.Length/2);
            var indices=Enumerable.Range(start,length).ToArray();
            double Time(int i)=>(i-active.Last()+.5)/span;
            double Power(int i)=>frames[i].Hz>0 ? frames[i].Energy/peak : 0;
            double RelativePitch(int i)
            {
                double r=frames[i].Hz/center;
                return r<.6 || r>1.6 ? 1 : r;
            }
            int split=indices.Where(i=>Time(i)>.2 && Time(i)<.8)
                .OrderBy(i=>Power(i)+.45*Math.Abs(Time(i)-.5)).First();
            var left=indices.Where(i=>i<split).ToArray();
            var right=indices.Where(i=>i>=split).ToArray();
            if(left.Count(i=>Power(i)>.07)<2 || right.Count(i=>Power(i)>.07)<2) return 0;
            double Centroid(Func<int,double> weight)=>indices.Sum(i=>Time(i)*weight(i))/indices.Sum(weight);
            double energyTime=Centroid(i=>Power(i)*Power(i));
            double pitchTime=Centroid(i=>Power(i)*Math.Pow(RelativePitch(i),3));
            double pitchGap=left.Average(RelativePitch)-right.Average(RelativePitch);
            double accentTime=Time(active.OrderByDescending(i=>RelativePitch(i)*Math.Sqrt(Power(i))).First());
            double splitTime=Time(split);
            double peakGap=left.Max(RelativePitch)-right.Max(RelativePitch);
            // Six-feature ridge fit. Abstain if the independent timing cue disagrees.
            double timing=.172-3.202*energyTime+2.192*splitTime+2.393*pitchGap+.311*peakGap;
            double score=.013-2.057*energyTime-.101*pitchTime+1.932*pitchGap
                -.902*accentTime+2.426*splitTime+.154*peakGap;
            return Math.Abs(score)<.16 || timing*score<=0 ? 0 : score>0 ? 1 : 2;
        }
    }
}
