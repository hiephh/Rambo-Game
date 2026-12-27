using System;

namespace DoiLacHong.Core
{
    /// <summary>The picture of a running level and the bar above it.</summary>
    public sealed partial class Game
    {
        const float TileW = 900;
        static readonly string[] Boom = { "boom0", "boom1", "boom2", "boom3" };
        static readonly string[] Coin = { "coin0", "coin1", "coin2", "coin1" };
        static readonly string[] Flame = { "flame0", "flame1", "flame2" };
        static readonly string[] Trooper = { "linh0", "linh1", "linh2" };
        static readonly string[] Guard = { "khien0", "khien1", "khien2" };
        static readonly string[] Fly = { "chuon0", "chuon1", "chuon2", "chuon3" };
        static readonly string[][] Folk = { new[] { "dan_f0", "dan_f1" }, new[] { "dan_m0", "dan_m1" } };
        static readonly string[] WeaponIcons = Array.ConvertAll(Defs.Weapons, w => "w_" + w.Key);
        static readonly string[,] Layers = MakeLayers();
        static readonly string[] SoilA = MakeSoil("gnd"), SoilB = MakeSoil("gnb");

        static string[,] MakeLayers()
        {
            var r = new string[4, 4];
            for (int i = 0; i < 4; i++)
                for (int k = 0; k < 4; k++) r[i, k] = "bg" + (i + 1) + "_" + new[] { "sky", "cloud", "far", "near" }[k];
            r[1, 1] = "bg1_cloud";             // the fields share the clouds of the first level
            return r;
        }

        static string[] MakeSoil(string n)
        {
            var r = new string[10];
            for (int i = 0; i < 10; i++) r[i] = n + i;
            return r;
        }

        void Tile(string image, float offset)
        {
            float at = M.Floor(offset % TileW);
            if (at > 0) at -= TileW;
            for (; at < ViewW; at += TileW) Draw.Image(image, at, 0);
        }

