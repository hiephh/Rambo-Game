using System;
using System.Collections.Generic;
using System.Globalization;

namespace DoiLacHong.Core
{
    /// <summary>One sprite of the atlas. Pivot and muzzle are pixels from its top left corner.</summary>
    public sealed class Spr
    {
        public int Index;
        public string Name;
        public int X, Y, W, H;
        public float Px, Py, Mx, My;
    }

    /// <summary>Sprite table and font advances, read from atlas.txt (written by Tools/art/build_assets.py).</summary>
    public sealed class Atlas
    {
        readonly Dictionary<string, Spr> byName = new Dictionary<string, Spr>();
        readonly Dictionary<char, float> advance = new Dictionary<char, float>();
        public readonly List<Spr> All = new List<Spr>();
        public int Width, Height;

        public static Atlas Parse(string text)
        {
            var a = new Atlas();
            var inv = CultureInfo.InvariantCulture;
            foreach (var raw in text.Split('\n'))
            {
                var p = raw.Trim().Split(' ');
                if (p[0] == "a")
                {
                    a.Width = int.Parse(p[1], inv);
                    a.Height = int.Parse(p[2], inv);
                }
                else if (p[0] == "s")
                {
                    var s = new Spr
                    {
                        Index = a.All.Count, Name = p[1],
                        X = int.Parse(p[2], inv), Y = int.Parse(p[3], inv), W = int.Parse(p[4], inv), H = int.Parse(p[5], inv),
                        Px = float.Parse(p[6], inv), Py = float.Parse(p[7], inv), Mx = float.Parse(p[8], inv), My = float.Parse(p[9], inv)
                    };
                    a.All.Add(s);
                    a.byName[s.Name] = s;
                }
                else if (p[0] == "f")
                {
                    a.advance[(char)int.Parse(p[1], inv)] = float.Parse(p[2], inv);
                }
            }
            return a;
        }

        public Spr this[string name]
        {
            get
            {
                if (byName.TryGetValue(name, out var s)) return s;
                throw new KeyNotFoundException("No sprite named " + name);
            }
        }

        public bool HasGlyph(char c) => advance.ContainsKey(c);

        public float TextWidth(string s, float size)
        {
            float w = 0;
            foreach (var c in s) w += advance.TryGetValue(c, out var a) ? a : .6f;
            return w * size;
        }
    }

    public enum CmdKind { Sprite, Text, Image }

    public struct Cmd
    {
        public CmdKind Kind;
        public Spr Sprite;
        public string Text;      // words of a text, or file name of an image
        public float X, Y;       // pivot position; for text the middle of the line
        public float Sx, Sy;     // scale, negative Sx mirrors
        public float Rot;        // radians, clockwise on screen
        public float Size;       // text height
        public int Anchor;       // text: 0 left, 1 centre, 2 right
        public uint Color;       // 0xRRGGBBAA
    }

    /// <summary>
    /// A frame as a list of commands in painter's order. The game core only fills this list, and
    /// Unity (or the headless test tool) shows it. Coordinates: 360 units high, y down.
    /// </summary>
    public sealed class DrawList
    {
        public const uint White = 0xFFFFFFFF;
        public readonly List<Cmd> Cmds = new List<Cmd>(512);
        public readonly Atlas Atlas;
        readonly Spr white;

        public DrawList(Atlas atlas)
        {
            Atlas = atlas;
            white = atlas["white"];
        }

        public void Clear() => Cmds.Clear();

        public void Sprite(Spr s, float x, float y, bool flip = false, float rot = 0, float scale = 1, uint color = White) =>
            Cmds.Add(new Cmd { Kind = CmdKind.Sprite, Sprite = s, X = x, Y = y, Sx = flip ? -scale : scale, Sy = scale, Rot = rot, Color = color });

        public void Rect(float x, float y, float w, float h, uint color)
        {
            if (w > 0 && h > 0)
                Cmds.Add(new Cmd { Kind = CmdKind.Sprite, Sprite = white, X = x, Y = y, Sx = w / white.W, Sy = h / white.H, Color = color });
        }

