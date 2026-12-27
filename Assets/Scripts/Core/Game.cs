using System;
using System.Collections.Generic;

namespace DoiLacHong.Core
{
    public enum Screen { Title, Map, Gear, Play }
    public enum Overlay { None, Settings, Pause, Over, Result }

    /// <summary>The state of the single finger the game listens to, in view coordinates.</summary>
    public struct Finger
    {
        public bool Down;
        public float X, Y;
    }

    /// <summary>Screens, menus, one-finger input and the picture of every frame.</summary>
    public sealed partial class Game
    {
        public const float ViewH = 360, MinW = 640, MaxW = 860, Tick = 1f / 60;
        public readonly DrawList Draw;
        public readonly Atlas Atlas;
        public readonly SaveData Save;
        public readonly List<string> Sounds = new List<string>();
        public World World { get; private set; }
        public Screen Screen { get; private set; } = Screen.Title;
        public Overlay Overlay { get; private set; }
        public float ViewW { get; private set; } = 640;
        public float SafeLeft, SafeRight;           // width of notches, in view units
        public bool SaveNeeded;                     // set when progress changed; the host stores it and clears it
        public bool QuitAsked;
        public string Music => Screen == Screen.Play ? World.Level.Music : "music_title";

        readonly Lang phoneLang;
        float time, left, screenAge, overlayAge, countdown;
        bool wasDown, pressed, released, holding, tapQueued, pressOnButton;
        float pressTime, downX, downY, x, y;
        int levelIndex, chosen;

        public Game(Atlas atlas, SaveData save, bool phoneIsVietnamese)
        {
            Atlas = atlas;
            Save = save;
            Draw = new DrawList(atlas);
            phoneLang = phoneIsVietnamese ? Lang.Vi : Lang.En;
            ApplyLanguage();
        }

        void ApplyLanguage() => Loc.Current = Save.Language < 0 ? phoneLang : (Lang)Save.Language;

        // ------------------------------------------------------------ frame
        public void Frame(float dt, Finger f, float viewW)
        {
            // a level keeps the width it started with, because its arenas are measured with it
            ViewW = M.Clamp(viewW, MinW, MaxW);
            dt = Math.Min(dt, .1f);
            time += dt;
            screenAge += dt;
            overlayAge += dt;
            x = f.X;
            y = f.Y;
            pressed = f.Down && !wasDown;
            released = !f.Down && wasDown;
            wasDown = f.Down;
            if (pressed)
            {
                downX = x;
                downY = y;
                pressTime = 0;
                pressOnButton = false;
            }
            else if (f.Down) pressTime += dt;

            Draw.Clear();
            switch (Screen)
            {
                case Screen.Title: TitleScreen(); break;
                case Screen.Map: MapScreen(); break;
                case Screen.Gear: GearScreen(); break;
                case Screen.Play: PlayScreen(dt, f.Down); break;
            }
            if (Overlay == Overlay.Settings) SettingsPanel();
        }

        void PlayScreen(float dt, bool down)
        {
            bool live = Overlay == Overlay.None && countdown <= 0;
            float threshold = Defs.HoldTimes[Save.HoldIndex];
            if (live)
            {
                if (pressed && InPauseButton(x, y)) pressOnButton = true;
                if (!pressOnButton)
                {
                    if (down && pressTime >= threshold) holding = true;
                    if (released && !holding && pressTime < threshold) tapQueued = true;
                }
                if (!down) holding = false;
                left += dt;
                while (left >= Tick)
                {
                    left -= Tick;
                    World.Step(Tick, tapQueued, holding);
                    tapQueued = false;
                }
                foreach (var s in World.Sounds) Play(s);
                World.Sounds.Clear();
                if (World.Outcome == Outcome.Finished) Finish();
                else if (World.DeathShown) Open(Overlay.Over);
            }
            else if (countdown > 0 && Overlay == Overlay.None) countdown -= dt;

            DrawWorld();
            DrawHud();
            if (released && pressOnButton && live && InPauseButton(x, y)) Pause();
            switch (Overlay)
            {
                case Overlay.Pause: PausePanel(); break;
                case Overlay.Over: OverPanel(); break;
                case Overlay.Result: ResultPanel(); break;
            }
        }

        // ------------------------------------------------------------ flow
        void Play(string sound)
        {
            if (!Sounds.Contains(sound)) Sounds.Add(sound);
        }

