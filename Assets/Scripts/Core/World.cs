using System;
using System.Collections.Generic;

namespace DoiLacHong.Core
{
    public enum Outcome { Playing, Dead, Finished }

    public sealed class Enemy
    {
        public EnemyKind Kind;
        public float X, Y, Vx, Vy, Hp, Timer, Anim, Hurt, TurnTimer, BaseY, Windup;
        public int Dir = -1, Step;      // Dir: the way it faces
        public bool Awake, OnGround = true, Dead, FromArena;

        public float HalfW => Kind == EnemyKind.Dragonfly ? 17 : Kind == EnemyKind.Toad ? 14 : 9;
        public float Top => Kind == EnemyKind.Dragonfly ? Y - 10 : Kind == EnemyKind.Toad ? Y - 23 : Y - 43;
        public float Bottom => Kind == EnemyKind.Dragonfly ? Y + 7 : Y;
        public float AimY => Kind == EnemyKind.Dragonfly ? Y : Kind == EnemyKind.Toad ? Y - 11 : Y - 22;
        public bool Flying => Kind == EnemyKind.Dragonfly;
    }

    public sealed class Shot
    {
        public ShotKind Kind;
        public float X, Y, Vx, Vy, Damage, Life, Age;
        public int Tint;
        public bool Dead;
        public readonly List<Enemy> Hit = new List<Enemy>();
    }

    public sealed class Hazard           // enemy bullets and bombs
    {
        public bool Bomb, Dead;
        public float X, Y, Vx, Vy, Age;
    }

    public sealed class Nade { public float X, Y, Vx, Vy, Age; public bool Dead; }

    public sealed class Pickup
    {
        public PickupKind Kind;
        public Weapon Weapon;
        public float X, Y, Vx, Vy, Age;
        public bool Loose, Dead;         // Loose: dropped by an enemy, flies to the hero
    }

    public sealed class Villager { public float X, Y, Age; public bool Saved; public int Look; }

    public sealed class Bit              // short lived picture: smoke, sparks, words
    {
        public Spr Sprite;
        public string Words;
        public float X, Y, Vx, Vy, G, Rot, Spin, Age, Life, Scale, Grow;
        public uint Color;
    }

    /// <summary>
    /// The whole simulation of one level. It knows nothing about Unity, runs in fixed steps and is
    /// deterministic for a given seed and input, so the headless tool can play it.
    /// </summary>
    public sealed class World
    {
        public readonly Level Level;
        public readonly SaveData Save;
        public readonly float ViewW;
        public readonly List<Enemy> Enemies = new List<Enemy>();
        public readonly List<Shot> Shots = new List<Shot>();
        public readonly List<Hazard> Hazards = new List<Hazard>();
        public readonly List<Nade> Nades = new List<Nade>();
        public readonly List<Pickup> Pickups = new List<Pickup>();
        public readonly List<Villager> Villagers = new List<Villager>();
        public readonly List<Bit> Bits = new List<Bit>();
        public readonly List<string> Sounds = new List<string>();
        public Outcome Outcome;

        // hero
        public float X, Y, Vy, Aim, Safe, Skill, SlashTime, ThrowTime, SkillTime, FlashTime, Stun;
        public int Dir = 1, Face = 1, Hp, MaxHp, Grenades, MaxGrenades, Ammo, MountHp;
        public bool OnGround = true, Ducking, HatReady, Mounted;
        public Weapon Weapon;
        public Enemy Target;
        int airJumps;
        float coyote, buffer, fireTimer, targetTimer, nadeTimer, slashTimer, shieldTimer, cannonTimer, deadTimer, runPhase, safeX, skillShots;
        bool usedDouble;

        // progress
        public int CoinsWon, Saved, RevivesUsed;
        public float Cam, Shake, Time, FinishTimer;
        public bool CheckpointDone;
        public Arena ActiveArena;
        public float ArenaMessage, GoMessage;
        int arenaIndex, wave;
        float waveTimer;
        readonly Atlas atlas;
        readonly Rng rng;

        public World(Atlas atlas, Level level, SaveData save, float viewW, uint seed = 12345)
        {
            this.atlas = atlas;
            Level = level;
            Save = save;
            ViewW = viewW;
            rng = new Rng(seed);
            MaxHp = Defs.Hearts + (save.Wears(Gear.Armor) ? 1 : 0);
            MaxGrenades = Defs.MaxGrenades + (save.Wears(Gear.Basket) ? 2 : 0);
            HatReady = save.Wears(Gear.Hat);
            foreach (var v in level.Villagers) Villagers.Add(new Villager { X = v.X, Y = v.Y, Look = Villagers.Count % 2 });
            Populate(0);
            Spawn(60);
            Grenades = Defs.StartGrenades + (save.Wears(Gear.Basket) ? 2 : 0);
        }

        void Populate(float from)
        {
            Enemies.Clear();
            Shots.Clear();
            Hazards.Clear();
            Nades.Clear();
            Pickups.Clear();
            foreach (var e in Level.Enemies) if (e.X > from) Enemies.Add(MakeEnemy(e.Kind, e.X, e.Y));
            foreach (var p in Level.Pickups) if (p.X > from) Pickups.Add(new Pickup { Kind = p.Kind, Weapon = p.Weapon, X = p.X, Y = p.Y });
        }

        static Enemy MakeEnemy(EnemyKind k, float x, float y)
        {
            float hp = k == EnemyKind.Trooper ? 3 : k == EnemyKind.Shield ? 5 : k == EnemyKind.Toad ? 3 : 2;
            return new Enemy { Kind = k, X = x, Y = y, BaseY = y, Hp = hp, Timer = 1.1f };
        }