        public void Image(string name, float x, float y) =>
            Cmds.Add(new Cmd { Kind = CmdKind.Image, Text = name, X = x, Y = y, Sx = 1, Sy = 1, Color = White });

        /// <summary>Writes one line. With maxWidth the text shrinks until it fits.</summary>
        public void Text(string s, float x, float y, float size, uint color, int anchor = 0, uint outline = 0, float maxWidth = 0)
        {
            if (maxWidth > 0)
            {
                var w = Atlas.TextWidth(s, size);
                if (w > maxWidth) size *= maxWidth / w;
            }
            var c = new Cmd { Kind = CmdKind.Text, Text = s, X = x, Y = y, Sx = 1, Sy = 1, Size = size, Anchor = anchor, Color = outline };
            if (outline != 0)
            {
                for (int i = 0; i < 4; i++)
                {
                    c.X = x + (i % 2 == 0 ? -1 : 1);
                    c.Y = y + (i < 2 ? -1 : 1.4f);
                    Cmds.Add(c);
                }
                c.X = x;
                c.Y = y;
            }
            c.Color = color;
            Cmds.Add(c);
        }

        /// <summary>Writes several lines, broken at spaces, and returns how many there were.</summary>
        public int Paragraph(string s, float x, float y, float size, float width, float lineHeight, uint color, int anchor = 0)
        {
            int lines = 0;
            string line = "";
            foreach (var word in s.Split(' '))
            {
                var next = line.Length == 0 ? word : line + " " + word;
                if (line.Length > 0 && Atlas.TextWidth(next, size) > width)
                {
                    Text(line, x, y + lines++ * lineHeight, size, color, anchor);
                    line = word;
                }
                else line = next;
            }
            Text(line, x, y + lines++ * lineHeight, size, color, anchor, 0, width);
            return lines;
        }

        public const uint Ink = 0x2C3350D8, Bronze = 0xE2B045FF, BronzeDark = 0x7A4A18FF, Cream = 0xFFF4D8FF, Gold = 0xFFE9A4FF;

        /// <summary>The navy panel with a bronze rim used by the whole interface.</summary>
        public void Panel(float x, float y, float w, float h, uint fill = Ink)
        {
            Rect(x + 2, y + 1, w - 4, h - 2, fill);
            Rect(x + 1, y + 2, 1, h - 4, fill);
            Rect(x + w - 2, y + 2, 1, h - 4, fill);
            Rect(x + 3, y, w - 6, 1, Bronze);
            Rect(x + 3, y + h - 1, w - 6, 1, BronzeDark);
            Rect(x, y + 3, 1, h - 6, Bronze);
            Rect(x + w - 1, y + 3, 1, h - 6, BronzeDark);
            Rect(x + 1, y + 1, 2, 2, 0xB57A26FF);
            Rect(x + w - 3, y + 1, 2, 2, 0xB57A26FF);
            Rect(x + 1, y + h - 3, 2, 2, 0xB57A26FF);
            Rect(x + w - 3, y + h - 3, 2, 2, 0xB57A26FF);
        }
    }

    public static class M
    {
        public static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v;
        public static float Abs(float v) => v < 0 ? -v : v;
        public static float Sin(float v) => (float)Math.Sin(v);
        public static float Cos(float v) => (float)Math.Cos(v);
        public static float Atan2(float y, float x) => (float)Math.Atan2(y, x);
        public static float Sqrt(float v) => (float)Math.Sqrt(v);
        public static float Lerp(float a, float b, float t) => a + (b - a) * t;
        public static int Floor(float v) => (int)Math.Floor(v);
        public static uint Alpha(uint color, float a) => (color & 0xFFFFFF00) | (uint)(Clamp(a, 0, 1) * (color & 0xFF));
    }

    /// <summary>Small seeded generator, so that a run can be repeated exactly in tests.</summary>
    public sealed class Rng
    {
        uint s;
        public Rng(uint seed) { s = seed == 0 ? 1u : seed; }
        public float Next()
        {
            s ^= s << 13;
            s ^= s >> 17;
            s ^= s << 5;
            return (s & 0xFFFFFF) / 16777216f;
        }
        public float Range(float a, float b) => a + (b - a) * Next();
    }
}