        void DrawWorld()
        {
            var w = World;
            var lv = w.Level;
            int n = lv.Index;
            float sx = 0, sy = 0;
            if (w.Shake > 0 && Save.Shake && Overlay == Overlay.None)
            {
                sx = M.Floor(M.Sin(time * 71) * w.Shake * .6f);
                sy = M.Floor(M.Cos(time * 83) * w.Shake * .6f);
            }
            // whole pixels only, so that nothing shimmers while the camera moves
            float cam = M.Floor(w.Cam) - sx, gy = Levels.GroundY + sy;

            Draw.Image(Layers[n, 0], 0, 0);
            Tile(Layers[n, 1], -cam * .05f - w.Time * 2);
            Tile(Layers[n, 2], -cam * .14f);
            Tile(Layers[n, 3], -cam * .34f);

            foreach (var p in lv.Props)
            {
                float px = p.X - cam;
                if (px < -130 || px > ViewW + 130) continue;
                Draw.Sprite(Atlas[p.Sprite == "gate" ? (Loc.Current == Lang.Vi ? "gate_vi" : "gate_en") : p.Sprite], px, p.Y + sy);
            }
            if (lv.Checkpoint > 0) Flag(lv.Checkpoint - cam, gy, w.CheckpointDone);
            if (lv.Finish > 0) Flag(lv.Finish - cam, gy, true);

            foreach (var p in lv.Platforms)
            {
                if (p.X1 < cam || p.X0 > cam + ViewW) continue;
                for (float q = p.X0 + 8; q <= p.X1 - 4; q += (p.X1 - p.X0 - 16) / 2) Draw.Sprite(Atlas["post"], q - cam, p.Y + 4 + sy);
            }
            var soil = lv.Ground == "gnd" ? SoilA : SoilB;
            // pale far bank and water behind the gaps
            Draw.Rect(0, gy, ViewW, 40, 0xC6ECEEFF);
            Draw.Rect(0, gy + 36, ViewW, 60, lv.Water);
            Draw.Rect(0, gy + 36, ViewW, 2, 0xFFFFFF80);
            foreach (var g in lv.Grounds)
            {
                if (g.X1 < cam || g.X0 > cam + ViewW) continue;
                int c0 = Math.Max(M.Floor(g.X0 / 48), M.Floor(cam / 48)), c1 = Math.Min(M.Floor(g.X1 / 48), M.Floor((cam + ViewW) / 48) + 1);
                for (int c = c0; c < c1; c++) Draw.Sprite(Atlas[soil[c % 10]], c * 48 - cam, gy);
                if (g.X0 > 0) Draw.Rect(g.X0 - cam, gy + 8, 2, 100, 0xB97F52FF);
                Draw.Rect(g.X1 - cam - 2, gy + 8, 2, 100, 0xB97F52FF);
            }
            foreach (var p in lv.Platforms)
                for (float q = p.X0; q < p.X1 - 1; q += 48)
                    if (q > cam - 48 && q < cam + ViewW) Draw.Sprite(Atlas["plank"], q - cam, p.Y + sy);

            if (w.ActiveArena != null)
            {
                Draw.Sprite(Atlas["barrier"], w.ActiveArena.X + 10 - cam, gy);
                Draw.Sprite(Atlas["barrier"], w.ActiveArena.X + w.ViewW - 10 - cam, gy);
            }

            foreach (var v in w.Villagers)
            {
                float px = v.X - cam;
                if (px < -40 || px > ViewW + 40) continue;
                Shadow(px, v.Y + sy, .5f);
                float hop = v.Saved ? M.Abs(M.Sin(v.Age * 9)) * 5 : 0;
                Draw.Sprite(Atlas[Folk[v.Look][v.Saved ? 1 : 0]], px, v.Y + sy - hop, v.Saved && v.Age > .7f || !v.Saved);
                if (!v.Saved && w.Time % 1.6f < 1.1f) Draw.Text(Loc.T("help"), px, v.Y + sy - 52, 13, 0xFFFFFFFF, 1, 0x2C3350FF);
            }
            DrawPickups(cam, sy);
            if (lv.MountX >= 0 && !w.Mounted && w.MountHp == 0)
            {
                Shadow(lv.MountX - cam, gy, 1.8f);
                Draw.Sprite(Atlas["trau0"], lv.MountX - cam, gy);
                Draw.Sprite(Atlas["hand"], lv.MountX - cam, gy - 92 + M.Floor(M.Sin(time * 5) * 3), false, 3.1416f);
            }
            foreach (var e in w.Enemies) DrawEnemy(e, cam, sy);
            DrawHero(cam, sy);
            DrawFlying(cam, sy);
            DrawBits(cam, sy);
        }

        void Flag(float px, float gy, bool up)
        {
            if (px < -60 || px > ViewW + 60) return;
            Draw.Sprite(Atlas["flag"], px, gy - 32, false, 0, 1, up ? 0xFFFFFFFF : 0xB4BECCFFu);
        }

        void Shadow(float px, float py, float scale) => Draw.Sprite(Atlas["shadow"], px, py + 1, false, 0, scale, 0x00000038);

        void DrawPickups(float cam, float sy)
        {
            foreach (var p in World.Pickups)
            {
                float px = M.Floor(p.X - cam), py = M.Floor(p.Y) + sy;
                if (px < -30 || px > ViewW + 30) continue;
                float bob = p.Loose ? 0 : M.Floor(M.Sin(World.Time * 3 + p.X * .02f) * 2);
                switch (p.Kind)
                {
                    case PickupKind.Coin: Draw.Sprite(Atlas[Coin[M.Floor(World.Time * 7 + p.X * .03f) & 3]], px, py); break;
                    case PickupKind.Crate:
                        Shadow(px, py + 13, .8f);
                        Draw.Sprite(Atlas["i_crate"], px, py);
                        Draw.Panel(px - 26, py - 45 + bob, 52, 26, 0x2C3350E8);
                        Draw.Sprite(Atlas[WeaponIcons[(int)p.Weapon]], px - 3, py - 31 + bob);
                        break;
                    case PickupKind.Heart: Draw.Sprite(Atlas["i_chung"], px, py + bob); break;
                    case PickupKind.Grenade: Draw.Sprite(Atlas["i_nade"], px, py + bob, false, 0, 1.2f); break;
                    default: Draw.Sprite(Atlas["i_nothan"], px, py + bob); break;
                }
            }
        }