        void Spawn(float x)
        {
            X = safeX = x;
            Y = Levels.GroundY;
            Vy = 0;
            Hp = MaxHp;
            Dir = Face = 1;
            OnGround = true;
            Weapon = Weapon.Basic;
            Ammo = 0;
            Safe = Defs.SafeTime;
            Target = null;
            Cam = CamTarget();
            Outcome = Outcome.Playing;
            deadTimer = 0;
            Stun = .4f;
        }

        /// <summary>Continue from the checkpoint; everything behind it stays done.</summary>
        public void Revive()
        {
            RevivesUsed++;
            float from = CheckpointDone ? Level.Checkpoint : 60;
            ActiveArena = null;
            arenaIndex = 0;
            while (arenaIndex < Level.Arenas.Count && Level.Arenas[arenaIndex].X < from) arenaIndex++;
            Populate(CheckpointDone ? from : 0);
            Mounted = Level.MountX >= 0 && CheckpointDone && Level.MountX < from;
            MountHp = Mounted ? Defs.MountHearts : 0;
            Grenades = Math.Max(Grenades, Defs.StartGrenades);
            Spawn(from);
        }

        float CamTarget()
        {
            if (ActiveArena != null) return ActiveArena.X;
            return M.Clamp(X - ViewW * .3f, 0, Math.Max(0, Level.Length - ViewW));
        }

        public float Height => Mounted ? 74 : Ducking ? Defs.DuckHeight : Defs.StandHeight;
        public float HalfW => Mounted ? 24 : 7;
        public bool Holding { get; private set; }

        // ------------------------------------------------------------ one step
        public void Step(float dt, bool tap, bool hold)
        {
            Time += dt;
            Shake = Math.Max(0, Shake - dt * 14);
            ArenaMessage -= dt;
            GoMessage -= dt;
            Holding = hold;
            if (Outcome == Outcome.Playing && FinishTimer <= 0) StepHero(dt, tap, hold);
            else if (FinishTimer > 0)
            {
                FinishTimer -= dt;
                runPhase += dt * 9;
                Ducking = false;
                MoveVertical(dt);
                X += Defs.RunSpeed * dt;
                if (FinishTimer <= 0) Outcome = Outcome.Finished;
            }
            else if (Outcome == Outcome.Dead) deadTimer += dt;
            StepArena(dt);
            StepEnemies(dt);
            StepShots(dt);
            StepNades(dt);
            StepHazards(dt);
            StepPickups(dt);
            StepBits(dt);
            foreach (var v in Villagers)
            {
                v.Age += dt;
                if (v.Saved && v.Age > .7f) v.X -= 90 * dt;
            }
            float to = CamTarget();
            Cam += M.Clamp(to - Cam, -420 * dt, 420 * dt) * (M.Abs(to - Cam) < 3 ? 1 : .55f);
        }

        void StepHero(float dt, bool tap, bool hold)
        {
            Safe -= dt;
            SlashTime -= dt;
            ThrowTime -= dt;
            SkillTime -= dt;
            FlashTime -= dt;
            slashTimer -= dt;
            nadeTimer -= dt;
            shieldTimer -= dt;
            coyote -= dt;
            buffer -= dt;
            Stun -= dt;

            float boost = Save.Wears(Gear.Shoes) ? 1.08f : 1;
            if (tap && Stun <= 0)
            {
                if (OnGround || coyote > 0) Jump(Defs.JumpSpeed * boost, "jump");
                else if (airJumps > 0)
                {
                    airJumps--;
                    usedDouble = true;
                    Jump(Defs.DoubleJumpSpeed * boost, "jump2");
                    Ring(X, Y);
                }
                else buffer = .12f;
            }
            else if (buffer > 0 && OnGround) Jump(Defs.JumpSpeed * boost, "jump");

            Ducking = hold && OnGround && !Mounted;
            bool stopped = (hold && OnGround) || Stun > 0;
            if (!stopped)
            {
                X += Dir * Defs.RunSpeed * dt;
                runPhase += dt * 9;
            }
            MoveVertical(dt);
            if (OnGround && !OverGap(X + 30) && !OverGap(X - 30)) safeX = X;
            if (Y > Levels.GroundY + 74) Fall();

            if (ActiveArena != null)
            {
                float a = ActiveArena.X + 34, b = ActiveArena.X + ViewW - 34;
                if (X > b && Dir > 0) Dir = -1;
                if (X < a && Dir < 0) Dir = 1;
            }
            else Dir = 1;

            if (Level.MountX >= 0 && !Mounted && MountHp == 0 && M.Abs(X - Level.MountX) < 20 && Y > Levels.GroundY - 60)
            {
                Mounted = true;
                MountHp = Defs.MountHearts;
                Say("rescue");
                Ring(X, Y - 30);
            }
            if (Level.Checkpoint > 0 && !CheckpointDone && X > Level.Checkpoint)
            {
                CheckpointDone = true;
                Say("flag");
                Words("checkpoint", Level.Checkpoint, Levels.GroundY - 96, 0xFFE9A4FF);
            }
            foreach (var v in Villagers)
            {
                if (v.Saved || M.Abs(v.X - X) > HalfW + 12 || v.Y < Y - Height - 6 || v.Y - 34 > Y) continue;
                v.Saved = true;
                v.Age = 0;
                Saved++;
                CoinsWon += 10;
                Say("rescue");
                Words("thanks", v.X, v.Y - 52, 0xFFFFFFFF);
                for (int i = 0; i < 5; i++) DropCoin(v.X, v.Y - 20, false);
            }
            AutoFight(dt);
            if (Level.Finish > 0 && X >= Level.Finish && ActiveArena == null)
            {
                FinishTimer = 1.3f;
                Say("flag");
                for (int i = 0; i < 26; i++) Spark(Level.Finish + rng.Range(-30, 30), Levels.GroundY - 70, i % 3);
            }
        }

