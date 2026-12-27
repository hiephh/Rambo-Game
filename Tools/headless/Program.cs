using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using DoiLacHong.Core;

namespace DoiLacHong.Headless
{
    /// <summary>
    /// Runs the real game core without Unity.
    ///   dotnet run -- test                    checks levels, texts, saves, input and plays every level
    ///   dotnet run -- shots OUT [vi|en]       writes frames for Tools/headless/render.py
    /// </summary>
    static class Program
    {
        static Atlas atlas;
        static string root;
        static int failed;

        static int Main(string[] args)
        {
            root = Directory.GetCurrentDirectory();
            while (!Directory.Exists(Path.Combine(root, "Assets"))) root = Path.GetDirectoryName(root);
            atlas = Atlas.Parse(File.ReadAllText(Path.Combine(root, "Assets/Resources/Art/atlas.txt")));
            if (args.Length > 1 && args[0] == "shots") Shots.Write(atlas, args[1], args.Length > 2 && args[2] == "en");
            else Test();
            return failed == 0 ? 0 : 1;
        }

        static void Check(bool ok, string what)
        {
            if (!ok) failed++;
            if (!ok || Verbose) Console.WriteLine((ok ? "ok    " : "FAIL  ") + what);
        }

        const bool Verbose = true;

        static void Test()
        {
            Texts();
            Saves();
            LevelRules();
            Input();
            Menus();
            Play();
            Console.WriteLine(failed == 0 ? "ALL PASSED" : failed + " FAILED");
        }

        static void Texts()
        {
            var bad = Loc.Table.Where(p => p.Value.Length != 2 || p.Value.Any(string.IsNullOrWhiteSpace)).Select(p => p.Key).ToList();
            Check(bad.Count == 0, "every text exists in Vietnamese and English " + string.Join(",", bad));
            var missing = Loc.Table.SelectMany(p => p.Value).SelectMany(s => s).Where(c => !atlas.HasGlyph(c)).Distinct().ToList();
            Check(missing.Count == 0, "the font has every letter " + string.Join(" ", missing));
        }

        static void Saves()
        {
            var s = new SaveData { Coins = 321, GearOwned = 5, GearWorn = 4, Language = 1, Music = false, HoldIndex = 2 };
            s.Stars[2] = 7;
            s.Ranks[1] = 3;
            Check(SaveData.Read(s.Write()).Write() == s.Write(), "a save reads back unchanged");
            foreach (var junk in new[] { null, "", "x", "coins=-5;stars=9,9;hold=99;lang=8;worn=255;ranks=-1,77,a", ";;;=;=" })
            {
                var r = SaveData.Read(junk);
                Check(r.Coins >= 0 && r.HoldIndex < 3 && r.GearWorn == 0 && r.Ranks.All(v => v >= 0 && v <= 5), "damaged save is harmless: " + junk);
            }
        }

        static void LevelRules()
        {
            for (int i = 0; i < Levels.Count; i++)
            {
                var lv = Levels.Build(i);
                string n = "level " + (i + 1) + ": ";
                Check(lv.Villagers.Count == 3, n + "3 villagers");
                Check(lv.Finish > lv.Checkpoint && lv.Checkpoint > 0, n + "checkpoint and end");
                Check(lv.Arenas.Count == 1 && lv.Arenas[0].Width >= 860, n + "arena wider than the widest view");
                float seconds = lv.Finish / Defs.RunSpeed;
                Check(seconds > 45 && seconds < 120, n + "length " + seconds.ToString("0") + " s of running");
                foreach (var p in lv.Props) if (p.Sprite != "gate") { var _ = atlas[p.Sprite]; }
                foreach (var h in lv.Hints) { var _ = Loc.T(h.Key); }
                bool safe = lv.Enemies.All(e => lv.Grounds.Any(g => e.X > g.X0 + 10 && e.X < g.X1 - 10)) && lv.Villagers.All(e => lv.Grounds.Any(g => e.X > g.X0 && e.X < g.X1));
                Check(safe, n + "nobody stands over a gap");
            }
        }

