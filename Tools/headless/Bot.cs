using System;
using DoiLacHong.Core;

namespace DoiLacHong.Headless
{
    /// <summary>
    /// Plays with one finger, through the same touch input as a person. It only reacts to things
    /// that are on the screen. "slip" is the chance to miss a danger, "react" the reaction time.
    /// </summary>
    sealed class Bot
    {
        readonly Random rnd;
        readonly double slip;
        readonly float react;
        readonly bool climbs;
        float down, wait;
        bool holding;
        object seen;
        bool ignore;
        float seenFor;

        public Bot(int seed, double slip = 0, float react = .1f, bool climbs = true)
        {
            rnd = new Random(seed);
            this.slip = slip;
            this.react = react;
            this.climbs = climbs;
        }

        void Tap() => down = .05f;

        /// <summary>true while the finger is on the glass</summary>
        public bool Step(World w, float dt)
        {
            wait -= dt;
            if (down > 0)
            {
                down -= dt;
                if (down <= 0) { wait = .06f; return false; }
                return true;
            }
            if (wait > 0) return false;

            bool danger = false;
            foreach (var h in w.Hazards)
            {
                float d = (h.X - w.X) * w.Dir;
                bool now;
                if (h.Bomb) now = d > 4 && d < 120 && !w.OverGap(w.X);
                else
                {
                    float gap = (h.X - w.X) * -Math.Sign(h.Vx);     // positive while it comes closer
                    now = gap > -14 && gap < 135 && h.Y > w.Y - 48 && h.Y < w.Y && !w.Mounted;
                    if (w.Mounted && gap > 40 && gap < 95 && w.OnGround && !Missed(h, dt)) { Tap(); return true; }
                }
                if (now && !Missed(h, dt)) danger = true;
            }
            if (danger && !NearGapInAir(w)) { holding = true; return true; }
            if (holding) { holding = false; wait = .05f; return false; }

            // gaps
            if (w.OnGround && w.OverGap(w.X + w.Dir * 14) && w.Y > Levels.GroundY - 2) { Tap(); return true; }
            if (!w.OnGround && w.Vy > -30 && w.OverGap(w.X) && w.OverGap(w.X + 48)) { Tap(); return true; }
            // guards
            foreach (var e in w.Enemies)
            {
                float d = (e.X - w.X) * w.Dir;
                if (e.Kind == EnemyKind.Shield && e.Awake && d > 0 && d < 52 && w.OnGround && !w.Mounted && Math.Abs(e.Y - w.Y) < 10) { Tap(); return true; }
                if (e.Kind == EnemyKind.Shield && e.Awake && d > -5 && d < 34 && !w.OnGround && w.Vy > -20) { Tap(); return true; }
            }
            // platforms with someone or something on them
            if (climbs)
                foreach (var v in w.Villagers)
                {
                    if (v.Saved || v.Y > Levels.GroundY - 10) continue;
                    foreach (var p in w.Level.Platforms)
                    {
                        if (Math.Abs(p.Y - v.Y) > 1 || v.X < p.X0 || v.X > p.X1) continue;
                        float d = p.X0 - w.X;
                        bool from = w.OnGround && w.Y > p.Y + 1;
                        if (from && d < 74 && w.X < p.X1 - 100) { Tap(); return true; }
                        if (!w.OnGround && w.Y > p.Y && w.Vy > -40 && w.Vy < 60 && w.X < p.X1 - 40 && d < 60) { Tap(); return true; }
                    }
                }
            return false;
        }

        static bool NearGapInAir(World w) => !w.OnGround && w.OverGap(w.X);

        bool Missed(object h, float dt)
        {
            if (!ReferenceEquals(h, seen))
            {
                seen = h;
                seenFor = 0;
                ignore = rnd.NextDouble() < slip;
            }
            seenFor += dt;
            return ignore || seenFor < react;
        }
    }
}