        void Jump(float speed, string sound)
        {
            Vy = -speed;
            if (OnGround || coyote > 0)
            {
                airJumps = 1;
                usedDouble = false;
            }
            OnGround = false;
            coyote = 0;
            buffer = 0;
            Say(sound);
        }

        void MoveVertical(float dt)
        {
            if (OnGround)
            {
                if (float.IsNaN(FloorUnder(X, Y - 1, Y + 1)))
                {
                    OnGround = false;
                    coyote = .09f;
                    airJumps = 1;
                    usedDouble = false;
                    Vy = 0;
                }
                return;
            }
            Vy += Defs.Gravity * dt;
            if (Save.Wears(Gear.Kite) && usedDouble && Vy > 90 && !Mounted) Vy = 90;
            float y0 = Y;
            Y += Vy * dt;
            if (Vy >= 0)
            {
                float f = FloorUnder(X, y0 - .01f, Y);
                if (!float.IsNaN(f))
                {
                    Y = f;
                    Vy = 0;
                    OnGround = true;
                    Puff(X, Y, 2);
                }
            }
        }

        public bool Gliding => Save.Wears(Gear.Kite) && usedDouble && Vy >= 80 && !OnGround && !Mounted;

        float FloorUnder(float x, float y0, float y1)
        {
            float half = Mounted ? 14 : 7, best = float.NaN;
            foreach (var g in Level.Grounds)
                if (x + half > g.X0 && x - half < g.X1 && g.Y >= y0 && g.Y <= y1) best = g.Y;
            foreach (var g in Level.Platforms)
                if (x + half > g.X0 && x - half < g.X1 && g.Y >= y0 && g.Y <= y1 && !(best < g.Y)) best = g.Y;
            return best;
        }

        public bool OverGap(float x)
        {
            foreach (var g in Level.Grounds) if (x >= g.X0 && x <= g.X1) return false;
            return true;
        }

        void Fall()
        {
            Safe = 0;
            Hurt(X, true);
            if (Outcome != Outcome.Playing) return;
            X = safeX;
            float back = 0;
            while (back < 70 && !OverGap(X - 12)) { X -= 4; back += 4; }
            Y = Levels.GroundY;
            Vy = 0;
            OnGround = true;
            Stun = .7f;
            Puff(X, Y, 4);
        }

        void Hurt(float fromX, bool always = false)
        {
            if (Safe > 0 && !always || Outcome != Outcome.Playing || FinishTimer > 0) return;
            Say("hurt");
            Shake = 5;
            Safe = Defs.SafeTime;
            if (Mounted)
            {
                MountHp--;
                if (MountHp <= 0)
                {
                    Mounted = false;
                    MountHp = -1;                 // used up: it cannot be mounted again
                    Safe = 2.2f;
                    Explode(X, Y - 20, 40, 0);
                    Vy = -260;
                    OnGround = false;
                    airJumps = 1;
                }
                return;
            }
            Hp--;
            if (Hp > 0) return;
            Hp = 0;
            Outcome = Outcome.Dead;
            Say("lose");
            for (int i = 0; i < 4; i++) Puff(X + rng.Range(-12, 12), Y - rng.Range(5, 35), 2);
        }

        public bool DeathShown => Outcome == Outcome.Dead && deadTimer > 1.1f;

        // ------------------------------------------------------------ what the hero does alone
        void AutoFight(float dt)
        {
            var def = Defs.Weapons[(int)Weapon];
            fireTimer -= Ducking ? dt * .5f : dt;
            targetTimer -= dt;
            if (Target != null && (Target.Dead || !InSight(Target, def.Range + 30))) Target = null;
            if (Target == null || targetTimer <= 0)
            {
                var t = PickTarget(def.Range);
                if (t != Target) targetTimer = .3f;
                Target = t;
            }

            // slash
            foreach (var e in Enemies)
            {
                if (slashTimer > 0 || Mounted) break;
                if (!e.Awake || e.Dead || M.Abs(e.X - X) > 34 || e.Bottom < Y - 48 || e.Top > Y) continue;
                slashTimer = .36f;
                SlashTime = .2f;
                Face = e.X >= X ? 1 : -1;
                Say("slash");
                if (Guarded(e, X)) Block(e);
                else Damage(e, Defs.SlashDamage * (Save.Wears(Gear.Gloves) ? 1.6f : 1));
            }

            // grenade
            if (Grenades > 0 && nadeTimer <= 0 && !Ducking)
            {
                var aim = GrenadeTarget();
                if (aim != null)
                {
                    Grenades--;
                    nadeTimer = 2.2f;
                    ThrowTime = .28f;
                    float dx = aim.X - X, tm = .62f;
                    Face = dx >= 0 ? 1 : -1;
                    float y0 = Y - 38;
                    Nades.Add(new Nade { X = X, Y = y0, Vx = dx / tm, Vy = (aim.Bottom - 4 - y0 - .5f * 760 * tm * tm) / tm });
                    Say("launch");
                }
            }

            // Magic Crossbow
            if (skillShots > 0)
            {
                skillShots -= dt * 14;
                if (SkillTime > 0 && M.Floor(skillShots) != M.Floor(skillShots + dt * 14))
                {
                    float a = -.16f + .08f * (M.Floor(skillShots) % 5) + (Target != null ? AngleTo(Target) : 0);
                    AddShot(ShotKind.Spirit, X + Face * 14, Y - Height * .62f, a, Face, 560, Defs.SkillDamage * Rank(2), 1.4f);
                }
            }
            else if (Skill >= 1 && (CountInView() >= 3 || (ActiveArena != null && CountInView() >= 1)))
            {
                Skill = 0;
                skillShots = 6;
                SkillTime = .7f;
                Shake = 3;
                Say("skill");
            }

            if (Mounted)
            {
                cannonTimer -= dt;
                if (cannonTimer <= 0 && Target != null && !Target.Flying)
                {
                    cannonTimer = 1.1f;
                    var s = atlas["trau0"];
                    int d = Target.X >= X ? 1 : -1;
                    AddShot(ShotKind.Shell, X + d * (s.Mx - s.Px), Y + s.My - s.Py, 0, d, 330, 3.2f, 1.2f);
                    Say("heavy");
                }
            }

            if (Target == null)
            {
                Aim = 0;
                Face = Dir;
                return;
            }
            Face = Target.X >= X ? 1 : -1;
            Aim = M.Clamp(AngleTo(Target), -1.2f, .9f);
            if (fireTimer > 0 || SlashTime > 0 || ThrowTime > 0 || SkillTime > 0) return;
            fireTimer = def.Interval;
            FlashTime = .05f;
            Say(def.Sound);
            float dmg = def.Damage * (Weapon == Weapon.Basic ? Rank(0) : 1);
            Muzzle(out float mx, out float my);
            if (Weapon == Weapon.Sam) Thunder(mx, my, dmg);
            else
            {
                for (int i = 0; i < def.Count; i++)
                {
                    float spread = def.Count > 1 ? def.Spread * (i / (def.Count - 1f) - .5f) : def.Spread * (rng.Next() - .5f);
                    float ang = Weapon == Weapon.Phao ? -.75f : M.Atan2(Target.AimY - my, M.Abs(Target.X - mx) + .01f);
                    AddShot(def.Shot, mx, my, ang + spread, Face, def.Speed, dmg, def.Range / def.Speed * 1.25f);
                }
            }
            if (def.Ammo > 0 && --Ammo <= 0) Weapon = Weapon.Basic;
        }