        void DrawEnemy(Enemy e, float cam, float sy)
        {
            float px = M.Floor(e.X - cam), py = M.Floor(e.Y) + sy;
            if (px < -50 || px > ViewW + 50) return;
            bool flip = e.Dir < 0;
            if (e.Hurt > 0) px += M.Floor(e.Hurt * 100) % 2 == 0 ? 1 : -1;
            uint tint = e.Hurt > 0 ? 0xFFB4A4FFu : DrawList.White;
            switch (e.Kind)
            {
                case EnemyKind.Trooper:
                    Shadow(px, py, .7f);
                    var s = Atlas[Trooper[e.Step]];
                    Draw.Sprite(s, px, py, flip, 0, 1, tint);
                    if (e.Windup > 0)
                    {
                        // the muzzle glows before every shot
                        float g = 1 - e.Windup / .45f;
                        Draw.Sprite(Atlas["eshot"], px + e.Dir * (s.Mx - s.Px + 2), py + s.My - s.Py, false, 0, .4f + g * .8f, M.Alpha(DrawList.White, .5f + g * .5f));
                    }
                    break;
                case EnemyKind.Shield:
                    Shadow(px, py, .8f);
                    Draw.Sprite(Atlas[Guard[e.Step]], px, py, flip, 0, 1, tint);
                    break;
                case EnemyKind.Toad:
                    if (!World.OverGap(e.X)) Shadow(px, Levels.GroundY + sy, .8f);
                    float squat = e.OnGround && e.Timer < .25f ? 2 : 0;
                    Draw.Sprite(Atlas[e.OnGround ? "coc0" : "coc1"], px, py + squat, flip, 0, 1, tint);
                    break;
                default:
                    Draw.Sprite(Atlas[Fly[M.Floor(e.Anim * 22) & 3]], px, py, flip, 0, 1, tint);
                    break;
            }
        }

        void DrawHero(float cam, float sy)
        {
            var w = World;
            if (w.Outcome == Outcome.Dead) return;
            bool blink = w.Safe > 0 && M.Floor(w.Time * 12) % 2 == 0;
            float px = M.Floor(w.HeroX - cam), py = M.Floor(w.HeroY) + sy;
            if (!w.OverGap(w.X)) Shadow(w.X - cam, Levels.GroundY + sy, w.Mounted ? 1.8f : .75f);
            uint tint = blink ? 0xFFFFFF60u : DrawList.White;
            if (w.Mounted) Draw.Sprite(Atlas[w.MountFrame == 0 ? "trau0" : "trau1"], M.Floor(w.X - cam), M.Floor(w.Y) + sy, w.Face < 0, 0, 1, tint);
            if (w.Gliding) Draw.Sprite(Atlas["kite"], px - w.Face * 2, py - 58, false, 0, 1, tint);
            var s = Atlas[w.HeroSprite()];
            Draw.Sprite(s, px, py, w.Face < 0, 0, 1, tint);
            if (!w.Mounted)
            {
                float hx = w.Ducking ? 1.6f : 4.6f, hy = w.Ducking ? -19.4f : w.OnGround ? -38 : -40;
                if (w.HatReady) Draw.Sprite(Atlas["hat"], px + w.Face * hx, py + hy, w.Face < 0, 0, 1, tint);
                if (w.ShieldReady) Draw.Sprite(Atlas["shield"], px - w.Face * 6, py + (w.Ducking ? -9 : -19), w.Face < 0, 0, 1, tint);
            }
            if (w.FlashTime > 0 && w.Weapon != Weapon.Sam && w.Weapon != Weapon.Bow)
            {
                w.Muzzle(out float mx, out float my);
                Draw.Sprite(Atlas["flash"], mx - cam, my + sy, w.Face < 0, w.Face * w.Aim);
            }
        }