        void Go(Screen s)
        {
            Screen = s;
            Overlay = Overlay.None;
            screenAge = 0;
        }

        void Open(Overlay o)
        {
            Overlay = o;
            overlayAge = 0;
        }

        public void StartLevel(int index)
        {
            levelIndex = index;
            World = new World(Atlas, Levels.Build(index), Save, ViewW, (uint)(1000 + index));
            countdown = left = 0;
            holding = tapQueued = false;
            pressOnButton = true;            // the touch that started the level does not make the hero jump
            Go(Screen.Play);
        }

        /// <summary>Called by the pause button, the back key, and when the app goes to the background.</summary>
        public void Pause()
        {
            if (Screen != Screen.Play || Overlay != Overlay.None) return;
            holding = tapQueued = false;
            pressOnButton = true;
            Open(Overlay.Pause);
        }

        void Resume()
        {
            Overlay = Overlay.None;
            countdown = 3;
            pressOnButton = true;
        }

        public void Back()
        {
            if (Overlay == Overlay.Settings) CloseSettings();
            else if (Overlay == Overlay.Pause) Resume();
            else if (Overlay == Overlay.Over) LeaveLevel();
            else if (Overlay == Overlay.Result) Go(Screen.Map);
            else if (Screen == Screen.Play) Pause();
            else if (Screen == Screen.Gear) Go(Screen.Map);
            else if (Screen == Screen.Map) Go(Screen.Title);
            else QuitAsked = true;
        }

        void CloseSettings()
        {
            Overlay = Overlay.None;
            SaveNeeded = true;
        }

        /// <summary>Coins picked up in an unfinished level are kept.</summary>
        void LeaveLevel()
        {
            Bank();
            Go(Screen.Map);
        }

        void Bank()
        {
            Save.Coins += World.CoinsWon;
            World.CoinsWon = 0;
            SaveNeeded = true;
        }

        int resultStars, resultCoins;

        void Finish()
        {
            resultStars = SaveData.StarClear | (World.Saved >= World.Villagers.Count ? SaveData.StarVillagers : 0) | (World.RevivesUsed == 0 ? SaveData.StarNoRevive : 0);
            int fresh = resultStars & ~Save.Stars[levelIndex];
            for (int i = 1; i < 8; i *= 2) if ((fresh & i) != 0) World.CoinsWon += 20;
            Save.Stars[levelIndex] |= resultStars;
            resultCoins = World.CoinsWon;
            Bank();
            Play("win");
            Open(Overlay.Result);
        }

        // ------------------------------------------------------------ widgets
        static bool Inside(float px, float py, float bx, float by, float w, float h) => px >= bx && px <= bx + w && py >= by && py <= by + h;

        /// <summary>True in the frame in which a finger that went down on the box is lifted inside it.</summary>
        bool Hit(float bx, float by, float w, float h) =>
            released && screenAge > .15f && Inside(downX, downY, bx, by, w, h) && Inside(x, y, bx, by, w, h);

        bool Pressing(float bx, float by, float w, float h) => wasDown && Inside(downX, downY, bx, by, w, h);

        const uint Orange = 0xE8762CFF, Teal = 0x2F8F8AFF, Navy = 0x2C3350F0;

        bool Button(string label, float cx, float cy, float w, float h, uint fill, float size = 17)
        {
            float bx = cx - w / 2, by = cy - h / 2;
            float push = Pressing(bx, by, w, h) ? 1.5f : 0;
            Draw.Panel(bx, by + push, w, h, fill);
            Draw.Rect(bx + 4, by + 3 + push, w - 8, 2, 0xFFFFFF40);
            Draw.Text(label, cx, cy + push, size, 0xFFFFFFFF, 1, 0, w - 14);
            if (!Hit(bx, by, w, h)) return false;
            Play("click");
            return true;
        }

        bool IconButton(string sprite, float cx, float cy, float size = 34)
        {
            float push = Pressing(cx - size / 2, cy - size / 2, size, size) ? 1.5f : 0;
            Draw.Panel(cx - size / 2, cy - size / 2 + push, size, size);
            Draw.Sprite(Atlas[sprite], cx, cy + push, false, 0, 1.2f);
            if (!Hit(cx - size / 2, cy - size / 2, size, size)) return false;
            Play("click");
            return true;
        }