        float Rank(int i) => 1 + Defs.RankBonus * Save.Ranks[i];

        float AngleTo(Enemy e) => M.Atan2(e.AimY - (Y - Height * .55f), M.Abs(e.X - X) + .01f);

        /// <summary>Name of the picture that fits the hero's present pose and aim.</summary>
        public string HeroSprite()
        {
            if (!Mounted)
            {
                if (SkillTime > 0) return "h_skill";
                if (ThrowTime > 0) return "h_throw";
                if (SlashTime > 0) return "h_slash";
            }
            string a = Aim < -.3f ? "u" : Aim > .27f ? "d" : "f";
            string pose = Mounted ? "ride" : Ducking ? "d" : !OnGround ? "j" : Stun > 0 || Outcome != Outcome.Playing ? "r1" : RunNames[M.Floor(runPhase) & 3];
            return SpriteName(pose, Weapon, a);
        }

        static readonly string[] RunNames = { "r0", "r1", "r2", "r3" };
        static readonly string[] keyCache = new string[512];

        static string SpriteName(string pose, Weapon w, string aim)
        {
            int k = (pose[0] == 'r' ? (pose[1] == 'i' ? 4 : pose[1] - '0') : pose[0] == 'j' ? 5 : 6) * 32 + (int)w * 4 + (aim == "u" ? 0 : aim == "f" ? 1 : 2);
            return keyCache[k] ?? (keyCache[k] = "h_" + pose + "_" + Defs.Weapons[(int)w].Key + "_" + aim);
        }

        public float HeroX => Mounted ? X - 4 * Face : X;
        public float HeroY => Mounted ? Y - 42 + MountBob : Y;
        public float MountBob => OnGround && !(Holding || Stun > 0) ? M.Sin(runPhase * 1.6f) * 1.5f : 0;
        public int MountFrame => OnGround && !(Holding || Stun > 0) ? M.Floor(runPhase * .8f) & 1 : 0;

        public void Muzzle(out float mx, out float my)
        {
            var s = atlas[HeroSprite()];
            mx = HeroX + Face * (s.Mx - s.Px);
            my = HeroY + s.My - s.Py;
        }

        bool InSight(Enemy e, float range) =>
            e.Awake && e.X > Cam - 4 && e.X < Cam + ViewW + 4 && M.Abs(e.X - X) <= range && e.Bottom > 40;

        Enemy PickTarget(float range)
        {
            Enemy best = null;
            float bestScore = float.MaxValue;
            foreach (var e in Enemies)
            {
                if (e.Dead || !InSight(e, range)) continue;
                float d = M.Abs(e.X - X) + M.Abs(e.AimY - (Y - 20)) * .4f;
                if (d < 60) d -= 400;                       // very near comes first
                if (Guarded(e, X)) d += 250;                // a raised shield only when nothing else is there
                if (e.X * Dir < X * Dir) d += 40;
                if (d < bestScore)
                {
                    bestScore = d;
                    best = e;
                }
            }
            return best;
        }

        Enemy GrenadeTarget()
        {
            foreach (var e in Enemies)
            {
                if (e.Dead || e.Flying || !InSight(e, 230) || M.Abs(e.X - X) < 60) continue;
                if (Guarded(e, X)) return e;
                int near = 0;
                foreach (var o in Enemies) if (!o.Dead && o.Awake && !o.Flying && M.Abs(o.X - e.X) < 60) near++;
                if (near >= 3) return e;
            }
            return null;
        }

        int CountInView()
        {
            int n = 0;
            foreach (var e in Enemies) if (!e.Dead && InSight(e, 9999)) n++;
            return n;
        }

        void AddShot(ShotKind k, float x, float y, float angle, int dir, float speed, float dmg, float life) =>
            Shots.Add(new Shot { Kind = k, X = x, Y = y, Vx = M.Cos(angle) * speed * dir, Vy = M.Sin(angle) * speed, Damage = dmg, Life = life, Tint = Shots.Count % 3 });

