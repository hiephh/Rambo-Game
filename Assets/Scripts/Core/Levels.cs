using System;
using System.Collections.Generic;
using System.Globalization;

namespace DoiLacHong.Core
{
    public enum EnemyKind { Trooper, Shield, Toad, Dragonfly }
    public enum PickupKind { Coin, Crate, Heart, Grenade, Skill }

    public struct Span { public float X0, X1, Y; }
    public struct EnemySpawn { public EnemyKind Kind; public float X, Y; }
    public struct PickupSpawn { public PickupKind Kind; public Weapon Weapon; public float X, Y; }
    public struct VillagerSpawn { public float X, Y; }
    public struct Prop { public string Sprite; public float X, Y; }
    public struct Hint { public string Key; public bool Hold; public float X0, X1; }
    public sealed class Arena { public float X, Width; public string[] Waves; }

    public sealed class Level
    {
        public int Index;
        public string Ground = "gnd", Music = "music_a";
        public uint Water = 0x6CC8DEFF;
        public float Length, Checkpoint, Finish, MountX = -1;
        public readonly List<Span> Grounds = new List<Span>();
        public readonly List<Span> Platforms = new List<Span>();
        public readonly List<EnemySpawn> Enemies = new List<EnemySpawn>();
        public readonly List<PickupSpawn> Pickups = new List<PickupSpawn>();
        public readonly List<VillagerSpawn> Villagers = new List<VillagerSpawn>();
        public readonly List<Prop> Props = new List<Prop>();
        public readonly List<Hint> Hints = new List<Hint>();
        public readonly List<Arena> Arenas = new List<Arena>();
    }

    /// <summary>
    /// Levels are written as a row of ground sections and gaps, measured in cells of 48 units.
    /// A section lists what stands on it:  name:argument@cell^height*length
    ///   trooper shield toad fly            enemies (fly: 150 above ground when no height is given)
    ///   crate:rapid  heart  nade  skill    pickups
    ///   coins*5  arc*6                     a row of coins, or an arch over a gap
    ///   plat@3^70*4                        a bamboo platform, 70 above the ground, 4 cells long
    ///   vil                                a villager to save
    ///   save  end  mount                   checkpoint, end of the level, Iron Buffalo
    ///   hint:hint_jump*5   hold:hint_duck*5   a hint that shows while the hero runs through it
    /// Anything else is scenery and names a sprite.
    /// </summary>
    public static class Levels
    {
        public const int Count = 4;
        public const float Cell = 48, GroundY = 288;
        public const int ArenaCells = 19;         // wider than the widest view

        public static Level Build(int index)
        {
            switch (index)
            {
                case 0: return Gate();
                case 1: return Fields();
                case 2: return Bamboo();
                default: return Buffalo();
            }
        }

        static Level Gate()
        {
            var b = new Builder(0, "gnd", "music_a");
            b.Flat(13, "bigtree@1 sprig@3 flowerp@4.4 hint:hint_auto@3*6 coins@6*4 flowerw@9 hint:hint_jump@9.5*4 sprig@11");
            b.Gap(1, "arc*6");
            b.Flat(13, "sprig@1 bam0@2 flowerp@3 trooper@8 coins@4*3 sprig@7 vil@11 hint:hint_jump@10*3");
            b.Gap(1, "arc*6");
            b.Flat(16, "flowerw@1 bigtree@4 trooper@6 crate:rapid@3 coins@8*4 trooper@11 sprig@12 flowerp@14");
            b.Gap(1, "arc*6");
            b.Flat(15, "hay@2 toad@7 sprig@5 coins@8*5 nade@10 bam1@11 bam0@11.7 trooper@12 flowerw@13");
            b.Gap(1, "arc*6");
            b.Flat(14, "gate@6 save@3 crate:shot@5 flowerp@2 sprig@9 trooper@9 trooper@11 vil@13");
            b.Gap(1, "arc*6");
            b.Flat(12, "sprig@1 plat@4^66*4 coins@4.4^66*4 toad@8 bigtree@9 heart@6 flowerw@11");
            b.Gap(1, "arc*6");
            b.Arena("trooper>", "trooper> trooper>", "toad> trooper<");
            b.Flat(16, "sprig@2 flowerp@3 coins@2*6 vil@7 bigtree@9 end@11 bam2@13 bam1@14");
            return b.Done();
        }