        static void Wait(Game g, float seconds, bool down = false, float x = 300, float y = 200)
        {
            for (float t = 0; t < seconds; t += Game.Tick) g.Frame(Game.Tick, new Finger { Down = down, X = x, Y = y }, 640);
        }

        static void Tap(Game g, float x, float y)
        {
            Wait(g, .06f, true, x, y);
            Wait(g, .03f, false, x, y);
        }

        static void Input()
        {
            var g = new Game(atlas, new SaveData(), true);
            g.StartLevel(0);
            Wait(g, 1);
            Check(g.World.OnGround, "stands on the ground");
            Wait(g, .06f, true);
            Check(g.World.OnGround, "no jump while the finger is still down");
            Wait(g, .034f);
            Check(!g.World.OnGround, "jumps within 50 ms after the finger is lifted");
            Wait(g, .25f);
            float y0 = g.World.Y;
            Tap(g, 100, 300);
            Check(g.World.Vy < 0 && g.World.Y < y0 + 20, "second tap in the air: double jump");
            Wait(g, 1.2f);
            Wait(g, .3f, true);
            float x0 = g.World.X;
            Check(g.World.Ducking, "holding ducks");
            Wait(g, .4f, true);
            Check(Math.Abs(g.World.X - x0) < .5f, "holding stops the hero");
            Wait(g, .05f);
            Check(!g.World.Ducking && g.World.OnGround && g.World.X > x0, "runs on after the finger is lifted, without a jump");
            Tap(g, 640 - 25, 20);
            Check(g.Overlay == Overlay.Pause && g.World.OnGround, "pause button pauses and does not jump");
            float px = g.World.X;
            Wait(g, 1);
            Check(g.World.X == px, "nothing moves while paused");
            g.Back();
            Wait(g, 2.5f);
            Check(g.World.X == px, "counts down before going on");
            Wait(g, 1);
            Check(g.World.X > px, "goes on after the countdown");
        }

        static void Menus()
        {
            // English is the default on a phone that is not Vietnamese, and the choice is kept
            var save = new SaveData { Coins = 1000 };
            var g = new Game(atlas, save, false);
            Wait(g, .3f);
            Check(Loc.Current == Lang.En, "English on an English phone");
            Tap(g, 640 - 29, 27);
            Check(g.Overlay == Overlay.Settings, "settings open");
            Wait(g, .3f);
            Tap(g, 430, 88);
            Check(Loc.Current == Lang.Vi && SaveData.Read(save.Write()).Language == 0, "language button switches to Vietnamese");
            g.Back();
            Tap(g, 300, 200);
            Check(g.Screen == Screen.Map, "tap to start opens the map");
            Wait(g, .3f);
            Tap(g, 400, 160);
            Check(g.Screen == Screen.Map, "a locked level does not start");
            Tap(g, 320, 306);
            Check(g.Screen == Screen.Gear, "gear opens");
            Wait(g, .3f);
            for (int i = 0; i < 11; i++)
            {
                Tap(g, 214 + 50 + i % 4 * 106, 100 + i / 4 * 101);
                int before = save.Coins;
                save.Coins = 1000;
                Tap(g, 106, 322);
                Check(save.Coins < 1000 && (i < 8 ? save.Owns((Gear)i) && save.Wears((Gear)i) : save.Ranks[i - 8] == 1), "buys card " + (i + 1));
            }
            save.Coins = 0;
            Tap(g, 106, 322);
            Check(save.Coins == 0 && save.Ranks[2] == 1, "nothing is sold without coins");
            Wait(g, .3f);
            Tap(g, 44, 27);
            Check(g.Screen == Screen.Map, "back to the map");
            Wait(g, .3f);
            Tap(g, 80, 160);
            Check(g.Screen == Screen.Play, "first level starts");
        }

        sealed class Run
        {
            public bool Won;
            public float Seconds;
            public int Hearts, Saved, Coins, Deaths, MostEnemies, MostCmds;
            public string Where = "";
        }