        void Thunder(float x, float y, float dmg)
        {
            var from = Target;
            float fx = x, fy = y;
            var done = new List<Enemy>();
            for (int i = 0; i < 3 && from != null; i++)
            {
                Bolt(fx, fy, from.X, from.AimY);
                fx = from.X;
                fy = from.AimY;
                done.Add(from);
                if (i == 0 && Guarded(from, X)) { Block(from); }
                else Damage(from, dmg);
                Enemy next = null;
                float best = 120;
                foreach (var e in Enemies)
                {
                    float d = M.Abs(e.X - fx) + M.Abs(e.AimY - fy) * .5f;
                    if (e.Dead || done.Contains(e) || !InSight(e, 9999) || d >= best) continue;
                    best = d;
                    next = e;
                }
                from = next;
            }
        }

        // ------------------------------------------------------------ enemies
        static bool Guarded(Enemy e, float fromX) => e.Kind == EnemyKind.Shield && (fromX - e.X) * e.Dir > 0;

        void Block(Enemy e)
        {
            Say("clink");
            Bits.Add(new Bit { Sprite = atlas["sparky"], X = e.X + e.Dir * 14, Y = e.Y - 22 - rng.Next() * 10, Vx = e.Dir * 60, Vy = -40, G = 300, Life = .25f, Scale = 1, Color = DrawList.White });
        }

        void Damage(Enemy e, float dmg)
        {
            if (e.Dead) return;
            e.Hp -= dmg;
            e.Hurt = .1f;
            Skill = Math.Min(1, Skill + dmg * .006f);
            if (e.Hp > 0)
            {
                Say("hit");
                return;
            }
            e.Dead = true;
            Skill = Math.Min(1, Skill + .05f);
            float cy = (e.Top + e.Bottom) / 2;
            if (e.Kind == EnemyKind.Toad)
            {
                Explode(e.X, cy, 34, 3);
                if (M.Abs(X - e.X) < 34 && M.Abs(Y - 16 - cy) < 34) Hurt(e.X);
            }
            else Explode(e.X, cy, 24, 0);
            for (int i = 0; i < 6; i++)
                Bits.Add(new Bit { Sprite = atlas[i % 2 == 0 ? "gearbit" : "nutbit"], X = e.X, Y = cy, Vx = rng.Range(-90, 90), Vy = rng.Range(-190, -60), G = 520, Spin = rng.Range(-9, 9), Life = .8f, Scale = 1, Color = DrawList.White });
            for (int i = 0; i < (e.Kind == EnemyKind.Shield ? 4 : 2); i++) DropCoin(e.X, cy, true);
        }

        void DropCoin(float x, float y, bool worth) =>
            Pickups.Add(new Pickup { Kind = PickupKind.Coin, X = x, Y = y, Vx = rng.Range(-60, 60), Vy = rng.Range(-190, -110), Loose = true, Weapon = worth ? Weapon.Rapid : Weapon.Basic });

        void StepEnemies(float dt)
        {
            for (int i = Enemies.Count - 1; i >= 0; i--)
            {
                var e = Enemies[i];
                if (e.Dead || (!e.FromArena && e.X < Cam - 160) || e.Y > 460)
                {
                    Enemies.RemoveAt(i);
                    continue;
                }
                if (!e.Awake)
                {
                    if (e.X > Cam + ViewW + 12) continue;
                    e.Awake = true;
                }
                e.Hurt -= dt;
                e.Anim += dt;
                int toHero = X >= e.X ? 1 : -1;
                if (toHero != e.Dir)
                {
                    e.TurnTimer += dt;
                    if (e.TurnTimer > (e.Kind == EnemyKind.Shield ? 1.1f : .35f)) e.Dir = toHero;
                }
                else e.TurnTimer = 0;
                switch (e.Kind)
                {
                    case EnemyKind.Trooper: Trooper(e, dt); break;
                    case EnemyKind.Shield: Walk(e, 22, dt); break;
                    case EnemyKind.Toad: Toad(e, dt); break;
                    default: Dragonfly(e, dt); break;
                }
                if (Outcome != Outcome.Playing || Safe > 0) continue;
                bool touch = M.Abs(e.X - X) < e.HalfW + HalfW - 2 && e.Bottom > Y - Height + 4 && e.Top < Y - 3;
                if (!touch) continue;
                if (Mounted)
                {
                    // the buffalo tramples what stands in front of it
                    Damage(e, 6);
                    if (!e.Dead) Hurt(e.X);
                }
                else
                {
                    Hurt(e.X);
                    if (e.Kind == EnemyKind.Toad) Damage(e, 99);
                }
            }
        }

        void Walk(Enemy e, float speed, float dt)
        {
            float nx = e.X + e.Dir * speed * dt;
            if (!e.FromArena && (OverGap(nx + e.Dir * 14) || (e.BaseY < Levels.GroundY && !OnPlatform(nx, e.BaseY)))) return;
            e.X = nx;
            e.Step = M.Floor(e.Anim * 5) % 3;
        }

        bool OnPlatform(float x, float y)
        {
            foreach (var p in Level.Platforms) if (M.Abs(p.Y - y) < 1 && x > p.X0 + 8 && x < p.X1 - 8) return true;
            return false;
        }

