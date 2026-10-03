using System;
using System.Collections.Generic;
using System.IO;

namespace OnTogetherDayAndNight
{
    // Writes every activity sound out as WAV, so they can be heard without starting the game.
    // It uses the plugin's own synth (src/ActivitySynth.cs) and the same timing rules the game
    // follows, so what is heard here is what the game plays.
    //
    //   csc /nologo /out:ActivitySynthPreview.exe src\ActivitySynth.cs tools\ActivitySynthPreview.cs
    //   ActivitySynthPreview.exe <output folder>
    internal static class ActivitySynthPreview
    {
        private static readonly Dictionary<string, List<float[]>> Sets = new Dictionary<string, List<float[]>>();
        private static readonly Random Chance = new Random(20260929);

        private static int Main(string[] args)
        {
            string folder = args.Length > 0 ? args[0] : "activity-previews";
            Directory.CreateDirectory(folder);

            // One file per activity: twelve seconds of it, pauses shortened so there is
            // something to hear, and a list of what is where.
            List<string> index = new List<string>();
            int number = 1;
            foreach (ActivityPattern pattern in ActivitySynth.Patterns)
            {
                float[] track = new float[ActivitySynth.Rate * 12];
                Perform(track, pattern, 1f, 0.35f, 0.2f);
                string name = string.Format("{0:00}_{1}.wav", number++, pattern.Id);
                WriteWav(Path.Combine(folder, name), track);
                index.Add(name);
            }

            // Half a minute of a study room: two people typing, one reading, one writing, one at a
            // bowl of ramen, one knitting, one with a latte, a game of D&D, someone on their phone.
            // Nearer people louder, the real pauses, everyone out of step.
            float[] room = new float[ActivitySynth.Rate * 30];
            string[] people = { "typing", "typing", "page", "pencil", "ramen", "knit", "sip", "dnd", "phone" };
            float[] distance = { 1f, 0.5f, 0.8f, 0.7f, 0.6f, 0.55f, 0.5f, 0.45f, 0.6f };
            for (int i = 0; i < people.Length; i++)
                Perform(room, ActivitySynth.FindPattern(people[i]), distance[i], 1f,
                    (float)Chance.NextDouble() * 4f);
            WriteWav(Path.Combine(folder, "00_study_room_mix.wav"), room);

            // Everything end to end in one file, seven seconds each with the pauses squeezed right
            // down so none of them starts in silence, and a list of where each one begins.
            List<float> all = new List<float>();
            List<string> times = new List<string>();
            foreach (ActivityPattern pattern in ActivitySynth.Patterns)
            {
                int seconds = all.Count / ActivitySynth.Rate;
                string label;
                Labels.TryGetValue(pattern.Id, out label);
                times.Add(string.Format("{0}:{1:00}  {2,-12} {3}", seconds / 60, seconds % 60, pattern.Id, label));
                float[] part = new float[ActivitySynth.Rate * 7];
                Perform(part, pattern, 1f, 0.15f, 0.15f);
                all.AddRange(part);
                all.AddRange(new float[ActivitySynth.Rate]);
            }
            WriteWav(Path.Combine(folder, "00_all_activities.wav"), all.ToArray());
            File.WriteAllLines(Path.Combine(folder, "00_all_activities.txt"), times.ToArray());

            File.WriteAllLines(Path.Combine(folder, "index.txt"), index.ToArray());
            Console.WriteLine("wrote " + (index.Count + 2) + " files to " + Path.GetFullPath(folder));
            return 0;
        }

