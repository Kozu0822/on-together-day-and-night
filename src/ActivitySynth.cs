using System;
using System.Collections.Generic;

namespace OnTogetherDayAndNight
{
    // How one kind of activity sounds over time: which set of clips it plays, how often, whether
    // it comes in bursts (keys, knitting needles) or one at a time (a page), and what occasionally
    // follows it (the bell after a line on the typewriter, the cup going back on its saucer).
    internal sealed class ActivityPattern
    {
        public string Id;
        public string Main;
        public string Accent;
        public string Loop;
        public float Gain;
        public float GapMin, GapMax;
        public int BurstMin, BurstMax;
        public float StepMin, StepMax;
        public float AccentChance;
        public float AccentDelayMin, AccentDelayMax;

        public ActivityPattern(string id, string main, string accent, float gain,
            float gapMin, float gapMax, int burstMin, int burstMax, float stepMin, float stepMax,
            float accentChance, float accentDelayMin, float accentDelayMax)
        {
            Id = id;
            Main = main;
            Accent = accent;
            Gain = gain;
            GapMin = gapMin;
            GapMax = gapMax;
            BurstMin = burstMin;
            BurstMax = burstMax;
            StepMin = stepMin;
            StepMax = stepMax;
            AccentChance = accentChance;
            AccentDelayMin = accentDelayMin;
            AccentDelayMax = accentDelayMax;
        }

        public static ActivityPattern Looping(string id, string loop, float gain)
        {
            ActivityPattern pattern = new ActivityPattern(id, null, null, gain, 0f, 0f, 0, 0, 0f, 0f, 0f, 0f, 0f);
            pattern.Loop = loop;
            return pattern;
        }
    }

    // Every sound of people at work, made from arithmetic rather than recordings. Recordings from
    // different sources never quite match - one has a hiss under it, one was taken in a tiled room,
    // one is twice as loud - and here every sound is dry, silent between events and normalised the
    // same way, so they sit together.
    //
    // No Unity types in this file on purpose. It also compiles into a small command-line tool
    // (tools/ActivitySynthPreview.cs) that writes each set out as WAV, so the sounds can be heard
    // and judged without starting the game, and what is heard there is exactly what the game plays.
    internal static class ActivitySynth
    {
        public const int Rate = 44100;

        // Gap, burst and step times are in seconds. A burst is a run of events a step apart (keys,
        // needle clicks, strokes of a pencil); the gap is the pause after it.
        public static readonly ActivityPattern[] Patterns = new ActivityPattern[]
        {
            //                   id             main              accent            gain  gap          burst   step           accent (chance, delay)
            new ActivityPattern("page",        "page",           null,             0.55f, 14f, 40f,  1, 2,   0.45f, 0.8f,   0f, 0f, 0f),
            new ActivityPattern("manga",       "manga",          null,             0.45f, 5f, 14f,   1, 1,   0f, 0f,        0f, 0f, 0f),
            new ActivityPattern("ereader",     "ereader",        null,             0.25f, 15f, 40f,  1, 1,   0f, 0f,        0f, 0f, 0f),
            new ActivityPattern("typing",      "key",            null,             0.32f, 1.5f, 7f,  6, 36,  0.07f, 0.17f,  0f, 0f, 0f),
            new ActivityPattern("typefast",    "key",            null,             0.32f, 0.8f, 4f,  14, 55, 0.045f, 0.1f,  0f, 0f, 0f),
            new ActivityPattern("browse",      "trackpad",       "typingBurst",    0.30f, 2f, 8f,    1, 3,   0.25f, 0.7f,   0.3f, 0.6f, 1.5f),
            new ActivityPattern("typewriter",  "typewriterKey",  "typewriterBell", 0.60f, 1.2f, 5f,  8, 30,  0.11f, 0.24f,  0.3f, 0.3f, 0.6f),
            new ActivityPattern("pencil",      "pencil",         null,             0.35f, 1.5f, 7f,  2, 7,   0.4f, 1.1f,    0f, 0f, 0f),
            new ActivityPattern("sketch",      "sketch",         null,             0.35f, 1f, 5f,    3, 9,   0.5f, 1.4f,    0f, 0f, 0f),
            new ActivityPattern("skim",        "manga",          "pencil",         0.40f, 3f, 9f,    1, 3,   0.3f, 0.6f,    0.5f, 0.4f, 1f),
            new ActivityPattern("brush",       "brush",          null,             0.30f, 1.5f, 6f,  2, 6,   0.7f, 1.5f,    0f, 0f, 0f),
            new ActivityPattern("watercolor",  "brush",          "waterDrop",      0.30f, 1.5f, 6f,  2, 5,   0.7f, 1.5f,    0.4f, 0.2f, 0.6f),
            new ActivityPattern("knit",        "knit",           null,             0.32f, 1f, 4f,    6, 16,  0.3f, 0.46f,   0f, 0f, 0f),
            new ActivityPattern("crochet",     "crochet",        null,             0.28f, 1f, 4f,    5, 12,  0.35f, 0.55f,  0f, 0f, 0f),
            new ActivityPattern("phone",       "phoneTap",       "swipe",          0.22f, 2f, 9f,    1, 5,   0.25f, 0.7f,   0.4f, 0.2f, 0.5f),
            new ActivityPattern("buttons",     "button",         null,             0.32f, 0.6f, 3f,  3, 12,  0.08f, 0.25f,  0f, 0f, 0f),
            new ActivityPattern("dnd",         "pencil",         "dice",           0.40f, 3f, 10f,   1, 3,   0.4f, 1f,      0.35f, 0.5f, 1.5f),
            new ActivityPattern("dm",          "page",           "dice",           0.50f, 8f, 22f,   1, 1,   0f, 0f,        0.45f, 0.8f, 2f),
            new ActivityPattern("ramen",       "slurp",          "bowl",           0.55f, 6f, 16f,   1, 1,   0f, 0f,        0.65f, 0.3f, 1.2f),
            new ActivityPattern("sip",         "sip",            "cup",            0.40f, 10f, 25f,  1, 1,   0f, 0f,        0.75f, 0.8f, 1.6f),
            new ActivityPattern("straw",       "straw",          null,             0.45f, 8f, 20f,   1, 1,   0f, 0f,        0f, 0f, 0f),
            new ActivityPattern("boba",        "boba",           null,             0.45f, 7f, 18f,   1, 1,   0f, 0f,        0f, 0f, 0f),
            new ActivityPattern("bento",       "chopsticks",     "chew",           0.40f, 4f, 10f,   1, 2,   0.3f, 0.6f,    0.8f, 0.3f, 0.6f),
            new ActivityPattern("watermelon",  "crunch",         "chew",           0.50f, 7f, 15f,   1, 1,   0f, 0f,        0.9f, 0.35f, 0.6f),
            new ActivityPattern("marshmallow", "squish",         null,             0.30f, 9f, 18f,   1, 1,   0f, 0f,        0f, 0f, 0f),
            new ActivityPattern("iron",        "ironGlide",      "steam",          0.40f, 1.5f, 5f,  2, 4,   0.8f, 1.3f,    0.45f, 0.1f, 0.4f),
            ActivityPattern.Looping("vacuum",  "vacuumLoop",     0.32f),
            new ActivityPattern("sweep",       "broom",          null,             0.40f, 2f, 6f,    4, 10,  0.55f, 0.85f,  0f, 0f, 0f),
            new ActivityPattern("dumbbell",    "exhale",         "clank",          0.45f, 5f, 12f,   6, 10,  1.6f, 2.3f,    0.8f, 0.5f, 1f),
            new ActivityPattern("jumprope",    "rope",           null,             0.45f, 3f, 8f,    10, 24, 0.42f, 0.5f,   0f, 0f, 0f),
            new ActivityPattern("situps",      "exhale",         null,             0.30f, 4f, 10f,   8, 15,  1.7f, 2.4f,    0f, 0f, 0f),
            new ActivityPattern("dance",       "step",           null,             0.38f, 1.5f, 4f,  8, 16,  0.3f, 0.5f,    0f, 0f, 0f),
            ActivityPattern.Looping("treadmill", "treadmillLoop", 0.38f),
            new ActivityPattern("meditate",    "breathCalm",     null,             0.16f, 0.8f, 2.5f, 1, 1,  0f, 0f,        0f, 0f, 0f),
            new ActivityPattern("sleep",       "breathSleep",    "snore",          0.18f, 0.3f, 1.2f, 1, 1,  0f, 0f,        0.1f, 0.5f, 1.5f),
        };