        void Trooper(Enemy e, float dt)
        {
            float d = M.Abs(e.X - X);
            bool seen = e.X > Cam + 6 && e.X < Cam + ViewW - 6;
            if (e.Windup > 0)
            {
                e.Windup -= dt;
                if (e.Windup > 0) return;
                e.Timer = 2.5f;
                if (d < 44) return;                     // no shot right in the face
                var s = atlas["linh0"];
                Hazards.Add(new Hazard { X = e.X + e.Dir * (s.Mx - s.Px), Y = e.Y + s.My - s.Py, Vx = e.Dir * 135 });
                Say("heavy");
                return;
            }
            e.Timer -= dt;
            if (d > 170 || !seen) Walk(e, 30, dt);
            if (e.Timer <= 0 && seen && d < 420 && e.Dir == (X >= e.X ? 1 : -1)) e.Windup = .45f;
        }

        void Toad(Enemy e, float dt)
        {
            if (!e.OnGround)
            {
                e.Vy += 700 * dt;
                e.X += e.Vx * dt;
                e.Y += e.Vy * dt;
                if (e.Vy > 0 && e.Y >= Levels.GroundY && !OverGap(e.X))
                {
                    e.Y = Levels.GroundY;
                    e.OnGround = true;
                    e.Timer = .95f;
                }
                return;
            }
            e.Timer -= dt;
            float d = M.Abs(e.X - X);
            if (e.Timer > 0 || d > 260) return;
            float leap = Math.Min(88, d);
            if (!e.FromArena && OverGap(e.X + e.Dir * leap)) { e.Timer = .4f; return; }
            e.OnGround = false;
            e.Vy = -250;
            e.Vx = e.Dir * leap / .71f;
        }

        void Dragonfly(Enemy e, float dt)
        {
            // hovers ahead of the hero, drops a row of three bombs, then flies on
            float ahead = X + (ActiveArena != null ? e.Dir * -90 : 130);
            e.Y = e.BaseY + M.Sin(e.Anim * 3) * 6;
            if (e.Step == 0)
            {
                e.X += M.Clamp(ahead - e.X, -150, 150) * dt * 1.4f + Defs.RunSpeed * .2f * dt;
                e.Timer -= dt;
                if (e.Timer <= 0 && e.X < Cam + ViewW - 60) { e.Step = 1; e.Timer = .3f; }
            }
            else if (e.Step <= 3)
            {
                e.X += 70 * dt;
                e.Timer -= dt;
                if (e.Timer <= 0)
                {
                    e.Step++;
                    e.Timer = .5f;
                    Hazards.Add(new Hazard { Bomb = true, X = e.X, Y = e.Y + 10, Vy = 20 });
                }
            }
            else
            {
                e.X += (ActiveArena != null ? 0 : 20) * dt;
                e.Step = 0;
                e.Timer = 2.6f;
            }
        }

        // ------------------------------------------------------------ arena fights
        void StepArena(float dt)
        {
            if (ActiveArena == null)
            {
                if (arenaIndex < Level.Arenas.Count && Outcome == Outcome.Playing && X - ViewW * .3f >= Level.Arenas[arenaIndex].X)
                {
                    ActiveArena = Level.Arenas[arenaIndex];
                    wave = 0;
                    waveTimer = .8f;
                    ArenaMessage = 2.2f;
                    Say("drums");
                }
                return;
            }
            foreach (var e in Enemies) if (!e.Dead && e.X < ActiveArena.X + ViewW + 60) return;
            waveTimer -= dt;
            if (waveTimer > 0) return;
            if (wave >= ActiveArena.Waves.Length)
            {
                ActiveArena = null;
                arenaIndex++;
                GoMessage = 1.6f;
                Dir = 1;
                Say("flag");
                return;
            }
            int l = 0, r = 0;
            foreach (var w in ActiveArena.Waves[wave].Split(' '))
            {
                bool right = w[w.Length - 1] == '>';        // > comes in from the right edge
                string n = w.Substring(0, w.Length - 1);
                var k = n == "trooper" ? EnemyKind.Trooper : n == "shield" ? EnemyKind.Shield : n == "toad" ? EnemyKind.Toad : EnemyKind.Dragonfly;
                float x = right ? ActiveArena.X + ViewW + 16 + 46 * r++ : ActiveArena.X - 16 - 46 * l++;
                var e = MakeEnemy(k, x, k == EnemyKind.Dragonfly ? Levels.GroundY - 150 : Levels.GroundY);
                e.FromArena = e.Awake = true;
                e.Dir = right ? -1 : 1;
                Enemies.Add(e);
            }
            wave++;
            waveTimer = .9f;
        }

        public int WavesLeft => ActiveArena == null ? 0 : ActiveArena.Waves.Length - wave;