        void CoinBox(float right, float cy)
        {
            string n = Num(Save.Coins);
            float w = Math.Max(64, Atlas.TextWidth(n, 16) + 40);
            Draw.Panel(right - w, cy - 13, w, 26);
            Draw.Sprite(Atlas["coin0"], right - w + 15, cy);
            Draw.Text(n, right - 10, cy, 16, DrawList.Gold, 2);
        }

        void Dim(float a) => Draw.Rect(0, 0, ViewW, ViewH, M.Alpha(0x16203CFF, a * Math.Min(1, overlayAge * 6)));

        static readonly string[] nums = new string[1000];
        static string Num(int n)
        {
            if (n < 0 || n >= nums.Length) return n.ToString();
            return nums[n] ?? (nums[n] = n.ToString());
        }

        // ------------------------------------------------------------ menus
        void TitleScreen()
        {
            float cx = ViewW / 2;
            Draw.Image("bg_title", M.Floor(-86 * (900 - ViewW) / 260), 0);
            float rx = cx + 142;
            Draw.Sprite(Atlas[Loc.Current == Lang.Vi ? "title_vi" : "title_en"], M.Floor(rx), 56 + M.Floor(M.Sin(time * 1.6f) * 2.5f));
            string s = Loc.T("tap_start");
            float w = Atlas.TextWidth(s, 19) + 66;
            Draw.Panel(rx - w / 2, 262, w, 36);
            Draw.Sprite(Atlas["hand"], rx - w / 2 + 24, 280 + M.Floor(M.Sin(time * 5) * 2));
            Draw.Text(s, rx + 16, 280, 19, M.Alpha(DrawList.Gold, .75f + .25f * M.Sin(time * 4)), 1);
            float right = ViewW - 12 - SafeRight;
            bool cog = IconButton("cog", right - 17, 27);
            Draw.Panel(right - 82, 10, 40, 34);
            Draw.Text("12+", right - 62, 27, 16, 0xFFFFFFFF, 1);
            if (Overlay != Overlay.None) return;
            if (cog) Open(Overlay.Settings);
            else if (Hit(0, 50, ViewW, ViewH)) { Play("click"); Go(Screen.Map); }
        }

        void MenuBackground()
        {
            Draw.Image("bg1_sky", 0, 0);
            Tile("bg1_cloud", -time * 4);
            Tile("bg1_far", 0);
            Tile("bg1_near", 0);
            Draw.Rect(0, 0, ViewW, ViewH, 0xE6F5F990);
        }

        void MenuTop(string title)
        {
            if (Button(Loc.T("back"), SafeLeft + 44, 27, 64, 34, Teal, 15) && Overlay == Overlay.None) Back();
            Draw.Text(Loc.T(title), ViewW / 2, 27, 26, 0x22305AFF, 1);
        }

        void MapScreen()
        {
            MenuBackground();
            float right = ViewW - 12 - SafeRight;
            MenuTop("choose_level");
            if (Screen != Screen.Map) return;
            bool cog = IconButton("cog", right - 17, 27);
            CoinBox(right - 42, 27);
            float gap = 10, w = 142, total = Levels.Count * w + (Levels.Count - 1) * gap, x0 = M.Floor((ViewW - total) / 2);
            for (int i = 0; i < Levels.Count; i++)
            {
                float bx = x0 + i * (w + gap), by = 70;
                bool open = Save.Unlocked(i);
                float push = open && Pressing(bx, by, w, 186) ? 2 : 0;
                Draw.Panel(bx, by + push, w, 186, open ? 0x2C3350F4u : 0x55607CF0u);
                Draw.Rect(bx + 11, by + 11 + push, 120, 69, 0xFFFFFFFF);
                Draw.Sprite(Atlas[ThumbNames[i]], bx + 13, by + 13 + push, false, 0, 1, open ? 0xFFFFFFFF : 0x9AA6B8FFu);
                Draw.Text(Loc.T("level") + " " + Num(i + 1), bx + w / 2, by + 96 + push, 14, 0xA4ECFFFF, 1);
                Draw.Text(Loc.T(LevelNames[i]), bx + w / 2, by + 116 + push, 17, 0xFFFFFFFF, 1, 0, w - 14);
                if (open)
                {
                    for (int k = 0; k < 3; k++)
                        Draw.Sprite(Atlas[(Save.Stars[i] & (1 << k)) != 0 ? "star_big" : "star_off"], bx + w / 2 + (k - 1) * 38, by + 156 + push, false, 0, .78f);
                    if (Hit(bx, by, w, 186) && Overlay == Overlay.None)
                    {
                        Play("click");
                        StartLevel(i);
                        return;
                    }
                }
                else Draw.Sprite(Atlas["lock"], bx + w / 2, by + 154, false, 0, 1.4f);
            }
            if (Button(Loc.T("gear"), ViewW / 2, 306, 190, 46, Orange, 20) && Overlay == Overlay.None) Go(Screen.Gear);
            if (cog && Overlay == Overlay.None) Open(Overlay.Settings);
        }