        void DrawFlying(float cam, float sy)
        {
            var w = World;
            foreach (var n in w.Nades) Draw.Sprite(Atlas["i_nade"], n.X - cam, n.Y + sy, false, n.Age * 9, .8f);
            foreach (var s in w.Shots)
            {
                float rot = M.Atan2(s.Vy, s.Vx);
                string name;
                float scale = 1;
                switch (s.Kind)
                {
                    case ShotKind.Bullet: name = "shot"; break;
                    case ShotKind.Pellet: name = "pellet"; break;
                    case ShotKind.Rocket: name = "rocket"; break;
                    case ShotKind.Arrow: name = "arrow"; break;
                    case ShotKind.Spirit: name = "spirit"; break;
                    case ShotKind.Firework: name = "fwork"; break;
                    case ShotKind.Shell: name = "shot"; scale = 1.9f; break;
                    case ShotKind.Spark: name = World.SparkNames[s.Tint]; scale = 1.6f; break;
                    default: name = Flame[Math.Min(2, M.Floor(s.Age * 7))]; scale = .8f + s.Age * 2; break;
                }
                Draw.Sprite(Atlas[name], s.X - cam, s.Y + sy, false, rot, scale);
            }
            foreach (var h in w.Hazards)
            {
                if (!h.Bomb)
                {
                    Draw.Sprite(Atlas["eshot"], h.X - cam, h.Y + sy);
                    continue;
                }
                // a red mark shows where a bomb lands
                if (!w.OverGap(h.X)) Draw.Sprite(Atlas["shadow"], h.X - cam, Levels.GroundY + sy + 1, false, 0, .5f + .2f * M.Sin(w.Time * 20), 0xE0302CA0);
                Draw.Sprite(Atlas["bomb"], h.X - cam, h.Y + sy, false, 0, 1.15f);
            }
        }

        void DrawBits(float cam, float sy)
        {
            foreach (var b in World.Bits)
            {
                if (b.Age < 0) continue;
                float t = b.Age / b.Life, px = b.X - cam, py = b.Y + sy;
                if (b.Words != null) Draw.Text(Loc.T(b.Words), M.Clamp(px, 60, ViewW - 60), py, 15, M.Alpha(b.Color, (1 - t) * 3), 1, M.Alpha(0x2C3350FF, (1 - t) * 3));
                else if (b.Sprite == null) Draw.Sprite(Atlas[Boom[Math.Min(3, M.Floor(t * 4))]], px, py, false, 0, b.Scale, t > .75f ? 0xFFFFFFB0u : DrawList.White);
                else Draw.Sprite(b.Sprite, px, py, false, b.Rot, b.Scale, M.Alpha(b.Color, (1 - t) * 2.2f));
            }
        }

        // ------------------------------------------------------------ bar at the top
        float PauseX => ViewW - 25 - SafeRight;

        bool InPauseButton(float px, float py) => px > PauseX - 27 && py < 48;

