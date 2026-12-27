using System;
using System.Globalization;
using System.Text;

namespace DoiLacHong.Core
{
    /// <summary>Progress and settings. Stored as one line of key=value pairs.</summary>
    public sealed class SaveData
    {
        public const int StarClear = 1, StarVillagers = 2, StarNoRevive = 4;

        public int Coins;
        public readonly int[] Stars = new int[Levels.Count];
        public int GearOwned, GearWorn;               // one bit for each entry of Defs.Gears
        public readonly int[] Ranks = new int[3];     // gun, grenade, skill
        public int Language = -1;                     // -1: follow the phone
        public bool Music = true, Sound = true, Shake = true;
        public int HoldIndex = 1;

        public bool Unlocked(int level) => level == 0 || (Stars[level - 1] & StarClear) != 0;
        public bool Wears(Gear g) => (GearWorn & (1 << (int)g)) != 0;
        public bool Owns(Gear g) => (GearOwned & (1 << (int)g)) != 0;

        public string Write()
        {
            var b = new StringBuilder();
            b.Append("v=1;coins=").Append(Coins).Append(";stars=").Append(string.Join(",", Stars));
            b.Append(";owned=").Append(GearOwned).Append(";worn=").Append(GearWorn).Append(";ranks=").Append(string.Join(",", Ranks));
            b.Append(";lang=").Append(Language).Append(";music=").Append(Music ? 1 : 0).Append(";sound=").Append(Sound ? 1 : 0);
            b.Append(";shake=").Append(Shake ? 1 : 0).Append(";hold=").Append(HoldIndex);
            return b.ToString();
        }

        /// <summary>Reads what it can. A missing or damaged value keeps its default.</summary>
        public static SaveData Read(string text)
        {
            var s = new SaveData();
            foreach (var part in (text ?? "").Split(';'))
            {
                int i = part.IndexOf('=');
                if (i <= 0) continue;
                string k = part.Substring(0, i), v = part.Substring(i + 1);
                int n = Int(v, int.MinValue);
                switch (k)
                {
                    case "stars": Fill(s.Stars, v, 7); break;
                    case "ranks": Fill(s.Ranks, v, Defs.MaxRank); break;
                    case "coins": if (n >= 0) s.Coins = n; break;
                    case "owned": if (n >= 0) s.GearOwned = n & 255; break;
                    case "worn": if (n >= 0) s.GearWorn = n & 255; break;
                    case "lang": if (n >= -1 && n <= 1) s.Language = n; break;
                    case "music": s.Music = n != 0; break;
                    case "sound": s.Sound = n != 0; break;
                    case "shake": s.Shake = n != 0; break;
                    case "hold": if (n >= 0 && n < Defs.HoldTimes.Length) s.HoldIndex = n; break;
                }
            }
            s.GearWorn &= s.GearOwned;
            return s;
        }

        static int Int(string v, int fallback) =>
            int.TryParse(v, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var n) ? n : fallback;

        static void Fill(int[] to, string v, int max)
        {
            var p = v.Split(',');
            for (int i = 0; i < to.Length && i < p.Length; i++) to[i] = Math.Min(max, Math.Max(0, Int(p[i], 0)));
        }
    }
}
