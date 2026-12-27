using System;
using System.Globalization;
using System.IO;
using System.Text;
using DoiLacHong.Core;

namespace DoiLacHong.Headless
{
    /// <summary>Writes the draw list of chosen moments as text, one command per line.</summary>
    static class Shots
    {
        static string dir;

        static void Save(Game g, string name)
        {
            var b = new StringBuilder();
            var inv = CultureInfo.InvariantCulture;
            b.AppendFormat(inv, "view {0}\n", g.ViewW);
            foreach (var c in g.Draw.Cmds)
                b.AppendFormat(inv, "{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}\t{7}\t{8}\t{9}\n", c.Kind, c.X, c.Y, c.Sx, c.Sy, c.Rot, c.Size, c.Anchor, c.Color, c.Kind == CmdKind.Sprite ? c.Sprite.Name : c.Text);
            File.WriteAllText(Path.Combine(dir, name + ".txt"), b.ToString());
        }

        static void Run(Game g, float s, Bot bot = null, float w = 640)
        {
            for (float t = 0; t < s; t += Game.Tick)
                g.Frame(Game.Tick, new Finger { Down = bot != null && bot.Step(g.World, Game.Tick), X = 300, Y = 200 }, w);
        }

        static void Tap(Game g, float x, float y, float w = 640)
        {
            for (int i = 0; i < 8; i++) g.Frame(Game.Tick, new Finger { Down = i < 4, X = x, Y = y }, w);
        }

        public static void Write(Atlas atlas, string to, bool english)
        {
            dir = to;
            Directory.CreateDirectory(dir);
            var save = new SaveData { Coins = 345, GearOwned = 0b10000101, GearWorn = 0b00000101 };
            save.Stars[0] = 7;
            save.Stars[1] = 3;
            save.Stars[2] = 1;
            save.Ranks[0] = 2;
            var g = new Game(atlas, save, !english);
            Run(g, .5f);
            Save(g, "00_title");
            Tap(g, 611, 27);
            Run(g, .5f);
            Save(g, "01_settings");
            g.Back();
            Tap(g, 300, 200);
            Run(g, .4f);
            Save(g, "02_map");
            Tap(g, 320, 306);
            Run(g, .4f);
            Tap(g, 214 + 50, 200);
            Save(g, "03_gear");
            g.Back();
            for (int lv = 0; lv < Levels.Count; lv++)
            {
                float w = lv == 2 ? 780 : 640;
                g.Frame(Game.Tick, new Finger(), w);
                g.StartLevel(lv);
                var bot = new Bot(1);
                for (int i = 0; i < 40 && g.Overlay == Overlay.None; i++)
                {
                    Run(g, i == 0 ? 2.5f : 3.3f, bot, w);
                    Save(g, "1" + (lv + 1) + "_" + i.ToString("00"));
                }
                Run(g, 2.5f, null, w);
                Save(g, "2" + (lv + 1) + "_result");
                g.Back();
            }
            g.Frame(Game.Tick, new Finger(), 640);
            g.StartLevel(0);
            Run(g, 5);
            g.Pause();
            Run(g, .5f);
            Save(g, "30_pause");
            g.Back();
            for (int i = 0; i < 6000 && g.Overlay == Overlay.None; i++) g.Frame(Game.Tick, new Finger(), 640);
            Run(g, .5f);
            Save(g, "31_over");
        }
    }
}