        // ------------------------------------------------------------ things that fly
        void StepShots(float dt)
        {
            for (int i = 0; i < Shots.Count; i++)
            {
                var s = Shots[i];
                s.Age += dt;
                s.X += s.Vx * dt;
                s.Y += s.Vy * dt;
                if (s.Kind == ShotKind.Firework && !s.Dead)
                {
                    bool burst = s.Age > .42f || s.Y < 70;
                    if (burst)
                    {
                        s.Dead = true;
                        Say("boom");
                        float tx = Target != null ? Target.X : s.X;
                        for (int k = 0; k < 9; k++)
                        {
                            float vx = M.Clamp((tx - s.X) * 1.1f, -160, 160) + (k - 4) * 26;
                            Shots.Add(new Shot { Kind = ShotKind.Spark, X = s.X, Y = s.Y, Vx = vx, Vy = rng.Range(-70, 0), Damage = s.Damage, Life = 1.5f, Tint = k % 3 });
                        }
                        Bits.Add(new Bit { Sprite = atlas["ring"], X = s.X, Y = s.Y, Life = .3f, Scale = .3f, Grow = 3.4f, Color = 0xFFE27AFF });
                    }
                }
                if (s.Kind == ShotKind.Spark) s.Vy += 330 * dt;
                bool explosive = s.Kind == ShotKind.Rocket || s.Kind == ShotKind.Shell;
                if (!s.Dead && s.Y >= Levels.GroundY && !OverGap(s.X))
                {
                    s.Dead = true;
                    if (explosive) Explode(s.X, s.Y - 6, 44, s.Damage);
                }
                if (s.Age > s.Life || s.X < Cam - 30 || s.X > Cam + ViewW + 30 || s.Y < -30) s.Dead = true;
                if (s.Dead) continue;
                float r = s.Kind == ShotKind.Flame ? 8 : s.Kind == ShotKind.Spirit ? 7 : 3;
                foreach (var e in Enemies)
                {
                    if (e.Dead || !e.Awake || s.X + r < e.X - e.HalfW || s.X - r > e.X + e.HalfW || s.Y + r < e.Top || s.Y - r > e.Bottom || s.Hit.Contains(e)) continue;
                    if (Guarded(e, s.X - s.Vx * dt * 2) && !explosive && s.Kind != ShotKind.Spirit && s.Kind != ShotKind.Spark)
                    {
                        Block(e);
                        s.Dead = true;
                        break;
                    }
                    if (explosive)
                    {
                        s.Dead = true;
                        Explode(s.X, s.Y, 44, s.Damage);
                        break;
                    }
                    s.Hit.Add(e);
                    Damage(e, s.Damage);
                    if (s.Kind == ShotKind.Pellet && !e.Dead && !e.Flying) e.X += Math.Sign(s.Vx) * 3;
                    if (s.Kind != ShotKind.Arrow && s.Kind != ShotKind.Spirit && s.Kind != ShotKind.Flame)
                    {
                        s.Dead = true;
                        Bits.Add(new Bit { Sprite = atlas["sparky"], X = s.X, Y = s.Y, Vx = -s.Vx * .1f, Vy = -30, Life = .12f, Scale = 1, Color = DrawList.White });
                        break;
                    }
                }
            }
            Shots.RemoveAll(IsDeadShot);
        }

        static readonly Predicate<Shot> IsDeadShot = s => s.Dead;
        static readonly Predicate<Nade> IsDeadNade = s => s.Dead;
        static readonly Predicate<Hazard> IsDeadHazard = s => s.Dead;
        static readonly Predicate<Pickup> IsDeadPickup = s => s.Dead;
        static readonly Predicate<Bit> IsDeadBit = b => b.Age >= b.Life;

        void StepNades(float dt)
        {
            foreach (var n in Nades)
            {
                n.Age += dt;
                n.Vy += 760 * dt;
                n.X += n.Vx * dt;
                n.Y += n.Vy * dt;
                if (n.Age < .6f && n.Y < Levels.GroundY - 3) continue;
                n.Dead = true;
                Explode(n.X, n.Y, 46 * Rank(1), Defs.GrenadeDamage * Rank(1));
                Shake = 5;
            }
            Nades.RemoveAll(IsDeadNade);
        }

        void StepHazards(float dt)
        {
            foreach (var h in Hazards)
            {
                h.Age += dt;
                if (h.Bomb) h.Vy += 260 * dt;
                else if (h.Age < .12f) h.Y -= 26 * dt;          // settles just above a crouching head
                h.X += h.Vx * dt;
                h.Y += h.Vy * dt;
                if (h.X < Cam - 20 || h.X > Cam + ViewW + 40 || h.Y > 380) h.Dead = true;
                if (h.Dead) continue;
                bool live = Outcome == Outcome.Playing && FinishTimer <= 0;
                bool hit = live && Safe <= 0 && M.Abs(h.X - X) < HalfW + 3 && h.Y + 2.5f > Y - Height && h.Y - 2.5f < Y;
                if (h.Bomb)
                {
                    if (hit && HatReady && !Mounted)
                    {
                        HatReady = false;
                        h.Dead = true;
                        Say("clink");
                        Words("blocked", X, Y - 60, 0xA4ECFFFF);
                        Explode(h.X, h.Y - 8, 18, 0);
                        continue;
                    }
                    if (!hit && (h.Y < Levels.GroundY - 3 || OverGap(h.X))) continue;
                    h.Dead = true;
                    Explode(h.X, h.Y - 6, 26, 0);
                    if (live && Safe <= 0 && (hit || (M.Abs(h.X - X) < 20 + HalfW * .5f && Y > Levels.GroundY - 26))) Hurt(h.X);
                }
                else if (hit)
                {
                    h.Dead = true;
                    if (Save.Wears(Gear.Shield) && shieldTimer <= 0 && !Mounted)
                    {
                        shieldTimer = 10;
                        Say("clink");
                        Words("blocked", X, Y - 60, 0xA4ECFFFF);
                    }
                    else Hurt(h.X);
                }
            }
            Hazards.RemoveAll(IsDeadHazard);
        }

        public bool ShieldReady => Save.Wears(Gear.Shield) && shieldTimer <= 0;

        void StepPickups(float dt)
        {
            bool magnet = Save.Wears(Gear.Watch);
            foreach (var p in Pickups)
            {
                p.Age += dt;
                if (p.X > Cam + ViewW + 60 && !p.Loose) continue;
                float dx = X - p.X, dy = Y - Height * .5f - p.Y, d = M.Sqrt(dx * dx + dy * dy) + .01f;
                if (p.Loose)
                {
                    if (p.Age < .35f)
                    {
                        p.Vy += 620 * dt;
                        p.X += p.Vx * dt;
                        p.Y += p.Vy * dt;
                    }
                    else
                    {
                        float sp = 240 + p.Age * 200;
                        p.X += dx / d * Math.Min(d, sp * dt);
                        p.Y += dy / d * Math.Min(d, sp * dt);
                    }
                }
                else if (magnet && p.Kind == PickupKind.Coin && d < 95)
                {
                    p.X += dx / d * Math.Min(d, 300 * dt);
                    p.Y += dy / d * Math.Min(d, 300 * dt);
                }
                if (Outcome != Outcome.Playing || M.Abs(dx) > HalfW + 11 || p.Y > Y + 10 || p.Y < Y - Height - 12) continue;
                p.Dead = true;
                Take(p);
            }
            Pickups.RemoveAll(IsDeadPickup);
        }