        static Level Fields()
        {
            var b = new Builder(1, "gnd", "music_b");
            b.Flat(15, "scare@4 sprig@2 coins@4*4 hold:hint_duck@6*6 trooper@12 flowerw@9 hay@13");
            b.Gap(1, "arc*6");
            b.Flat(15, "sprig@1 vil@4 crate:rapid@6 trooper@10 flowerp@8 hay@9 trooper@13 coins@7*4");
            b.Gap(1, "arc*6");
            b.Flat(18, "hold:hint_bomb@2*6 scare@6 fly@9 coins@5*4 sprig@10 flowerw@12 fly@16 nade@13");
            b.Gap(1, "arc*6");
            b.Flat(16, "hay@2 plat@3^66*5 coins@3.5^66*5 trooper@10 heart@8 toad@13 sprig@14 flowerp@11");
            b.Gap(2, "arc*8");
            b.Flat(15, "save@3 crate:tube@5 scare@8 trooper@9 trooper@11 sprig@6 vil@13 hay@12");
            b.Gap(1, "arc*6");
            b.Flat(17, "fly@6 coins@4*5 trooper@10 sprig@9 flowerw@7 fly@14 nothan@12 hay@15");
            b.Gap(1, "arc*6");
            b.Flat(14, "plat@4^66*4 vil@6^66 toad@8 scare@10 coins@9*4 crate:fire@12 sprig@13");
            b.Arena("trooper< trooper>", "fly> trooper>", "toad< toad> trooper>");
            b.Flat(16, "scare@3 coins@2*8 hay@7 sprig@5 end@11 bigtree@13");
            return b.Done();
        }

        static Level Bamboo()
        {
            var b = new Builder(2, "gnb", "music_a");
            b.Flat(13, "sprig@2 flowerp@4 coins@3*4 hint:hint_double@6*6 plat@8^98*4 coins@8.4^98*4 sprig@11");
            b.Gap(2, "arc*8");
            b.Flat(16, "sprig@1 trooper@7 crate:bow@4 flowerw@6 hint:hint_shield@8*5 shield@13 bam1@10");
            b.Gap(1, "arc*6");
            b.Flat(17, "plat@2^66*4 plat@7^110*4 vil@9^110 coins@2.5^66*4 trooper@9 flowerp@12 nade@13 trooper@14 bam0@15");
            b.Gap(2, "arc*8");
            b.Flat(15, "sprig@2 shield@8 trooper@11 crate:shot@4 heart@13 flowerw@9 bam2@6");
            b.Gap(1, "arc*6");
            b.Flat(15, "save@3 crate:sam@5 toad@9 toad@11 sprig@7 coins@6*5 flowerp@13");
            b.Gap(2, "arc*8");
            b.Flat(18, "plat@3^66*3 plat@7^66*3 plat@11^110*4 vil@13^110 trooper@8^66 shield@12 coins@3.5^66*3 coins@11.4^110*3 nothan@6 sprig@15");
            b.Gap(1, "arc*6");
            b.Flat(15, "fly@8 trooper@10 vil@5 flowerw@4 nade@6 coins@7*5 sprig@12 crate:phao@13");
            b.Arena("trooper> trooper<", "shield> trooper>", "shield< toad> trooper>", "fly> trooper< trooper>");
            b.Flat(16, "sprig@2 coins@2*8 flowerp@6 end@11 bam2@13 bam1@14");
            return b.Done();
        }

        static Level Buffalo()
        {
            var b = new Builder(3, "gnd", "music_b") { Water = 0x8AD4E0FF };
            b.Flat(18, "sprig@2 trooper@6 coins@3*3 mount@10 hint:hint_mount@9.5*7 flowerw@8 coins@12*5 hay@15");
            b.Gap(1, "arc*6");
            b.Flat(18, "trooper@6 trooper@8 sprig@4 fly@13 coins@9*5 flowerp@11 toad@15");
            b.Gap(2, "arc*8");
            b.Flat(18, "vil@3 trooper@7 shield@9 heart@5 hay@6 coins@10*5 fly@15 sprig@14");
            b.Gap(1, "arc*6");
            b.Flat(20, "plat@4^66*4 coins@4.4^66*4 toad@8 toad@10 trooper@13 nade@15 crate:rapid@17 flowerw@11 scare@16");
            b.Gap(2, "arc*8");
            b.Flat(17, "save@3 crate:sam@5 heart@6 shield@10 trooper@12 trooper@14 sprig@8 hay@13");
            b.Gap(1, "arc*6");
            b.Flat(20, "fly@7 vil@9 trooper@11 fly@16 coins@5*6 flowerp@13 heart@17 sprig@18");
            b.Gap(2, "arc*8");
            b.Flat(18, "plat@4^66*4 vil@6^66 shield@9 toad@12 trooper@14 crate:phao@15 nothan@16 sprig@3");
            b.Arena("trooper> trooper> trooper<", "shield> toad< fly>", "trooper< trooper> toad>", "shield< shield> trooper> fly>");
            b.Flat(16, "coins@2*10 sprig@3 flowerw@8 end@11 bigtree@14");
            return b.Done();
        }