        public static ActivityPattern FindPattern(string id)
        {
            for (int i = 0; i < Patterns.Length; i++)
                if (Patterns[i].Id == id)
                    return Patterns[i];
            return null;
        }

        // Every clip set the patterns name, each rendered as several variants from a fixed seed, so
        // the same set sounds the same every session but no two neighbouring events repeat exactly.
        public static List<float[]> Render(string set)
        {
            List<float[]> clips = new List<float[]>();
            int count = set.EndsWith("Loop") || set.StartsWith("breath") ? 1 : 8;
            int seed = 7919;
            for (int i = 0; i < set.Length; i++)
                seed = seed * 31 + set[i];
            for (int v = 0; v < count; v++)
            {
                Rng r = new Rng(seed + v * 101);
                float[] clip = RenderOne(set, r, v);
                if (clip != null)
                    clips.Add(clip);
            }
            return clips;
        }

        private static float[] RenderOne(string set, Rng r, int variant)
        {
            switch (set)
            {
                case "page": return Page(r, false);
                case "manga": return Page(r, true);
                case "ereader": return EReaderTap(r);
                case "key": return Keystroke(r, variant >= 6);
                case "typingBurst": return TypingBurst(r);
                case "trackpad": return Trackpad(r);
                case "typewriterKey": return TypewriterKey(r);
                case "typewriterBell": return TypewriterBell(r);
                case "pencil": return PencilStroke(r, false);
                case "sketch": return PencilStroke(r, true);
                case "brush": return BrushStroke(r);
                case "waterDrop": return variant % 3 == 2 ? JarTap(r) : WaterDrop(r);
                case "knit": return NeedleClicks(r, false);
                case "crochet": return NeedleClicks(r, true);
                case "phoneTap": return PhoneTap(r);
                case "swipe": return Swipe(r);
                case "button": return Button(r, variant % 3 == 2);
                case "dice": return Dice(r);
                case "slurp": return Slurp(r, 0.7f, 1.25f, 1f);
                case "sip": return Slurp(r, 0.28f, 0.5f, 0.55f);
                case "bowl": return Ceramic(r, 2750f, 0.12f);
                case "cup": return CupOnSaucer(r);
                case "straw": return Straw(r, false);
                case "boba": return Straw(r, true);
                case "chopsticks": return Chopsticks(r);
                case "chew": return Chew(r, false);
                case "squish": return Chew(r, true);
                case "crunch": return Crunch(r);
                case "ironGlide": return Swish(r, 0.5f, 0.8f, 1400f, 200f);
                case "steam": return Steam(r);
                case "vacuumLoop": return VacuumLoop(r);
                case "broom": return Broom(r);
                case "clank": return Clank(r);
                case "exhale": return Exhale(r);
                case "rope": return Rope(r);
                case "step": return Step(r, variant % 4 == 3);
                case "treadmillLoop": return TreadmillLoop(r);
                case "breathCalm": return Breath(r, 3.0f, 0.6f, 3.6f, 800f, 650f);
                case "breathSleep": return Breath(r, 1.8f, 0.3f, 2.6f, 560f, 480f);
                case "snore": return Snore(r);
            }
            return null;
        }

        // ------------------------------------------------------------------
        // Reading
        // ------------------------------------------------------------------

