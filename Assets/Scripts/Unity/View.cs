using System.Collections.Generic;
using DoiLacHong.Core;
using UnityEngine;

namespace DoiLacHong.UnityApp
{
    /// <summary>Shows a DrawList with pooled SpriteRenderers and TextMeshes. One view unit is one world unit.</summary>
    sealed class View
    {
        sealed class Label
        {
            public TextMesh Mesh;
            public MeshRenderer Renderer;
            public string Text;
            public float Size;
            public int Anchor = -1;
        }

        readonly Transform root;
        readonly Camera cam;
        readonly Font font;
        readonly Sprite[] sprites;
        readonly Dictionary<string, Sprite> images = new Dictionary<string, Sprite>();
        readonly List<SpriteRenderer> pool = new List<SpriteRenderer>();
        readonly List<Label> labels = new List<Label>();
        int usedSprites, usedLabels, screenW, screenH;
        Rect safe;
        float pixelsPerUnit = 3;

        public float Width { get; private set; } = Core.Game.MinW;
        public float SafeLeft { get; private set; }
        public float SafeRight { get; private set; }

        public View(Transform parent, Atlas atlas)
        {
            root = parent;
            // black bars for screens outside 16:9 to 21.5:9
            var bars = NewCamera("Bars", -10);
            bars.cullingMask = 0;
            cam = NewCamera("Camera", 0);
            cam.orthographic = true;
            cam.orthographicSize = Core.Game.ViewH / 2;
            cam.gameObject.AddComponent<AudioListener>();

            font = Resources.Load<Font>("Fonts/Baloo2");
            var texture = Resources.Load<Texture2D>("Art/atlas");
            texture.filterMode = FilterMode.Point;
            sprites = new Sprite[atlas.All.Count];
            foreach (var s in atlas.All)
            {
                var r = new Rect(s.X, atlas.Height - s.Y - s.H, s.W, s.H);
                sprites[s.Index] = Sprite.Create(texture, r, new Vector2(s.Px / s.W, 1 - s.Py / s.H), 1, 0, SpriteMeshType.FullRect);
            }
        }

        Camera NewCamera(string name, float depth)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            var c = go.AddComponent<Camera>();
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = Color.black;
            c.depth = depth;
            c.allowHDR = false;
            c.allowMSAA = false;
            return c;
        }

        /// <summary>Adapts the camera to the screen. The view is 360 high and 640 to 860 wide.</summary>
        public void Fit()
        {
            int w = UnityEngine.Screen.width, h = UnityEngine.Screen.height;
            var area = UnityEngine.Screen.safeArea;
            if ((w == screenW && h == screenH && area == safe) || w <= 0 || h <= 0) return;
            screenW = w;
            screenH = h;
            safe = area;
            float wanted = Core.Game.ViewH * w / h;
            Width = Mathf.Clamp(wanted, Core.Game.MinW, Core.Game.MaxW);
            float rw = Mathf.Min(1, Width / wanted), rh = Mathf.Min(1, wanted / Width);
            cam.rect = new Rect((1 - rw) / 2, (1 - rh) / 2, rw, rh);
            cam.transform.position = new Vector3(Width / 2, -Core.Game.ViewH / 2, -10);
            pixelsPerUnit = rh * h / Core.Game.ViewH;
            float bar = (1 - rw) / 2 * w;
            SafeLeft = Mathf.Max(0, area.xMin - bar) / pixelsPerUnit;
            SafeRight = Mathf.Max(0, w - area.xMax - bar) / pixelsPerUnit;
            foreach (var l in labels) l.Size = 0;          // sharp letters for the new size
        }

        public Vector2 ToView(Vector2 screen)
        {
            var p = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 10));
            return new Vector2(p.x, -p.y);
        }

        public void Show(DrawList draw)
        {
            int s = 0, t = 0;
            for (int i = 0; i < draw.Cmds.Count; i++)
            {
                var c = draw.Cmds[i];
                if (c.Kind == CmdKind.Text) ShowText(t++, i, c);
                else ShowSprite(s++, i, c);
            }
            for (int i = s; i < usedSprites; i++) pool[i].enabled = false;
            for (int i = t; i < usedLabels; i++) labels[i].Renderer.enabled = false;
            usedSprites = s;
            usedLabels = t;
        }

        static Color32 ToColor(uint c) => new Color32((byte)(c >> 24), (byte)(c >> 16), (byte)(c >> 8), (byte)c);

        void ShowSprite(int slot, int order, in Cmd c)
        {
            if (slot == pool.Count)
            {
                var go = new GameObject("s");
                go.transform.SetParent(root, false);
                pool.Add(go.AddComponent<SpriteRenderer>());
            }
            var r = pool[slot];
            r.enabled = true;
            r.sprite = c.Kind == CmdKind.Image ? Image(c.Text) : sprites[c.Sprite.Index];
            r.color = ToColor(c.Color);
            r.sortingOrder = order;
            var tr = r.transform;
            tr.localPosition = new Vector3(c.X, -c.Y, 0);
            tr.localRotation = c.Rot == 0 ? Quaternion.identity : Quaternion.Euler(0, 0, -c.Rot * Mathf.Rad2Deg);
            tr.localScale = new Vector3(c.Sx, c.Sy, 1);
        }

        Sprite Image(string name)
        {
            if (images.TryGetValue(name, out var s)) return s;
            var t = Resources.Load<Texture2D>("Art/" + name);
            t.filterMode = FilterMode.Point;
            s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 1), 1, 0, SpriteMeshType.FullRect);
            images[name] = s;
            return s;
        }

        void ShowText(int slot, int order, in Cmd c)
        {
            if (slot == labels.Count)
            {
                var go = new GameObject("t");
                go.transform.SetParent(root, false);
                var l = new Label { Renderer = go.AddComponent<MeshRenderer>(), Mesh = go.AddComponent<TextMesh>() };
                l.Mesh.font = font;
                l.Mesh.richText = false;
                l.Renderer.sharedMaterial = font.material;
                labels.Add(l);
            }
            var b = labels[slot];
            b.Renderer.enabled = true;
            b.Renderer.sortingOrder = order;
            if (b.Size != c.Size)
            {
                b.Size = c.Size;
                int px = Mathf.Max(8, Mathf.RoundToInt(c.Size * pixelsPerUnit));
                b.Mesh.fontSize = px;
                b.Mesh.characterSize = c.Size * 10 / px;   // a TextMesh letter is fontSize * characterSize / 10 high
            }
            if (b.Anchor != c.Anchor)
            {
                b.Anchor = c.Anchor;
                b.Mesh.anchor = c.Anchor == 0 ? TextAnchor.MiddleLeft : c.Anchor == 1 ? TextAnchor.MiddleCenter : TextAnchor.MiddleRight;
            }
            if (b.Text != c.Text)
            {
                b.Text = c.Text;
                b.Mesh.text = c.Text;
            }
            b.Mesh.color = ToColor(c.Color);
            b.Mesh.transform.localPosition = new Vector3(c.X, -c.Y, 0);
        }
    }
}
