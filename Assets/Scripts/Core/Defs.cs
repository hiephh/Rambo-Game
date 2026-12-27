namespace DoiLacHong.Core
{
    public enum Weapon { Basic, Rapid, Shot, Tube, Bow, Fire, Phao, Sam }
    public enum Gear { Hat, Armor, Shield, Gloves, Shoes, Basket, Watch, Kite }
    public enum ShotKind { Bullet, Pellet, Rocket, Arrow, Flame, Firework, Spark, Spirit, Shell }

    public sealed class WeaponDef
    {
        public string Key;          // sprite and text name
        public int Ammo;            // 0: no limit
        public float Interval;      // seconds between shots
        public float Damage;
        public float Range;
        public float Speed;
        public float Spread;        // radians
        public int Count = 1;       // projectiles in one shot
        public ShotKind Shot;
        public string Sound;
    }

    public sealed class GearDef
    {
        public string Key;
        public int Price;
    }

    /// <summary>All balance numbers in one place.</summary>
    public static class Defs
    {
        public const float RunSpeed = 120, Gravity = 900, JumpSpeed = 336, DoubleJumpSpeed = 310;
        public const int Hearts = 5, MaxGrenades = 5, StartGrenades = 3, Revives = 2, MountHearts = 5;
        public const float SafeTime = 1.5f;       // no damage after a hit
        public const float DuckHeight = 24, StandHeight = 42;
        public const float SlashDamage = 3, GrenadeDamage = 7, SkillDamage = 8;
        public const int MaxRank = 5;
        public const float RankBonus = .08f;
        public static readonly float[] HoldTimes = { .14f, .18f, .25f };
        public static readonly int[] RankPrices = { 60, 100, 150, 220, 300 };
        public static readonly string[] RankKeys = { "u_gun", "u_nade", "u_skill" };
        public static readonly string[] RankIcons = { "W_basic", "i_nade", "W_bow" };

        public static readonly WeaponDef[] Weapons =
        {
            new WeaponDef { Key = "basic", Interval = .25f, Damage = 1, Range = 330, Speed = 460, Shot = ShotKind.Bullet, Sound = "shoot" },
            new WeaponDef { Key = "rapid", Ammo = 150, Interval = .083f, Damage = .6f, Range = 340, Speed = 500, Spread = .07f, Shot = ShotKind.Bullet, Sound = "shoot" },
            new WeaponDef { Key = "shot", Ammo = 25, Interval = .62f, Damage = 1.25f, Range = 170, Speed = 430, Spread = .36f, Count = 5, Shot = ShotKind.Pellet, Sound = "heavy" },
            new WeaponDef { Key = "tube", Ammo = 15, Interval = .72f, Damage = 6, Range = 340, Speed = 250, Shot = ShotKind.Rocket, Sound = "launch" },
            new WeaponDef { Key = "bow", Ammo = 40, Interval = .42f, Damage = 2.6f, Range = 360, Speed = 520, Shot = ShotKind.Arrow, Sound = "arrow" },
            new WeaponDef { Key = "fire", Ammo = 100, Interval = .08f, Damage = .8f, Range = 130, Speed = 260, Spread = .16f, Shot = ShotKind.Flame, Sound = "flame" },
            new WeaponDef { Key = "phao", Ammo = 20, Interval = .8f, Damage = 1.6f, Range = 330, Speed = 300, Shot = ShotKind.Firework, Sound = "launch" },
            new WeaponDef { Key = "sam", Ammo = 60, Interval = .36f, Damage = 2.4f, Range = 240, Shot = ShotKind.Spark, Sound = "thunder" },
        };

        public static readonly GearDef[] Gears =
        {
            new GearDef { Key = "g_non", Price = 120 },
            new GearDef { Key = "g_giap", Price = 200 },
            new GearDef { Key = "g_khien", Price = 260 },
            new GearDef { Key = "g_gang", Price = 100 },
            new GearDef { Key = "g_giay", Price = 140 },
            new GearDef { Key = "g_gui", Price = 120 },
            new GearDef { Key = "g_dh", Price = 160 },
            new GearDef { Key = "g_dieu", Price = 180 },
        };
    }
}