        static Run PlayLevel(int level, Bot bot, SaveData save, float viewW)
        {
            var g = new Game(atlas, save, true);
            g.Frame(.01f, new Finger(), viewW);
            g.StartLevel(level);
            var r = new Run();
            int hp = g.World.Hp;
            for (float t = 0; t < 420; t += Game.Tick)
            {
                bool down = bot != null && bot.Step(g.World, Game.Tick);
                g.Frame(Game.Tick, new Finger { Down = down, X = 300, Y = 200 }, viewW);
                r.Seconds = t;
                r.MostEnemies = Math.Max(r.MostEnemies, g.World.Enemies.Count(e => e.Awake));
                r.MostCmds = Math.Max(r.MostCmds, g.Draw.Cmds.Count);
                if (g.World.Hp < hp) r.Where += " " + (g.World.X / 48).ToString("0", CultureInfo.InvariantCulture);
                hp = g.World.Hp;
                if (g.Overlay == Overlay.Over)
                {
                    r.Deaths++;
                    break;
                }
                if (g.Overlay == Overlay.Result) { r.Won = true; break; }
            }
            r.Hearts = g.World.Hp;
            r.Saved = g.World.Saved;
            r.Coins = save.Coins;
            return r;
        }

        static void Play()
        {
            foreach (var width in new[] { 640f, 780f, 840f })
                for (int i = 0; i < Levels.Count; i++)
                {
                    var r = PlayLevel(i, new Bot(1), new SaveData(), width);
                    Check(r.Won, $"level {i + 1} at width {width}: careful player wins, {r.Seconds:0} s, hearts {r.Hearts}, villagers {r.Saved}, coins {r.Coins}, enemies {r.MostEnemies}, commands {r.MostCmds}, hurt at{r.Where}");
                }
            for (int i = 0; i < Levels.Count; i++)
            {
                int won = 0, best = 0;
                const int n = 40;
                float hearts = 0;
                for (int s = 0; s < n; s++)
                {
                    var r = PlayLevel(i, new Bot(100 + s, .35, .18f, false), new SaveData(), 760);
                    if (r.Won) won++;
                    hearts += r.Hearts;
                    best = Math.Max(best, r.Saved);
                }
                Check(won >= n * .4, $"level {i + 1}: clumsy player who misses a third of the shots wins {won}/{n} without a continue, {hearts / n:0.0} hearts left");
                var idle = PlayLevel(i, null, new SaveData(), 760);
                Check(!idle.Won, $"level {i + 1}: never touching the screen does not win (reached cell{idle.Where})");
            }
            Revive();
        }

        static void Revive()
        {
            var g = new Game(atlas, new SaveData(), true);
            g.StartLevel(0);
            var bot = new Bot(3);
            while (!g.World.CheckpointDone) g.Frame(Game.Tick, new Finger { Down = bot.Step(g.World, Game.Tick), X = 300, Y = 200 }, 640);
            for (int i = 0; i < 60 * 60 && g.Overlay != Overlay.Over; i++) g.Frame(Game.Tick, new Finger(), 640);
            Check(g.Overlay == Overlay.Over, "out of hearts opens the panel");
            Wait(g, .3f);
            Tap(g, 320, 171);
            Check(g.Overlay == Overlay.None && g.World.Hp == 5 && Math.Abs(g.World.X - g.World.Level.Checkpoint) < 20 && g.World.RevivesUsed == 1, "continues at the checkpoint with all hearts");
            for (int i = 0; i < 60 * 200 && g.Overlay == Overlay.None; i++) g.Frame(Game.Tick, new Finger { Down = bot.Step(g.World, Game.Tick), X = 300, Y = 200 }, 640);
            Check(g.Overlay == Overlay.Result && (g.Save.Stars[0] & 4) == 0 && g.Save.Stars[0] != 0 && g.Save.Unlocked(1), "wins after a continue: no third star, level 2 opens");
        }
    }
}