        static readonly string[] ThumbNames = { "thumb1", "thumb2", "thumb3", "thumb4" };
        static readonly string[] LevelNames = { "level1", "level2", "level3", "level4" };

        /// <summary>Eleven cards: eight pieces of gear, then three upgrades. The chosen one is explained on the left.</summary>
        void GearScreen()
        {
            MenuBackground();
            MenuTop("gear");
            if (Screen != Screen.Gear) return;
            CoinBox(ViewW - 12 - SafeRight, 27);
            float x0 = M.Floor((ViewW - 624) / 2);
            int gears = Defs.Gears.Length;

            // left: hero and the chosen item
            Draw.Panel(x0, 54, 196, 296, Navy);
            Draw.Rect(x0 + 8, 62, 180, 128, 0x9CD9EFFF);
            Draw.Rect(x0 + 8, 176, 180, 14, 0x7FD05CFF);
            float hx = x0 + 98, hy = 184;
            Draw.Sprite(Atlas["hero_full"], hx, hy, false, 0, .68f, Save.GearWorn != 0 ? 0xFFFFFFFFu : 0xFFFFFF00u);
            if (Save.GearWorn == 0) Draw.Sprite(Atlas["hero_big"], hx, hy, false, 0, .56f);
            bool isGear = chosen < gears;
            string key = isGear ? Defs.Gears[chosen].Key : Defs.RankKeys[chosen - gears];
            Draw.Text(Loc.T(key), x0 + 98, 206, 17, DrawList.Gold, 1, 0, 180);
            Draw.Paragraph(Loc.T(key + "_d"), x0 + 98, 227, 14, 176, 17, 0xFFFFFFFF, 1);
            float cy = 322;
            if (isGear)
            {
                var g = (Gear)chosen;
                if (Save.Owns(g))
                {
                    if (Button(Loc.T(Save.Wears(g) ? "take_off" : "wear"), x0 + 98, cy, 168, 40, Teal))
                    {
                        Save.GearWorn ^= 1 << chosen;
                        SaveNeeded = true;
                    }
                }
                else if (BuyButton("buy", x0 + 98, cy, Defs.Gears[chosen].Price))
                {
                    Save.GearOwned |= 1 << chosen;
                    Save.GearWorn |= 1 << chosen;
                }
            }
            else
            {
                int r = chosen - gears, rank = Save.Ranks[r];
                Draw.Text(Loc.T("rank") + " " + Num(rank) + "/" + Num(Defs.MaxRank), x0 + 98, 284, 15, 0xA4ECFFFF, 1);
                if (rank >= Defs.MaxRank) Draw.Text(Loc.T("max_rank"), x0 + 98, cy, 17, DrawList.Gold, 1);
                else if (BuyButton("upgrade", x0 + 98, cy, Defs.RankPrices[rank])) Save.Ranks[r]++;
            }

            // right: cards
            float cw = 100, ch = 94, gx = x0 + 206;
            for (int i = 0; i < gears + 3; i++)
            {
                float bx = gx + i % 4 * (cw + 6), by = 54 + i / 4 * (ch + 7);
                bool own = i < gears ? Save.Owns((Gear)i) : Save.Ranks[i - gears] > 0;
                if (i == chosen) Draw.Rect(bx - 2, by - 2, cw + 4, ch + 4, Orange);
                Draw.Panel(bx, by, cw, ch, own ? 0xFFFFFFFFu : 0xF1F6F8E8u);
                Draw.Sprite(Atlas[i < gears ? Defs.Gears[i].Key : Defs.RankIcons[i - gears]], bx + cw / 2 + (i < gears ? 0 : -3), by + 28, false, 0, i < gears ? .85f : i == gears + 1 ? 1.2f : .9f);
                string name = Loc.T(i < gears ? Defs.Gears[i].Key : Defs.RankKeys[i - gears]);
                bool two = Atlas.TextWidth(name, 13) > cw - 12;
                Draw.Paragraph(name, bx + cw / 2, by + (two ? 55 : 61), 13, cw - 12, 13, 0x22305AFF, 1);
                if (i >= gears)
                {
                    for (int k = 0; k < Defs.MaxRank; k++) Draw.Rect(bx + 20 + k * 13, by + 80, 9, 6, k < Save.Ranks[i - gears] ? Orange : 0xB8C6D0FFu);
                }
                else if (own) Draw.Text(Loc.T(Save.Wears((Gear)i) ? "worn" : "owned"), bx + cw / 2, by + 83, 12, Save.Wears((Gear)i) ? 0x1F8A5CFFu : 0x6A7890FFu, 1);
                else
                {
                    Draw.Sprite(Atlas["coin0"], bx + cw / 2 - 16, by + 83, false, 0, .8f);
                    Draw.Text(Num(Defs.Gears[i].Price), bx + cw / 2 - 5, by + 83, 13, 0xA8641CFF);
                }
                if (Hit(bx, by, cw, ch) && i != chosen)
                {
                    chosen = i;
                    Play("click");
                }
            }
        }