        void Take(Pickup p)
        {
            switch (p.Kind)
            {
                case PickupKind.Coin:
                    // coins thrown by a villager are only for show: their worth is added at the rescue
                    if (!p.Loose || p.Weapon == Weapon.Rapid) CoinsWon++;
                    Say("coin");
                    Bits.Add(new Bit { Sprite = atlas["sparky"], X = p.X, Y = p.Y, Vy = -40, Life = .25f, Scale = 1, Color = DrawList.White });
                    return;
                case PickupKind.Crate:
                    Weapon = p.Weapon;
                    Ammo = Defs.Weapons[(int)p.Weapon].Ammo;
                    fireTimer = 0;
                    Words(WeaponText[(int)p.Weapon], p.X, p.Y - 42, 0xFFE9A4FF);
                    Puff(p.X, p.Y + 10, 3);
                    break;
                case PickupKind.Heart:
                    if (Mounted) MountHp = Math.Min(Defs.MountHearts, MountHp + 2);
                    else Hp = Math.Min(MaxHp, Hp + 1);
                    break;
                case PickupKind.Grenade: Grenades = Math.Min(MaxGrenades, Grenades + 2); break;
                case PickupKind.Skill: Skill = 1; break;
            }
            Say("pick");
            Ring(p.X, p.Y);
        }

        static readonly string[] WeaponText = Array.ConvertAll(Defs.Weapons, w => "w_" + w.Key);

        // ------------------------------------------------------------ effects
        void Say(string sound)
        {
            if (!Sounds.Contains(sound)) Sounds.Add(sound);
        }

        void Explode(float x, float y, float r, float dmg)
        {
            Say("boom");
            Shake = Math.Max(Shake, r > 30 ? 4 : 2);
            Bits.Add(new Bit { Sprite = null, Words = null, X = x, Y = y, Life = .36f, Scale = r / 20f });
            for (int i = 0; i < 4; i++)
                Bits.Add(new Bit { Sprite = atlas["smoke" + i % 3], X = x + rng.Range(-r, r) * .5f, Y = y + rng.Range(-r, r) * .4f, Vy = rng.Range(-40, -15), Vx = rng.Range(-14, 14), Age = -.12f, Life = .55f, Scale = .7f, Grow = .6f, Color = 0xFFFFFFC0 });
            if (dmg <= 0) return;
            for (int i = 0; i < Enemies.Count; i++)
            {
                var e = Enemies[i];
                if (e.Dead || !e.Awake) continue;
                float dx = Math.Max(0, M.Abs(e.X - x) - e.HalfW), cy = M.Clamp(y, e.Top, e.Bottom) - y;
                if (dx * dx + cy * cy < r * r) Damage(e, dmg);
            }
        }

        void Bolt(float x0, float y0, float x1, float y1)
        {
            float dx = x1 - x0, dy = y1 - y0, d = M.Sqrt(dx * dx + dy * dy);
            int n = Math.Max(1, M.Floor(d / 17));
            float rot = M.Atan2(dy, dx);
            for (int i = 0; i < n; i++)
                Bits.Add(new Bit { Sprite = atlas["bolt"], X = x0 + dx * i / n, Y = y0 + dy * i / n + rng.Range(-2, 2), Rot = rot, Life = .13f, Scale = 1.05f, Color = DrawList.White });
        }

        void Ring(float x, float y) =>
            Bits.Add(new Bit { Sprite = atlas["ring"], X = x, Y = y, Life = .28f, Scale = .25f, Grow = 2.2f, Color = 0xFFFFFFB0 });

        void Puff(float x, float y, int n)
        {
            for (int i = 0; i < n; i++)
                Bits.Add(new Bit { Sprite = atlas["smoke0"], X = x + rng.Range(-8, 8), Y = y - 3, Vx = rng.Range(-30, 30), Vy = rng.Range(-20, -4), Life = .3f, Scale = .4f, Color = 0xFFFFFFB0 });
        }

        void Spark(float x, float y, int tint) =>
            Bits.Add(new Bit { Sprite = atlas[SparkNames[tint]], X = x, Y = y, Vx = rng.Range(-120, 120), Vy = rng.Range(-260, -80), G = 420, Life = 1.1f, Scale = 1.3f, Color = DrawList.White });

        public static readonly string[] SparkNames = { "sparkp", "sparkb", "sparky" };

        void Words(string key, float x, float y, uint color) =>
            Bits.Add(new Bit { Words = key, X = x, Y = y, Vy = -22, Life = 1.2f, Scale = 1, Color = color });

        void StepBits(float dt)
        {
            foreach (var b in Bits)
            {
                b.Age += dt;
                if (b.Age < 0) continue;
                b.Vy += b.G * dt;
                b.X += b.Vx * dt;
                b.Y += b.Vy * dt;
                b.Rot += b.Spin * dt;
                b.Scale += b.Grow * dt;
                if (b.G > 0 && b.Vy > 0 && b.Y > Levels.GroundY - 4 && !OverGap(b.X))
                {
                    b.Y = Levels.GroundY - 4;
                    b.Vy *= -.35f;
                    b.Vx *= .6f;
                }
            }
            Bits.RemoveAll(IsDeadBit);
        }
    }
}
