using System.Collections.Generic;
using Android.Content;
using Android.Media;
using Android.OS;

namespace DoiLacHong.Preview
{
    /// <summary>Same volumes and rules as Assets/Scripts/Unity/Sound.cs.</summary>
    sealed class Sound
    {
        // everything not listed plays at .8
        static readonly Dictionary<string, float> Volumes = new Dictionary<string, float>
        {
            { "shoot", .28f }, { "arrow", .45f }, { "flame", .3f }, { "hit", .3f }, { "heavy", .5f }, { "thunder", .4f },
            { "launch", .5f }, { "coin", .4f }, { "jump", .45f }, { "jump2", .45f }, { "clink", .4f }, { "boom", .6f }
        };

        readonly Context context;
        readonly SoundPool effects;
        readonly MediaPlayer music = new MediaPlayer();
        readonly Dictionary<string, int> clips = new Dictionary<string, int>();
        readonly Dictionary<string, long> last = new Dictionary<string, long>();
        string loaded;
        float volume = -1;
        bool sounding;

        public Sound(Context context)
        {
            this.context = context;
            var kind = new AudioAttributes.Builder().SetUsage(AudioUsageKind.Game).SetContentType(AudioContentType.Music).Build();
            effects = new SoundPool.Builder().SetMaxStreams(12).SetAudioAttributes(kind).Build();
            music.SetAudioAttributes(kind);
            foreach (var f in context.Assets.List("Audio"))
            {
                if (!f.EndsWith(".wav")) continue;
                using var d = context.Assets.OpenFd("Audio/" + f);
                clips[f.Substring(0, f.Length - 4)] = effects.Load(d, 1);
            }
        }

        public void Play(List<string> names, bool on)
        {
            if (!on) return;
            long now = SystemClock.UptimeMillis();
            foreach (var n in names)
            {
                if (last.TryGetValue(n, out var t) && now - t < 50) continue;
                last[n] = now;
                if (!clips.TryGetValue(n, out var c)) continue;
                float v = Volumes.TryGetValue(n, out var w) ? w : .8f;
                effects.Play(c, v, v, 1, 0, 1);
            }
        }

        public void PlayMusic(string name, bool on, float wanted)
        {
            if (!on)
            {
                Silence();
                return;
            }
            if (loaded != name)
            {
                loaded = name;
                music.Reset();
                using (var d = context.Assets.OpenFd("Audio/" + name + ".ogg")) music.SetDataSource(d.FileDescriptor, d.StartOffset, d.Length);
                music.Looping = true;
                music.Prepare();
                sounding = false;
                volume = -1;
            }
            if (volume != wanted)
            {
                volume = wanted;
                music.SetVolume(wanted, wanted);
            }
            if (sounding) return;
            sounding = true;
            music.Start();
        }

        public void Silence()
        {
            if (sounding) music.Pause();
            sounding = false;
        }

        public void Release()
        {
            music.Release();
            effects.Release();
        }
    }
}