        bool BuyButton(string label, float cx, float cy, int price)
        {
            bool can = Save.Coins >= price;
            bool hit = Button("", cx, cy, 168, 40, can ? Orange : 0x6A7890FFu);
            float w = Atlas.TextWidth(Loc.T(label), 17), n = Atlas.TextWidth(Num(price), 17), x0 = cx - (w + n + 26) / 2;
            Draw.Text(Loc.T(label), x0, cy, 17, 0xFFFFFFFF);
            Draw.Sprite(Atlas["coin0"], x0 + w + 14, cy);
            Draw.Text(Num(price), x0 + w + 26, cy, 17, DrawList.Gold);
            if (!hit) return false;
            if (!can)
            {
                Sounds.Remove("click");
                Play("deny");
                return false;
            }
            Save.Coins -= price;
            SaveNeeded = true;
            Play("pick");
            return true;
        }

        // ------------------------------------------------------------ panels over a screen
        float PanelBox(string title, float w, float h)
        {
            float bx = M.Floor((ViewW - w) / 2), by = M.Floor((ViewH - h) / 2);
            Draw.Panel(bx, by, w, h, 0x2C3350F8);
            Draw.Text(Loc.T(title), ViewW / 2, by + 27, 24, DrawList.Gold, 1);
            return by;
        }

        /// <summary>The settings lie over the title and the map; those screens ignore touches meanwhile.</summary>
        void SettingsPanel()
        {
            Dim(.55f);
            float by = PanelBox("settings", 420, 316), lx = ViewW / 2 - 190, rx = ViewW / 2 + 110;
            float ry = by + 66;
            Row("language", lx, ry);
            if (Button(Loc.T("lang_name"), rx, ry, 150, 34, Orange, 16))
            {
                Save.Language = Loc.Current == Lang.Vi ? 1 : 0;
                ApplyLanguage();
            }
            ry += 41;
            Row("music", lx, ry);
            if (Toggle(rx, ry, Save.Music)) Save.Music = !Save.Music;
            ry += 41;
            Row("sound", lx, ry);
            if (Toggle(rx, ry, Save.Sound)) Save.Sound = !Save.Sound;
            ry += 41;
            Row("shake", lx, ry);
            if (Toggle(rx, ry, Save.Shake)) Save.Shake = !Save.Shake;
            ry += 41;
            Row("hold_time", lx, ry);
            if (Button(Loc.T(HoldNames[Save.HoldIndex]), rx, ry, 150, 34, Teal, 16)) Save.HoldIndex = (Save.HoldIndex + 1) % Defs.HoldTimes.Length;
            if (Button(Loc.T("close"), ViewW / 2, by + 288, 150, 38, Orange) && overlayAge > .15f) CloseSettings();
        }

        static readonly string[] HoldNames = { "hold0", "hold1", "hold2" };