        void DrawHud()
        {
            var w = World;
            float hx = 10 + SafeLeft, y0 = 7, h = 24, cy = y0 + h / 2;
            float pw = 8 + w.MaxHp * 16 + 4;
            Draw.Panel(hx, y0, pw, h);
            for (int i = 0; i < w.MaxHp; i++) Draw.Sprite(Atlas[i < w.Hp ? "heart1" : "heart0"], hx + 14 + i * 16, cy + 1);
            hx += pw + 5;
            if (w.Mounted)
            {
                Draw.Panel(hx, y0, 82, h);
                Draw.Sprite(Atlas["trau0"], hx + 15, cy + 10, false, 0, .26f);
                Bar(hx + 32, cy - 4, 42, 8, w.MountHp / (float)Defs.MountHearts, 0x5CC46AFF);
                hx += 87;
            }
            string ammo = w.Weapon == Weapon.Basic ? Loc.T("infinite") : Num(w.Ammo);
            Draw.Panel(hx, y0, 106, h);
            Draw.Sprite(Atlas[WeaponIcons[(int)w.Weapon]], hx + 22, cy + 1, false, 0, .85f);
            Draw.Text(ammo, hx + 73, cy, 14, DrawList.Gold, 1, 0, 58);
            hx += 111;
            bool full = w.Skill >= 1;
            Draw.Panel(hx, y0, 84, h);
            Draw.Sprite(Atlas["w_bow"], hx + 13, cy + 1, false, 0, .55f);
            Bar(hx + 26, cy - 4, 50, 8, w.Skill, full && time % .3f < .15f ? 0xE0F8FFFF : 0x3FB7E8FF);
            hx += 89;
            Draw.Panel(hx, y0, 48, h);
            Draw.Sprite(Atlas["i_nade"], hx + 13, cy + 2, false, 0, .72f);
            Draw.Text("×" + Num(w.Grenades), hx + 25, cy, 15, DrawList.Cream);

            float rx = PauseX;
            Draw.Panel(rx - 15, y0 - 3, 30, 30);
            Draw.Rect(rx - 6, y0 + 5, 4, 14, DrawList.Cream);
            Draw.Rect(rx + 2, y0 + 5, 4, 14, DrawList.Cream);
            rx -= 20;
            Draw.Panel(rx - 58, y0, 58, h);
            Draw.Sprite(Atlas["coin0"], rx - 46, cy);
            Draw.Text(Num(w.CoinsWon), rx - 35, cy, 15, DrawList.Gold, 0, 0, 30);
            rx -= 63;
            Draw.Panel(rx - 54, y0, 54, h);
            Draw.Sprite(Atlas["dan_f1"], rx - 42, cy + 9, false, 0, .5f);
            Draw.Text(Num(w.Saved) + "/" + Num(w.Villagers.Count), rx - 31, cy, 15, DrawList.Cream);

            if (Overlay != Overlay.None) return;
            if (countdown > 0)
            {
                Draw.Text(Num((int)Math.Ceiling(countdown)), ViewW / 2, 150, 80, DrawList.Gold, 1, 0x2C3350FF);
                return;
            }
            if (w.Outcome != Outcome.Playing) return;
            if (w.ArenaMessage > 0) Banner("arena");
            else if (w.GoMessage > 0) Banner("go");
            else
            {
                foreach (var t in w.Level.Hints)
                {
                    if (w.X < t.X0 || w.X > t.X1) continue;
                    HintBox(t);
                    break;
                }
            }
        }

        void Bar(float bx, float by, float bw, float bh, float v, uint color)
        {
            Draw.Rect(bx - 1, by - 1, bw + 2, bh + 2, 0x0E1830FF);
            Draw.Rect(bx, by, bw * M.Clamp(v, 0, 1), bh, color);
            Draw.Rect(bx, by, bw * M.Clamp(v, 0, 1), 2, 0xFFFFFF70);
        }

        void Banner(string key)
        {
            string s = Loc.T(key);
            float w = Atlas.TextWidth(s, 20) + 44;
            Draw.Panel((ViewW - w) / 2, 74, w, 36, 0xB23450F0);
            Draw.Text(s, ViewW / 2, 92, 20, 0xFFFFFFFF, 1);
        }

        void HintBox(Hint t)
        {
            string s = Loc.T(t.Key);
            bool hand = t.Key != "hint_auto";
            float w = Atlas.TextWidth(s, 18) + (hand ? 60 : 32), bx = (ViewW - w) / 2;
            Draw.Panel(bx, 74, w, 34);
            if (hand) Draw.Sprite(Atlas[t.Hold ? "handhold" : "hand"], bx + 22, 92 + (t.Hold ? 0 : M.Floor(M.Sin(time * 7) * 2)));
            Draw.Text(s, bx + (hand ? 42 : 16), 91, 18, DrawList.Gold);
        }
    }
}