        private static readonly Dictionary<string, string> Labels = new Dictionary<string, string>
        {
            { "page", "翻页（看书）" }, { "manga", "翻页（漫画）" }, { "ereader", "电子书按键" },
            { "typing", "敲键盘" }, { "typefast", "飞快打字" }, { "browse", "触控板 + 偶尔打几个字" },
            { "typewriter", "打字机（行末响铃+回车）" }, { "pencil", "铅笔写字" }, { "sketch", "素描" },
            { "skim", "快速翻阅 + 做笔记" }, { "brush", "画布上刷颜料" }, { "watercolor", "水彩（+ 涮笔）" },
            { "knit", "棒针编织" }, { "crochet", "钩针编织" }, { "phone", "玩手机（点按+滑动）" },
            { "buttons", "游戏机按键" }, { "dnd", "跑团玩家（写角色卡 + 掷骰）" }, { "dm", "跑团主持（翻规则书 + 掷骰）" },
            { "ramen", "嗦拉面（+ 筷子碰碗）" }, { "sip", "喝拿铁（+ 杯子放回碟子）" }, { "straw", "吸管喝椰子" },
            { "boba", "喝珍珠奶茶（珍珠上吸管）" }, { "bento", "吃便当（筷子 + 咀嚼）" }, { "watermelon", "啃西瓜" },
            { "marshmallow", "吃棉花糖" }, { "iron", "熨衣服（+ 喷蒸汽）" }, { "vacuum", "吸尘器" },
            { "sweep", "扫地" }, { "dumbbell", "举哑铃（呼气 + 放下）" }, { "jumprope", "跳绳" },
            { "situps", "仰卧起坐" }, { "dance", "跳舞（脚步）" }, { "treadmill", "跑步机" },
            { "meditate", "冥想呼吸" }, { "sleep", "睡觉（呼吸 + 偶尔小呼噜）" },
        };

        // The same event rules as the game: a burst of the main sound a step apart, a gap after
        // it measured from the end of the last clip, and now and then the accent a moment later.
        private static void Perform(float[] track, ActivityPattern pattern, float gain, float gapScale, float startAt)
        {
            float rate = ActivitySynth.Rate;
            float end = track.Length / rate;
            if (pattern.Loop != null)
            {
                float[] loop = Get(pattern.Loop)[0];
                for (int at = 0; at < track.Length; at += loop.Length)
                    Mix(track, loop, at, pattern.Gain * gain);
                return;
            }
            List<float[]> main = Get(pattern.Main);
            List<float[]> accent = pattern.Accent != null ? Get(pattern.Accent) : null;
            float t = startAt;
            while (t < end)
            {
                int burst = Chance.Next(pattern.BurstMin, pattern.BurstMax + 1);
                float last = 0f;
                for (int k = 0; k < burst && t < end; k++)
                {
                    float[] clip = main[Chance.Next(main.Count)];
                    Mix(track, clip, (int)(t * rate), pattern.Gain * gain * Range(0.8f, 1f));
                    last = clip.Length / rate;
                    if (k < burst - 1)
                        t += Range(pattern.StepMin, pattern.StepMax);
                }
                t += last;
                if (accent != null && Chance.NextDouble() < pattern.AccentChance)
                {
                    float at = t + Range(pattern.AccentDelayMin, pattern.AccentDelayMax);
                    float[] clip = accent[Chance.Next(accent.Count)];
                    Mix(track, clip, (int)(at * rate), pattern.Gain * gain);
                    t = Math.Max(t, at + clip.Length / rate);
                }
                t += Range(pattern.GapMin, pattern.GapMax) * gapScale;
            }
        }

        private static List<float[]> Get(string set)
        {
            List<float[]> clips;
            if (!Sets.TryGetValue(set, out clips))
            {
                clips = ActivitySynth.Render(set);
                Sets[set] = clips;
            }
            return clips;
        }

        private static float Range(float a, float b)
        {
            return a + (b - a) * (float)Chance.NextDouble();
        }

        private static void Mix(float[] into, float[] clip, int at, float gain)
        {
            if (at < 0 || at >= into.Length)
                return;
            int n = Math.Min(clip.Length, into.Length - at);
            for (int i = 0; i < n; i++)
                into[at + i] += clip[i] * gain;
        }

        private static void WriteWav(string path, float[] samples)
        {
            using (BinaryWriter w = new BinaryWriter(File.Create(path)))
            {
                int bytes = samples.Length * 2;
                w.Write(new[] { 'R', 'I', 'F', 'F' });
                w.Write(36 + bytes);
                w.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
                w.Write(16);
                w.Write((short)1);
                w.Write((short)1);
                w.Write(ActivitySynth.Rate);
                w.Write(ActivitySynth.Rate * 2);
                w.Write((short)2);
                w.Write((short)16);
                w.Write(new[] { 'd', 'a', 't', 'a' });
                w.Write(bytes);
                for (int i = 0; i < samples.Length; i++)
                {
                    // Soft clip, so a moment where several sounds land together cannot wrap.
                    double x = Math.Tanh(samples[i] * 1.1);
                    w.Write((short)(x * 32000));
                }
            }
        }
    }
}