        // A page: the sheet lifting and sliding across its neighbours (band-passed noise whose
        // centre rises as it goes, with the paper's crinkle scattered through it), then the flap
        // as it falls. Manga pages are thinner: shorter, brighter, barely any flap.
        private static float[] Page(Rng r, bool thin)
        {
            float duration = thin ? r.Range(0.24f, 0.38f) : r.Range(0.42f, 0.66f);
            float[] b = New(duration + 0.08f);
            int n = Samples(duration);
            Biquad hp = Biquad.HighPass(thin ? 900f : 600f, 0.7f);
            Biquad bp = new Biquad();
            float from = thin ? r.Range(2600f, 3200f) : r.Range(1600f, 2100f);
            float to = thin ? r.Range(5200f, 6400f) : r.Range(3800f, 4800f);
            float flapAt = r.Range(0.62f, 0.8f);
            float wobble = 0f;
            float crinkleRate = thin ? 90f : 60f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)n;
                if ((i & 31) == 0)
                    bp.SetBandPass(Lerp(from, to, t * t), 0.85f);
                wobble += (r.Noise() - wobble) * 0.004f;
                float rise = (float)Math.Pow(SmoothStep(0f, flapAt, t), 1.3) * 0.7f;
                float tail = t > flapAt ? (float)Math.Exp(-(t - flapAt) * 9f) : 1f;
                float flap = (float)Math.Exp(-Sq((t - flapAt) / 0.07f));
                float envelope = rise * tail + flap * (thin ? 0.55f : 0.9f);
                float am = Clamp(1f + wobble * 6f, 0.4f, 1.6f);
                b[i] += bp.Process(hp.Process(r.Noise())) * envelope * am;
                if (t > 0.1f && t < flapAt + 0.05f && r.Next() < crinkleRate / Rate)
                    Tick(b, i, 3500f, 0.002f, r.Range(0.12f, 0.3f), r);
            }
            if (!thin)
                Thump(b, Samples(duration * flapAt + 0.04f), 300f, 0.035f, 0.22f, r);
            return Finish(b, 0.9f);
        }

        // An e-reader's page button: a small, soft click and nothing else.
        private static float[] EReaderTap(Rng r)
        {
            float[] b = New(0.06f);
            Modal(b, 0, r.Range(1300f, 1600f), 0.008f, 0.5f);
            Modal(b, 0, r.Range(2400f, 2900f), 0.005f, 0.25f);
            Thump(b, 0, 600f, 0.006f, 0.3f, r);
            return Finish(b, 0.9f);
        }

        // ------------------------------------------------------------------
        // Keys
        // ------------------------------------------------------------------

        // One laptop key: the tick of the keycap meeting its switch, the short ring of the plastic
        // body, the bottom-out thud, and a smaller click as it springs back. The space bar is lower,
        // longer, with the rattle of its stabiliser.
        private static float[] Keystroke(Rng r, bool space)
        {
            float[] b = New(0.18f);
            float body = space ? r.Range(650f, 950f) : r.Range(1500f, 2500f);
            Tick(b, 0, 2500f, 0.0015f, 0.6f, r);
            Modal(b, 0, body, space ? 0.016f : 0.009f, 0.55f);
            Modal(b, 0, body * r.Range(1.6f, 1.9f), 0.006f, 0.3f);
            Thump(b, Samples(0.002f), 320f, 0.008f, 0.35f, r);
            if (space)
                Tick(b, Samples(0.004f), 1800f, 0.002f, 0.3f, r);
            int release = Samples(r.Range(0.065f, 0.11f));
            Tick(b, release, 3000f, 0.001f, 0.25f, r);
            Modal(b, release, body * 1.15f, 0.005f, 0.2f);
            return Finish(b, 0.9f);
        }

        // A few words typed between clicks while browsing, as a single clip.
        private static float[] TypingBurst(Rng r)
        {
            int keys = r.Int(4, 10);
            float[] b = New(keys * 0.15f + 0.2f);
            float t = 0f;
            for (int k = 0; k < keys; k++)
            {
                Mix(b, Keystroke(r, k == keys / 2 && r.Next() < 0.5f), Samples(t), r.Range(0.7f, 1f));
                t += r.Range(0.08f, 0.15f);
            }
            return Finish(b, 0.9f);
        }

        private static float[] Trackpad(Rng r)
        {
            float[] b = New(0.05f);
            Tick(b, 0, 2200f, 0.0012f, 0.5f, r);
            Modal(b, 0, r.Range(2800f, 3600f), 0.003f, 0.5f);
            Thump(b, 0, 500f, 0.004f, 0.2f, r);
            return Finish(b, 0.9f);
        }

        // A typewriter key: the typebar striking the platen, a ring from the steel, and the
        // escapement stepping the carriage on a moment later.
        private static float[] TypewriterKey(Rng r)
        {
            float[] b = New(0.3f);
            Tick(b, 0, 300f, 0.002f, 0.8f, r);
            Modal(b, 0, 1100f * r.Range(0.93f, 1.07f), 0.03f, 0.5f);
            Modal(b, 0, 2650f * r.Range(0.95f, 1.05f), 0.022f, 0.35f);
            Modal(b, 0, 4300f * r.Range(0.95f, 1.05f), 0.015f, 0.25f);
            Modal(b, 0, 6100f * r.Range(0.95f, 1.05f), 0.01f, 0.15f);
            Thump(b, Samples(0.003f), 180f, 0.018f, 0.6f, r);
            int escapement = Samples(r.Range(0.04f, 0.06f));
            Tick(b, escapement, 4500f, 0.001f, 0.25f, r);
            Modal(b, escapement, 5200f, 0.004f, 0.15f);
            return Finish(b, 0.9f);
        }

        // End of the line: the bell, then the carriage ratcheting back and hitting its stop.
        private static float[] TypewriterBell(Rng r)
        {
            float[] b = New(1.5f);
            float bell = r.Range(2550f, 2650f);
            Modal(b, 0, bell, 0.8f, 0.5f);
            Modal(b, 0, bell * 2.02f, 0.45f, 0.25f);
            Modal(b, 0, bell * 3.04f, 0.25f, 0.12f);
            float t = 0.3f;
            float interval = 0.034f;
            for (int k = 0; k < 12; k++)
            {
                int at = Samples(t);
                Tick(b, at, 3500f, 0.0012f, 0.35f, r);
                Modal(b, at, 4200f, 0.003f, 0.15f);
                t += interval;
                interval *= 0.93f;
            }
            int stop = Samples(t + 0.01f);
            Thump(b, stop, 150f, 0.04f, 0.7f, r);
            Modal(b, stop, 900f, 0.03f, 0.3f);
            return Finish(b, 0.9f);
        }

        // ------------------------------------------------------------------
        // Pencil, charcoal, brush
        // ------------------------------------------------------------------

        // Writing: a few short strokes of graphite on paper - narrow, bright, grainy scratch.
        // Charcoal sketching is the same gesture, longer strokes over a wider, duller band.
        private static float[] PencilStroke(Rng r, bool charcoal)
        {
            float duration = charcoal ? r.Range(0.5f, 1.4f) : r.Range(0.3f, 0.95f);
            float[] b = New(duration + 0.05f);
            Biquad hp = Biquad.HighPass(charcoal ? 500f : 1200f, 0.7f);
            Biquad lp = Biquad.LowPass(charcoal ? 9000f : 16000f, 0.7f);
            Biquad bp = new Biquad();
            float grain = 0f;
            float cursor = 0f;
            while (cursor < duration)
            {
                float length = charcoal ? r.Range(0.15f, 0.45f) : r.Range(0.06f, 0.22f);
                float centre = charcoal ? r.Range(1800f, 2800f) : r.Range(3200f, 5200f);
                bp.SetBandPass(centre, charcoal ? 0.7f : 1.3f);
                float amp = r.Range(0.6f, 1f);
                int start = Samples(cursor);
                int n = Samples(length);
                for (int i = 0; i < n && start + i < b.Length; i++)
                {
                    float u = i / (float)n;
                    grain += (r.Noise() - grain) * 0.08f;
                    float texture = Clamp(0.5f + Math.Abs(grain) * 3f, 0f, 1.6f);
                    float envelope = (float)Math.Pow(Math.Sin(Math.PI * u), 0.7);
                    b[start + i] += lp.Process(bp.Process(hp.Process(r.Noise()))) * envelope * texture * amp;
                }
                cursor += length + r.Range(0.02f, 0.08f);
            }
            return Finish(b, 0.9f);
        }

        // A loaded brush across canvas or paper: soft, low, rounded, with the faint touch of the
        // bristles meeting the surface at the start.
        private static float[] BrushStroke(Rng r)
        {
            float duration = r.Range(0.45f, 1f);
            float[] b = New(duration + 0.05f);
            Biquad bp = Biquad.BandPass(r.Range(800f, 1400f), 0.6f);
            Biquad lp = Biquad.LowPass(3200f, 0.7f);
            int n = Samples(duration);
            float wobble = 0f;
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n;
                wobble += (r.Noise() - wobble) * 0.002f;
                float envelope = (float)Math.Pow(Math.Sin(Math.PI * u), 1.5) * Clamp(1f + wobble * 5f, 0.5f, 1.5f);
                b[i] += lp.Process(bp.Process(r.Noise())) * envelope;
            }
            Thump(b, 0, 400f, 0.01f, 0.12f, r);
            return Finish(b, 0.9f);
        }

        // Rinsing the brush: a small plip of water, and sometimes the brush tapped on the jar.
        private static float[] WaterDrop(Rng r)
        {
            float[] b = New(0.12f);
            float from = r.Range(700f, 900f);
            float to = r.Range(1900f, 2400f);
            double phase = 0;
            int n = Samples(0.04f);
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n;
                float f = from * (float)Math.Pow(to / from, Math.Min(1f, u * 1.6f));
                phase += 2.0 * Math.PI * f / Rate;
                b[i] += (float)Math.Sin(phase) * (float)Math.Exp(-u * 5f) * 0.6f;
            }
            Tick(b, 0, 3000f, 0.001f, 0.2f, r);
            return Finish(b, 0.9f);
        }

        private static float[] JarTap(Rng r)
        {
            float[] b = New(0.3f);
            Tick(b, 0, 2500f, 0.0008f, 0.35f, r);
            Modal(b, 0, r.Range(2700f, 3100f), 0.05f, 0.5f);
            Modal(b, 0, r.Range(6400f, 7200f), 0.025f, 0.25f);
            return Finish(b, 0.9f);
        }

        // ------------------------------------------------------------------
        // Needles, phones, buttons, dice
        // ------------------------------------------------------------------

        // Knitting: the two needles ticking against each other, in pairs. Crochet is one hook and
        // yarn - softer ticks with the rustle of the yarn drawn through.
        private static float[] NeedleClicks(Rng r, bool crochet)
        {
            float[] b = New(0.22f);
            int second = Samples(r.Range(0.045f, 0.09f));
            if (crochet)
            {
                Modal(b, 0, r.Range(1900f, 2300f), 0.008f, 0.4f);
                Modal(b, 0, r.Range(3500f, 4100f), 0.005f, 0.2f);
                Swirl(b, Samples(0.01f), 0.06f, 2000f, 0.8f, 0.35f, r);
                Modal(b, second, r.Range(1900f, 2300f), 0.006f, 0.25f);
            }
            else
            {
                for (int k = 0; k < 2; k++)
                {
                    int at = k == 0 ? 0 : second;
                    float amp = k == 0 ? 1f : 0.7f;
                    Tick(b, at, 4000f, 0.0008f, 0.4f * amp, r);
                    Modal(b, at, r.Range(2800f, 3400f), 0.012f, 0.5f * amp);
                    Modal(b, at, r.Range(4800f, 5600f), 0.008f, 0.3f * amp);
                    Modal(b, at, r.Range(6900f, 7900f), 0.005f, 0.2f * amp);
                }
            }
            return Finish(b, 0.9f);
        }

        private static float[] PhoneTap(Rng r)
        {
            float[] b = New(0.04f);
            Thump(b, 0, 900f, 0.006f, 0.5f, r);
            Modal(b, 0, r.Range(2500f, 3100f), 0.003f, 0.2f);
            return Finish(b, 0.9f);
        }

        private static float[] Swipe(Rng r)
        {
            float[] b = New(0.13f);
            Swirl(b, 0, r.Range(0.07f, 0.11f), r.Range(2800f, 3600f), 0.7f, 0.5f, r);
            return Finish(b, 0.9f);
        }

        // A game controller's buttons: short plastic clicks; the D-pad lower and a little longer.
        private static float[] Button(Rng r, bool dpad)
        {
            float[] b = New(0.06f);
            Tick(b, 0, 2000f, 0.0008f, 0.4f, r);
            Modal(b, 0, dpad ? r.Range(1100f, 1300f) : r.Range(1500f, 2100f), dpad ? 0.008f : 0.006f, 0.45f);
            Modal(b, 0, r.Range(2600f, 3200f), 0.004f, 0.25f);
            Thump(b, 0, 600f, 0.004f, 0.2f, r);
            return Finish(b, 0.9f);
        }

        // Dice across a table: bounces coming closer together and quieter, then a short rattle
        // as they settle.
        private static float[] Dice(Rng r)
        {
            float[] b = New(0.95f);
            int impacts = r.Int(3, 7);
            float t = 0f;
            float interval = r.Range(0.09f, 0.14f);
            float amp = 1f;
            for (int k = 0; k < impacts; k++)
            {
                int at = Samples(t);
                Modal(b, at, r.Range(1800f, 2600f), 0.009f, 0.5f * amp);
                Modal(b, at, r.Range(3400f, 4400f), 0.006f, 0.3f * amp);
                Thump(b, at, 350f, 0.012f, 0.35f * amp, r);
                Tick(b, at, 3000f, 0.0008f, 0.3f * amp, r);
                t += interval;
                interval *= r.Range(0.62f, 0.8f);
                amp *= 0.78f;
            }
            int rattles = r.Int(2, 4);
            for (int k = 0; k < rattles; k++)
            {
                t += r.Range(0.012f, 0.025f);
                Modal(b, Samples(t), r.Range(2400f, 3200f), 0.004f, 0.25f * amp);
            }
            return Finish(b, 0.9f);
        }

        // ------------------------------------------------------------------
        // Eating and drinking
        // ------------------------------------------------------------------

        // Slurping: air drawn through liquid. Noise through two formant filters that open up as the
        // mouthful is drawn in, chopped by an irregular bubbling flutter, with wet pops through it
        // and a small "tup" as it ends. A sip is the same, shorter and gentler.
        private static float[] Slurp(Rng r, float minLength, float maxLength, float strength)
        {
            float duration = r.Range(minLength, maxLength);
            float[] b = New(duration + 0.08f);
            int n = Samples(duration);
            Biquad f1 = new Biquad();
            Biquad f2 = new Biquad();
            float f1From = r.Range(450f, 600f), f1To = r.Range(950f, 1250f);
            float f2From = r.Range(1700f, 1900f), f2To = r.Range(2400f, 2700f);
            if (strength < 0.9f)
            {
                f1From = 600f; f1To = 1000f; f2From = 1600f; f2To = 2200f;
            }
            double flutterPhase = 0;
            float flutterRate = r.Range(25f, 60f);
            float depth = r.Range(0.5f, 1f);
            float popRate = 18f * strength;
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n;
                if ((i & 31) == 0)
                {
                    f1.SetBandPass(Lerp(f1From, f1To, u), 2.2f);
                    f2.SetBandPass(Lerp(f2From, f2To, u), 3f);
                }
                flutterRate = Clamp(flutterRate + r.Noise() * 0.4f, 25f, 60f);
                double before = flutterPhase;
                flutterPhase += 2.0 * Math.PI * flutterRate / Rate;
                if (Math.Floor(before / (2 * Math.PI)) != Math.Floor(flutterPhase / (2 * Math.PI)))
                    depth = r.Range(0.4f, 1f);
                float flutter = 0.35f + 0.65f * depth * (float)Math.Pow(Math.Max(0.0, Math.Sin(flutterPhase)), 3);
                float envelope = SmoothStep(0f, 0.04f / duration, u) * Lerp(0.8f, 1f, u) *
                    (u > 0.88f ? 1f - SmoothStep(0.88f, 1f, u) : 1f);
                float x = r.Noise();
                b[i] += (0.7f * f1.Process(x) + 0.45f * f2.Process(x)) * flutter * envelope * 2.2f;
                if (u > 0.05f && u < 0.9f && r.Next() < popRate / Rate)
                    Blip(b, i, r.Range(1100f, 3200f), 0.012f, 0.25f);
            }
            if (strength > 0.9f)
            {
                int end = Samples(duration * 0.97f);
                Tick(b, end, 800f, 0.004f, 0.4f, r);
                Thump(b, end, 250f, 0.01f, 0.3f, r);
            }
            return Finish(b, 0.9f);
        }

        // A drink through a straw: narrower and more whistled than a slurp, with a hollow body to
        // it. With boba, the tapioca pearls come up the straw as low thups.
        private static float[] Straw(Rng r, bool boba)
        {
            float duration = r.Range(0.6f, 1f);
            float[] b = New(duration + 0.08f);
            int n = Samples(duration);
            Biquad a = Biquad.BandPass(r.Range(1450f, 1750f), 4f);
            Biquad c = Biquad.BandPass(r.Range(2900f, 3300f), 5f);
            Biquad hollow = Biquad.BandPass(r.Range(420f, 480f), 6f);
            double phase = 0;
            float rate = r.Range(35f, 55f);
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n;
                phase += 2.0 * Math.PI * rate / Rate;
                float flutter = 0.45f + 0.55f * (float)Math.Pow(Math.Max(0.0, Math.Sin(phase)), 2);
                float envelope = SmoothStep(0f, 0.06f, u) * (1f - SmoothStep(0.85f, 1f, u));
                float x = r.Noise();
                b[i] += (a.Process(x) * 0.8f + c.Process(x) * 0.5f + hollow.Process(x) * 0.3f) * flutter * envelope * 2.5f;
            }
            if (boba)
            {
                int pearls = r.Int(2, 5);
                for (int k = 0; k < pearls; k++)
                {
                    int at = Samples(r.Range(0.15f, duration * 0.9f));
                    Glide(b, at, 220f, 120f, 0.03f, 0.6f);
                    Thump(b, at, 300f, 0.02f, 0.3f, r);
                }
            }
            return Finish(b, 0.9f);
        }

        // A chopstick against a ceramic bowl, or a cup.
        private static float[] Ceramic(Rng r, float pitch, float decay)
        {
            float[] b = New(decay * 5f);
            Tick(b, 0, 3000f, 0.0008f, 0.4f, r);
            Modal(b, 0, pitch * r.Range(0.95f, 1.05f), decay, 0.45f);
            Modal(b, 0, pitch * 1.67f * r.Range(0.97f, 1.03f), decay * 0.58f, 0.25f);
            Modal(b, 0, pitch * 2.58f * r.Range(0.97f, 1.03f), decay * 0.33f, 0.15f);
            return Finish(b, 0.9f);
        }

        // A cup set back on its saucer: a porcelain clink and a small second bounce.
        private static float[] CupOnSaucer(Rng r)
        {
            float[] b = New(0.45f);
            float pitch = r.Range(3100f, 3500f);
            for (int k = 0; k < 2; k++)
            {
                int at = k == 0 ? 0 : Samples(r.Range(0.02f, 0.03f));
                float amp = k == 0 ? 1f : 0.4f;
                Tick(b, at, 3000f, 0.0008f, 0.35f * amp, r);
                Modal(b, at, pitch, 0.07f, 0.45f * amp);
                Modal(b, at, pitch * 1.63f, 0.045f, 0.25f * amp);
                Modal(b, at, pitch * 2.48f, 0.02f, 0.12f * amp);
            }
            return Finish(b, 0.9f);
        }

        // Wooden chopsticks meeting, twice.
        private static float[] Chopsticks(Rng r)
        {
            float[] b = New(0.2f);
            for (int k = 0; k < 2; k++)
            {
                int at = k == 0 ? 0 : Samples(r.Range(0.05f, 0.09f));
                float amp = k == 0 ? 1f : 0.75f;
                Tick(b, at, 1800f, 0.0008f, 0.3f * amp, r);
                Modal(b, at, r.Range(1100f, 1400f), 0.014f, 0.5f * amp);
                Modal(b, at, r.Range(2500f, 2900f), 0.008f, 0.3f * amp);
            }
            return Finish(b, 0.9f);
        }

        // Chewing: soft, low, rhythmic, a small wet smack between bites. Marshmallow is the same
        // gesture, stickier and slower.
        private static float[] Chew(Rng r, bool sticky)
        {
            int bites = r.Int(3, 6);
            float spacing = sticky ? r.Range(0.26f, 0.32f) : r.Range(0.2f, 0.25f);
            float[] b = New(bites * spacing + 0.2f);
            Biquad lp = Biquad.LowPass(sticky ? 450f : 650f, 0.7f);
            Biquad wet = Biquad.BandPass(800f, 2f);
            for (int k = 0; k < bites; k++)
            {
                int start = Samples(k * spacing);
                int n = Samples(0.12f);
                for (int i = 0; i < n && start + i < b.Length; i++)
                {
                    float u = i / (float)n;
                    float envelope = (float)Math.Sin(Math.PI * u);
                    float x = r.Noise();
                    b[start + i] += (lp.Process(x) * 1.6f + (sticky ? wet.Process(x) * 0.5f : 0f)) * envelope;
                }
                Tick(b, start + n, 1500f, 0.002f, 0.12f, r);
            }
            return Finish(b, 0.9f);
        }

        // Biting into watermelon: a dense crackle of rind and flesh, then the juice.
        private static float[] Crunch(Rng r)
        {
            float[] b = New(0.45f);
            int crackle = Samples(0.14f);
            for (int i = 0; i < crackle; i++)
                if (r.Next() < 900f / Rate)
                    Tick(b, i, 1500f, 0.0006f, r.Range(0.2f, 0.6f) * (float)Math.Exp(-i / (float)Samples(0.06f)), r);
            Biquad juice = Biquad.BandPass(1000f, 0.8f);
            int n = Samples(0.25f);
            for (int i = 0; i < n; i++)
                b[i] += juice.Process(r.Noise()) * (float)Math.Exp(-i / (float)Samples(0.08f)) * 0.35f;
            Thump(b, 0, 300f, 0.02f, 0.3f, r);
            return Finish(b, 0.9f);
        }

        // ------------------------------------------------------------------
        // Chores
        // ------------------------------------------------------------------

        // A soft swish of cloth - the iron gliding across it.
        private static float[] Swish(Rng r, float minLength, float maxLength, float lowPass, float highPass)
        {
            float duration = r.Range(minLength, maxLength);
            float[] b = New(duration + 0.05f);
            Biquad lp = Biquad.LowPass(lowPass, 0.7f);
            Biquad hp = Biquad.HighPass(highPass, 0.7f);
            int n = Samples(duration);
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n;
                b[i] += lp.Process(hp.Process(r.Noise())) * (float)Math.Sin(Math.PI * u);
            }
            return Finish(b, 0.9f);
        }

        // A puff of steam from the iron.
        private static float[] Steam(Rng r)
        {
            float duration = r.Range(0.6f, 1f);
            float[] b = New(duration + 0.05f);
            Biquad hp = Biquad.HighPass(2500f, 0.7f);
            Biquad lp = Biquad.LowPass(9000f, 0.7f);
            int n = Samples(duration);
            double phase = 0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                phase += 2.0 * Math.PI * 12.0 / Rate;
                float envelope = SmoothStep(0f, 0.03f, t) * (t > duration - 0.35f ? (duration - t) / 0.35f : 1f);
                float flutter = 1f + 0.15f * (float)Math.Sin(phase);
                b[i] += lp.Process(hp.Process(r.Noise())) * envelope * flutter;
            }
            return Finish(b, 0.9f);
        }

        // A vacuum cleaner, as a seamless four-second loop: the motor's harmonics with a slow
        // wander in them, the rush of air, and a thin fan whine on top. Every periodic part fits a
        // whole number of cycles into the loop, and the noise is cross-faded across the seam.
        private static float[] VacuumLoop(Rng r)
        {
            const float length = 4f;
            const float fade = 0.5f;
            float[] raw = New(length + fade);
            Biquad bp = Biquad.BandPass(1300f, 0.5f);
            Biquad lp = Biquad.LowPass(4500f, 0.7f);
            for (int i = 0; i < raw.Length; i++)
            {
                double t = i / (double)Rate;
                double wander = 1.0 + 0.003 * Math.Sin(2 * Math.PI * 0.25 * t);
                double motor = 0;
                for (int h = 1; h <= 8; h++)
                    motor += Math.Sin(2 * Math.PI * 190.0 * h * t * wander) / h;
                float air = lp.Process(bp.Process(r.Noise()));
                raw[i] = (float)(motor * 0.35 + Math.Sin(2 * Math.PI * 1520.0 * t) * 0.06) + air * 1.6f;
            }
            return Finish(CrossfadeLoop(raw, length, fade), 0.9f);
        }

        // A broom stroke: a bright scratch of bristles with their crackle through it.
        private static float[] Broom(Rng r)
        {
            float duration = r.Range(0.3f, 0.5f);
            float[] b = New(duration + 0.05f);
            Biquad bp = Biquad.BandPass(r.Range(2800f, 3600f), 0.55f);
            Biquad hp = Biquad.HighPass(900f, 0.7f);
            int n = Samples(duration);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float envelope = SmoothStep(0f, 0.06f, t) * (float)Math.Exp(-Math.Max(0f, t - 0.06f) * 5f);
                b[i] += hp.Process(bp.Process(r.Noise())) * envelope;
                if (r.Next() < 350f / Rate)
                    Tick(b, i, 3000f, 0.0005f, 0.3f * envelope, r);
            }
            return Finish(b, 0.9f);
        }

        // ------------------------------------------------------------------
        // Exercise and rest
        // ------------------------------------------------------------------

        // A dumbbell set down: the ring of iron plates.
        private static float[] Clank(Rng r)
        {
            float[] b = New(0.9f);
            Tick(b, 0, 200f, 0.002f, 0.7f, r);
            float[] partials = { 440f, 1180f, 2260f, 3510f, 5020f };
            float[] decays = { 0.35f, 0.25f, 0.18f, 0.12f, 0.08f };
            float[] amps = { 0.45f, 0.35f, 0.25f, 0.18f, 0.1f };
            for (int k = 0; k < partials.Length; k++)
                Modal(b, 0, partials[k] * r.Range(0.94f, 1.06f), decays[k], amps[k]);
            Thump(b, 0, 200f, 0.02f, 0.4f, r);
            return Finish(b, 0.9f);
        }

        // A breath out with effort.
        private static float[] Exhale(Rng r)
        {
            float duration = r.Range(0.35f, 0.6f);
            float[] b = New(duration + 0.05f);
            Biquad bp = Biquad.BandPass(r.Range(700f, 1000f), 0.7f);
            Biquad lp = Biquad.LowPass(2600f, 0.7f);
            int n = Samples(duration);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float envelope = SmoothStep(0f, 0.05f, t) * (float)Math.Exp(-Math.Max(0f, t - 0.05f) * 4f);
                b[i] += lp.Process(bp.Process(r.Noise())) * envelope;
            }
            return Finish(b, 0.9f);
        }

        // A turn of the rope: its whoosh past, then the feet landing.
        private static float[] Rope(Rng r)
        {
            float[] b = New(0.3f);
            Biquad bp = new Biquad();
            int n = Samples(0.09f);
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n;
                if ((i & 31) == 0)
                    bp.SetBandPass(Lerp(700f, 2600f, u), 1.2f);
                b[i] += bp.Process(r.Noise()) * (float)Math.Sin(Math.PI * u);
            }
            int land = Samples(r.Range(0.1f, 0.13f));
            Thump(b, land, 170f, 0.025f, 0.6f, r);
            Tick(b, land, 1500f, 0.001f, 0.15f, r);
            return Finish(b, 0.9f);
        }

        // A dance step: a sneaker on the floor, now and then a squeak.
        private static float[] Step(Rng r, bool squeak)
        {
            float[] b = New(0.1f);
            Thump(b, 0, 260f, 0.018f, 0.6f, r);
            Tick(b, 0, 1200f, 0.001f, 0.2f, r);
            if (squeak)
                Glide(b, Samples(0.005f), r.Range(2200f, 2400f), r.Range(2600f, 2800f), 0.04f, 0.12f);
            return Finish(b, 0.9f);
        }

        // A treadmill, as a seamless three-second loop: the belt's whirr over the rollers, a quiet
        // motor under it, and the footfalls - eight to the loop, so the stride runs on unbroken
        // across the seam. (The first version was nearly all motor hum below 500 Hz: a drone that
        // buried the steps.)
        private static float[] TreadmillLoop(Rng r)
        {
            const float length = 3f;
            const float fade = 0.4f;
            float[] raw = New(length + fade);
            Biquad rattle = Biquad.LowPass(700f, 0.7f);
            Biquad whirr = Biquad.BandPass(1800f, 0.6f);
            for (int i = 0; i < raw.Length; i++)
            {
                double t = i / (double)Rate;
                double hum = Math.Sin(2 * Math.PI * 95 * t) + 0.4 * Math.Sin(2 * Math.PI * 190 * t) +
                    0.2 * Math.Sin(2 * Math.PI * 285 * t);
                float x = r.Noise();
                float roll = rattle.Process(x) * (0.5f + 0.5f * (float)Math.Sin(2 * Math.PI * 12 * t));
                raw[i] = (float)hum * 0.06f + roll * 0.5f + whirr.Process(x) * 0.45f;
            }
            for (int k = 0; k < 10; k++)
            {
                int at = Samples(k * 0.375f);
                if (at >= raw.Length)
                    break;
                Thump(raw, at, 180f, 0.035f, 0.9f, r);
                Tick(raw, at, 1500f, 0.003f, 0.3f, r);
            }
            return Finish(CrossfadeLoop(raw, length, fade), 0.9f);
        }

        // One slow breath: in, a pause, out. Meditation is long and even; sleep is shorter and
        // deeper.
        private static float[] Breath(Rng r, float inhale, float hold, float exhale, float inColour, float outColour)
        {
            float[] b = New(inhale + hold + exhale + 0.1f);
            Biquad lpIn = Biquad.LowPass(inColour, 0.7f);
            Biquad lpOut = Biquad.LowPass(outColour, 0.7f);
            Biquad air = Biquad.BandPass(1200f, 0.4f);
            int inN = Samples(inhale);
            for (int i = 0; i < inN; i++)
            {
                float u = i / (float)inN;
                b[i] += air.Process(lpIn.Process(r.Noise())) * Sq((float)Math.Sin(Math.PI * u)) * 0.5f;
            }
            int outStart = Samples(inhale + hold);
            int outN = Samples(exhale);
            for (int i = 0; i < outN; i++)
            {
                float u = i / (float)outN;
                b[outStart + i] += lpOut.Process(r.Noise()) * Sq((float)Math.Sin(Math.PI * u)) * 0.7f;
            }
            return Finish(b, 0.9f);
        }

        // A small snore: a slow buzz of pulses through a throaty formant, swelling and fading.
        private static float[] Snore(Rng r)
        {
            float duration = r.Range(0.8f, 1.1f);
            float[] b = New(duration + 0.05f);
            Biquad lp = Biquad.LowPass(450f, 0.7f);
            Biquad formant = Biquad.BandPass(700f, 2f);
            Biquad breath = Biquad.LowPass(600f, 0.7f);
            float pulseRate = r.Range(60f, 80f);
            double phase = 0;
            float pulse = 0f;
            int n = Samples(duration);
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n;
                double before = phase;
                phase += pulseRate / Rate;
                if (Math.Floor(before) != Math.Floor(phase))
                    pulse = 1f;
                pulse *= 0.93f;
                float envelope = (float)Math.Sin(Math.PI * u);
                float voiced = lp.Process(pulse + r.Noise() * 0.1f);
                b[i] += (formant.Process(voiced) * 2f + voiced * 0.6f + breath.Process(r.Noise()) * 0.3f) * envelope;
            }
            return Finish(b, 0.9f);
        }

        // ------------------------------------------------------------------
        // Building blocks
        // ------------------------------------------------------------------

        private sealed class Rng
        {
            private readonly Random _random;
            public Rng(int seed) { _random = new Random(seed); }
            public float Next() { return (float)_random.NextDouble(); }
            public float Range(float a, float b) { return a + (b - a) * (float)_random.NextDouble(); }
            public int Int(int minInclusive, int maxExclusive) { return _random.Next(minInclusive, maxExclusive); }
            public float Noise() { return (float)_random.NextDouble() * 2f - 1f; }
        }

        // RBJ biquad. A class, not a struct, so a filter swept by retuning it keeps its state.
        private sealed class Biquad
        {
            private float _b0, _b1, _b2, _a1, _a2, _z1, _z2;

            public static Biquad LowPass(float frequency, float q)
            {
                Biquad f = new Biquad();
                f.Set(0, frequency, q);
                return f;
            }

            public static Biquad HighPass(float frequency, float q)
            {
                Biquad f = new Biquad();
                f.Set(1, frequency, q);
                return f;
            }

            public static Biquad BandPass(float frequency, float q)
            {
                Biquad f = new Biquad();
                f.Set(2, frequency, q);
                return f;
            }

            public void SetBandPass(float frequency, float q)
            {
                Set(2, frequency, q);
            }

            private void Set(int kind, float frequency, float q)
            {
                double w = 2 * Math.PI * Math.Min(frequency, Rate * 0.45f) / Rate;
                double cos = Math.Cos(w);
                double alpha = Math.Sin(w) / (2 * q);
                double a0 = 1 + alpha;
                double b0, b1, b2;
                if (kind == 0)
                {
                    b0 = (1 - cos) / 2; b1 = 1 - cos; b2 = (1 - cos) / 2;
                }
                else if (kind == 1)
                {
                    b0 = (1 + cos) / 2; b1 = -(1 + cos); b2 = (1 + cos) / 2;
                }
                else
                {
                    b0 = alpha; b1 = 0; b2 = -alpha;
                }
                _b0 = (float)(b0 / a0);
                _b1 = (float)(b1 / a0);
                _b2 = (float)(b2 / a0);
                _a1 = (float)(-2 * cos / a0);
                _a2 = (float)((1 - alpha) / a0);
            }

            public float Process(float x)
            {
                float y = _b0 * x + _z1;
                _z1 = _b1 * x - _a1 * y + _z2;
                _z2 = _b2 * x - _a2 * y;
                return y;
            }
        }

        private static float[] New(float seconds)
        {
            return new float[Math.Max(1, Samples(seconds))];
        }

        private static int Samples(float seconds)
        {
            return (int)(seconds * Rate);
        }

        // A struck resonance: a sine at the given pitch, decaying exponentially.
        private static void Modal(float[] b, int at, float frequency, float decay, float amp)
        {
            int n = Math.Min(b.Length - at, Samples(decay * 6f));
            double w = 2 * Math.PI * frequency / Rate;
            for (int i = 0; i < n; i++)
                b[at + i] += amp * (float)(Math.Exp(-i / (decay * Rate)) * Math.Sin(w * i));
        }

        // A short burst of bright noise: the contact of one hard thing with another.
        private static void Tick(float[] b, int at, float highPass, float length, float amp, Rng r)
        {
            Biquad hp = Biquad.HighPass(highPass, 0.7f);
            int n = Math.Min(b.Length - at, Samples(length * 5f));
            for (int i = 0; i < n; i++)
                b[at + i] += hp.Process(r.Noise()) * amp * (float)Math.Exp(-i / (length * Rate));
        }

        // A short burst of dull noise: weight landing on something.
        private static void Thump(float[] b, int at, float lowPass, float length, float amp, Rng r)
        {
            Biquad lp = Biquad.LowPass(lowPass, 0.7f);
            int n = Math.Min(b.Length - at, Samples(length * 5f));
            for (int i = 0; i < n; i++)
                b[at + i] += lp.Process(r.Noise()) * amp * 3f * (float)Math.Exp(-i / (length * Rate));
        }

        // A tiny wet pop: a sine rising in pitch as it decays.
        private static void Blip(float[] b, int at, float frequency, float length, float amp)
        {
            int n = Math.Min(b.Length - at, Samples(length));
            double phase = 0;
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n;
                phase += 2 * Math.PI * frequency * (1 + u * 0.6f) / Rate;
                b[at + i] += amp * (float)Math.Sin(phase) * (1f - u) * (1f - u);
            }
        }

        // A sine gliding from one pitch to another, fading out: a thup, a squeak.
        private static void Glide(float[] b, int at, float from, float to, float length, float amp)
        {
            int n = Math.Min(b.Length - at, Samples(length));
            double phase = 0;
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n;
                phase += 2 * Math.PI * Lerp(from, to, u) / Rate;
                b[at + i] += amp * (float)Math.Sin(phase) * (float)Math.Sin(Math.PI * Math.Min(1f, u * 4f) * 0.5) * (1f - u);
            }
        }

        // A short band of noise rising and falling: a swipe, a rustle of yarn.
        private static void Swirl(float[] b, int at, float length, float centre, float q, float amp, Rng r)
        {
            Biquad bp = Biquad.BandPass(centre, q);
            int n = Math.Min(b.Length - at, Samples(length));
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n;
                b[at + i] += bp.Process(r.Noise()) * amp * 2f * Sq((float)Math.Sin(Math.PI * u));
            }
        }

        private static void Mix(float[] into, float[] clip, int at, float gain)
        {
            int n = Math.Min(clip.Length, into.Length - at);
            for (int i = 0; i < n; i++)
                into[at + i] += clip[i] * gain;
        }

        // Folds the tail past `length` back over the start with an equal-power cross-fade, so the
        // clip loops without a click or a jump in the noise.
        private static float[] CrossfadeLoop(float[] raw, float length, float fade)
        {
            int n = Samples(length);
            int f = Samples(fade);
            float[] loop = new float[n];
            Array.Copy(raw, loop, n);
            for (int i = 0; i < f && n + i < raw.Length; i++)
            {
                float u = i / (float)f;
                float fadeIn = (float)Math.Sin(u * Math.PI * 0.5);
                float fadeOut = (float)Math.Cos(u * Math.PI * 0.5);
                loop[i] = raw[i] * fadeIn + raw[n + i] * fadeOut;
            }
            return loop;
        }

        // Every clip leaves here the same way: DC removed, the edges faded so nothing clicks, and
        // scaled to the same peak - which is what lets them sit together at one volume setting.
        private static float[] Finish(float[] b, float peak)
        {
            Biquad dc = Biquad.HighPass(25f, 0.7f);
            for (int i = 0; i < b.Length; i++)
                b[i] = dc.Process(b[i]);
            int fadeIn = Math.Min(b.Length / 4, Samples(0.001f));
            for (int i = 0; i < fadeIn; i++)
                b[i] *= i / (float)fadeIn;
            int fadeOut = Math.Min(b.Length / 4, Samples(0.006f));
            for (int i = 0; i < fadeOut; i++)
                b[b.Length - 1 - i] *= i / (float)fadeOut;
            float max = 0f;
            for (int i = 0; i < b.Length; i++)
                max = Math.Max(max, Math.Abs(b[i]));
            if (max > 1e-6f)
            {
                float scale = peak / max;
                for (int i = 0; i < b.Length; i++)
                    b[i] *= scale;
            }
            return b;
        }

        private static float Lerp(float a, float b, float t) { return a + (b - a) * t; }
        private static float Sq(float x) { return x * x; }
        private static float Clamp(float x, float lo, float hi) { return x < lo ? lo : (x > hi ? hi : x); }

        private static float SmoothStep(float edge0, float edge1, float x)
        {
            if (edge1 <= edge0)
                return x >= edge1 ? 1f : 0f;
            float t = Clamp((x - edge0) / (edge1 - edge0), 0f, 1f);
            return t * t * (3f - 2f * t);
        }
    }
}
