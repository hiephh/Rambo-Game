using System.Collections.Generic;
using UnityEngine;

namespace DoiLacHong.UnityApp
{
    sealed class Sound
    {
        // everything not listed plays at .8
        static readonly Dictionary<string, float> Volumes = new Dictionary<string, float>
        {
            { "shoot", .28f }, { "arrow", .45f }, { "flame", .3f }, { "hit", .3f }, { "heavy", .5f }, { "thunder", .4f },
            { "launch", .5f }, { "coin", .4f }, { "jump", .45f }, { "jump2", .45f }, { "clink", .4f }, { "boom", .6f }
        };

        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        readonly Dictionary<string, float> last = new Dictionary<string, float>();
        readonly AudioSource music, effects;
        string playing;

        public Sound(GameObject host)
        {
            music = host.AddComponent<AudioSource>();
            music.loop = true;
            music.playOnAwake = false;
            effects = host.AddComponent<AudioSource>();
            effects.playOnAwake = false;
            foreach (var c in Resources.LoadAll<AudioClip>("Audio")) clips[c.name] = c;
        }

        public void Play(List<string> names, bool on)
        {
            if (!on) return;
            foreach (var n in names)
            {
                if (last.TryGetValue(n, out var t) && Time.unscaledTime - t < .05f) continue;
                last[n] = Time.unscaledTime;
                if (clips.TryGetValue(n, out var c)) effects.PlayOneShot(c, Volumes.TryGetValue(n, out var v) ? v : .8f);
            }
        }

        public void PlayMusic(string name, bool on, float volume)
        {
            music.volume = volume;
            if (!on)
            {
                if (music.isPlaying) music.Pause();
                return;
            }
            if (playing != name)
            {
                playing = name;
                music.clip = clips.TryGetValue(name, out var c) ? c : null;
                music.Play();
            }
            else if (!music.isPlaying) music.Play();
        }
    }
}