        sealed class Builder
        {
            readonly Level lv;
            float x;

            public uint Water { set => lv.Water = value; }

            public Builder(int index, string ground, string music)
            {
                lv = new Level { Index = index, Ground = ground, Music = music };
            }

            public void Flat(int cells, string content)
            {
                float x1 = x + cells * Cell;
                int n = lv.Grounds.Count;
                if (n > 0 && lv.Grounds[n - 1].X1 == x)
                {
                    var s = lv.Grounds[n - 1];
                    s.X1 = x1;
                    lv.Grounds[n - 1] = s;
                }
                else lv.Grounds.Add(new Span { X0 = x, X1 = x1, Y = GroundY });
                foreach (var token in content.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) Put(token);
                x = x1;
            }

            public void Gap(int cells, string content)
            {
                float w = cells * Cell;
                int n = int.Parse(content.Substring(content.IndexOf('*') + 1), CultureInfo.InvariantCulture);
                float h = cells == 1 ? 34 : 62, reach = w + 40;
                for (int i = 0; i < n; i++)
                {
                    float t = i / (n - 1f);
                    Coin(x - 20 + reach * t, GroundY - 34 - h * M.Sin(t * 3.1416f));
                }
                x += w;
            }

            public void Arena(params string[] waves)
            {
                lv.Arenas.Add(new Arena { X = x, Width = ArenaCells * Cell, Waves = waves });
                Flat(ArenaCells, "sprig@4 flowerp@8 sprig@12 flowerw@15");
            }

            public Level Done()
            {
                lv.Length = x;
                return lv;
            }

            void Coin(float cx, float cy) => lv.Pickups.Add(new PickupSpawn { Kind = PickupKind.Coin, X = cx, Y = cy });

            void Put(string token)
            {
                int at = token.IndexOf('@'), up = token.IndexOf('^'), star = token.IndexOf('*');
                string name = token.Substring(0, at), arg = "";
                int colon = name.IndexOf(':');
                if (colon > 0)
                {
                    arg = name.Substring(colon + 1);
                    name = name.Substring(0, colon);
                }
                int endAt = up > 0 ? up : star > 0 ? star : token.Length;
                float px = x + Num(token.Substring(at + 1, endAt - at - 1)) * Cell;
                float height = up > 0 ? Num(token.Substring(up + 1, (star > 0 ? star : token.Length) - up - 1)) : 0;
                float len = star > 0 ? Num(token.Substring(star + 1)) : 0;
                float y = GroundY - height;
                switch (name)
                {
                    case "trooper": Foe(EnemyKind.Trooper, px, y); break;
                    case "shield": Foe(EnemyKind.Shield, px, y); break;
                    case "toad": Foe(EnemyKind.Toad, px, y); break;
                    case "fly": Foe(EnemyKind.Dragonfly, px, GroundY - (height > 0 ? height : 150)); break;
                    case "crate":
                        lv.Pickups.Add(new PickupSpawn { Kind = PickupKind.Crate, Weapon = (Weapon)Enum.Parse(typeof(Weapon), arg, true), X = px, Y = y - 13 });
                        break;
                    case "heart": lv.Pickups.Add(new PickupSpawn { Kind = PickupKind.Heart, X = px, Y = y - 16 }); break;
                    case "nade": lv.Pickups.Add(new PickupSpawn { Kind = PickupKind.Grenade, X = px, Y = y - 16 }); break;
                    case "nothan": lv.Pickups.Add(new PickupSpawn { Kind = PickupKind.Skill, X = px, Y = y - 18 }); break;
                    case "coins":
                        for (int i = 0; i < len; i++) Coin(px + i * 18, y - 16);
                        break;
                    case "plat": lv.Platforms.Add(new Span { X0 = px, X1 = px + len * Cell, Y = y }); break;
                    case "vil": lv.Villagers.Add(new VillagerSpawn { X = px, Y = y }); break;
                    case "save": lv.Checkpoint = px; break;
                    case "end": lv.Finish = px; break;
                    case "mount": lv.MountX = px; break;
                    case "hint":
                    case "hold": lv.Hints.Add(new Hint { Key = arg, Hold = name == "hold", X0 = px, X1 = px + len * Cell }); break;
                    default: lv.Props.Add(new Prop { Sprite = name, X = px, Y = y }); break;
                }
            }

            void Foe(EnemyKind k, float px, float py) => lv.Enemies.Add(new EnemySpawn { Kind = k, X = px, Y = py });

            static float Num(string s) => float.Parse(s, CultureInfo.InvariantCulture);
        }
    }
}