        void Row(string key, float lx, float ry) => Draw.Text(Loc.T(key), lx, ry, 16, 0xFFFFFFFF, 0, 0, 205);

        bool Toggle(float cx, float cy, bool on) => Button(Loc.T(on ? "on" : "off"), cx, cy, 150, 34, on ? Teal : 0x6A7890FFu, 16);

        void PausePanel()
        {
            Dim(.5f);
            float by = PanelBox("paused", 300, 218);
            if (Button(Loc.T("resume"), ViewW / 2, by + 76, 240, 44, Orange, 19)) Resume();
            else if (Button(Loc.T("restart"), ViewW / 2, by + 128, 240, 40, Teal)) { Bank(); StartLevel(levelIndex); }
            else if (Button(Loc.T("to_map"), ViewW / 2, by + 178, 240, 40, Teal)) LeaveLevel();
        }

        void OverPanel()
        {
            Dim(.55f);
            float by = PanelBox("over", 340, 214);
            int n = Defs.Revives - World.RevivesUsed;
            if (n > 0)
            {
                Draw.Text(Loc.T("revives_left").Replace("{0}", Num(n)), ViewW / 2, by + 56, 15, 0xFFFFFFFF, 1);
                if (Button(Loc.T("revive"), ViewW / 2, by + 98, 290, 48, Orange, 18))
                {
                    World.Revive();
                    pressOnButton = true;
                    holding = false;
                    Overlay = Overlay.None;
                    return;
                }
            }
            else
            {
                Draw.Text(Loc.T("no_revives"), ViewW / 2, by + 56, 15, 0xFFFFFFFF, 1);
                if (Button(Loc.T("restart"), ViewW / 2, by + 98, 290, 48, Orange, 18)) { Bank(); StartLevel(levelIndex); return; }
            }
            if (Button(Loc.T("to_map"), ViewW / 2, by + 168, 220, 40, Teal)) LeaveLevel();
        }

        void ResultPanel()
        {
            Dim(.45f);
            float by = PanelBox("clear", 400, 300);
            for (int i = 0; i < 3; i++)
            {
                bool got = (resultStars & (1 << i)) != 0;
                float t = M.Clamp((overlayAge - .35f - i * .35f) * 5, 0, 1), sx = ViewW / 2 + (i - 1) * 74;
                Draw.Sprite(Atlas["star_off"], sx, by + 76, false, 0, 1.15f);
                if (got && t > 0) Draw.Sprite(Atlas["star_big"], sx, by + 76, false, 0, 1.15f + (1 - t) * 1.2f, M.Alpha(DrawList.White, t));
                float ry = by + 122 + i * 21;
                Draw.Sprite(Atlas[got ? "star_big" : "star_off"], ViewW / 2 - 132, ry, false, 0, .36f);
                Draw.Text(Loc.T(StarTexts[i]), ViewW / 2 - 116, ry, 15, got ? 0xFFFFFFFFu : 0x9FB0C8FFu);
            }
            Draw.Text(Loc.T("coins_won"), ViewW / 2 - 140, by + 193, 16, 0xFFFFFFFF);
            Draw.Sprite(Atlas["coin0"], ViewW / 2 + 92, by + 193);
            Draw.Text("+" + Num((int)(resultCoins * M.Clamp(overlayAge - .4f, 0, 1))), ViewW / 2 + 104, by + 193, 17, DrawList.Gold);
            bool last = levelIndex + 1 >= Levels.Count;
            if (last)
            {
                Draw.Text(Loc.T("demo_end"), ViewW / 2, by + 219, 15, 0xA4ECFFFF, 1, 0, 370);
                if (Button(Loc.T("to_map"), ViewW / 2, by + 262, 220, 44, Orange, 18) && overlayAge > .5f) Go(Screen.Map);
            }
            else
            {
                if (Button(Loc.T("to_map"), ViewW / 2 - 94, by + 250, 174, 44, Teal, 16) && overlayAge > .5f) Go(Screen.Map);
                else if (Button(Loc.T("next"), ViewW / 2 + 94, by + 250, 174, 44, Orange, 18) && overlayAge > .5f) StartLevel(levelIndex + 1);
            }
        }

        static readonly string[] StarTexts = { "star_clear", "star_villagers", "star_revive" };
    }
}
