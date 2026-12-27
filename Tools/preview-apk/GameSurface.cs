using System;
using System.Collections.Generic;
using Android.Content;
using Android.Graphics;
using Android.OS;
using Android.Views;
using DoiLacHong.Core;

namespace DoiLacHong.Preview
{
    /// <summary>
    /// Runs one game frame per screen refresh and paints its DrawList on the hardware canvas.
    /// It has the same view as Assets/Scripts/Unity/View.cs: 360 high, 640 to 860 wide, black bars beyond that.
    /// </summary>
    sealed class GameSurface : View
    {
        readonly Game game;
        readonly Action afterFrame;
        readonly Bitmap atlas;
        readonly Dictionary<string, Bitmap> images = new Dictionary<string, Bitmap>();
        readonly Dictionary<uint, ColorFilter> tints = new Dictionary<uint, ColorFilter>();
        readonly Paint paint = new Paint { AntiAlias = false, FilterBitmap = false, Dither = false };
        readonly Paint words = new Paint(PaintFlags.AntiAlias | PaintFlags.SubpixelText);
        readonly Paint.Align[] aligns = { Paint.Align.Left, Paint.Align.Center, Paint.Align.Right };
        readonly float middle;                 // from the middle of a line to its baseline, for letters of size 1
        readonly Rect from = new Rect();
        readonly RectF to = new RectF();
        float unit = 1, viewW = Game.MinW, barX, barY, touchX, touchY, notchLeft, notchRight, wordSize;
        int finger = -1, wordAlign = -1;
        uint tint = DrawList.White, wordColor;
        bool running, tapped;
        long before;

        public GameSurface(Context context, Game game, Action afterFrame) : base(context)
        {
            this.game = game;
            this.afterFrame = afterFrame;
            atlas = Load("atlas");
            using var face = Typeface.CreateFromAsset(context.Assets, "Fonts/Baloo2.ttf");
            words.SetTypeface(face);
            words.TextSize = 100;
            var m = words.GetFontMetrics();
            middle = -(m.Ascent + m.Descent) / 200;
        }

        public bool Running
        {
            set
            {
                running = value;
                before = 0;
                finger = -1;
                tapped = false;
                if (value) Invalidate();
            }
        }

        Bitmap Load(string name)
        {
            using var s = Context.Assets.Open("Art/" + name + ".png");
            return BitmapFactory.DecodeStream(s, null, new BitmapFactory.Options { InScaled = false });
        }

        // ------------------------------------------------------------ screen and finger
        public override WindowInsets OnApplyWindowInsets(WindowInsets insets)
        {
            if (OperatingSystem.IsAndroidVersionAtLeast(28))
            {
                var c = insets.DisplayCutout;
                notchLeft = c == null ? 0 : c.SafeInsetLeft;
                notchRight = c == null ? 0 : c.SafeInsetRight;
                Fit();
            }
            return base.OnApplyWindowInsets(insets);
        }

        protected override void OnSizeChanged(int w, int h, int oldw, int oldh)
        {
            base.OnSizeChanged(w, h, oldw, oldh);
            Fit();
        }

        void Fit()
        {
            if (Width <= 0 || Height <= 0) return;
            viewW = M.Clamp(Game.ViewH * Width / Height, Game.MinW, Game.MaxW);
            unit = Math.Min(Width / viewW, Height / Game.ViewH);
            barX = (Width - viewW * unit) / 2;
            barY = (Height - Game.ViewH * unit) / 2;
            game.SafeLeft = Math.Max(0, notchLeft - barX) / unit;
            game.SafeRight = Math.Max(0, notchRight - barX) / unit;
        }

        /// <summary>Follows the first finger until it is lifted. Any further finger is ignored.</summary>
        public override bool OnTouchEvent(MotionEvent e)
        {
            int i = e.ActionIndex;
            switch (e.ActionMasked)
            {
                case MotionEventActions.Down:
                    finger = e.GetPointerId(i);
                    tapped = true;             // so that a tap shorter than one frame still counts
                    Follow(e, i);
                    break;
                case MotionEventActions.Move:
                    int k = finger < 0 ? -1 : e.FindPointerIndex(finger);
                    if (k >= 0) Follow(e, k);
                    break;
                case MotionEventActions.PointerUp:
                    if (e.GetPointerId(i) != finger) break;
                    Follow(e, i);
                    finger = -1;
                    break;
                case MotionEventActions.Up:
                    if (finger >= 0) Follow(e, i);
                    finger = -1;
                    break;
                case MotionEventActions.Cancel:
                    finger = -1;
                    break;
            }
            return true;
        }

        void Follow(MotionEvent e, int index)
        {
            touchX = (e.GetX(index) - barX) / unit;
            touchY = (e.GetY(index) - barY) / unit;
        }

        // ------------------------------------------------------------ frame
        protected override void OnDraw(Canvas canvas)
        {
            if (running)
            {
                long now = SystemClock.ElapsedRealtimeNanos();
                float dt = before == 0 ? 0 : (now - before) / 1e9f;
                before = now;
                game.Frame(dt, new Finger { Down = finger >= 0 || tapped, X = touchX, Y = touchY }, viewW);
                tapped = false;
                afterFrame();
            }
            canvas.DrawColor(Color.Black);
            canvas.Translate(barX, barY);
            canvas.Scale(unit, unit);
            canvas.ClipRect(0, 0, viewW, Game.ViewH);
            foreach (var c in game.Draw.Cmds)
            {
                if (c.Kind == CmdKind.Text) Words(canvas, c);
                else if (c.Kind == CmdKind.Image) Picture(canvas, c);
                else Sprite(canvas, c);
            }
            if (running) PostInvalidateOnAnimation();
        }

        static Color ToColor(uint c) => new Color((byte)(c >> 24), (byte)(c >> 16), (byte)(c >> 8), (byte)c);

        void Tint(uint c)
        {
            if (c == tint) return;
            tint = c;
            uint rgb = c >> 8;
            if (!tints.TryGetValue(rgb, out var f)) tints[rgb] = f = rgb == 0xFFFFFF ? null : new LightingColorFilter(new Color((int)rgb), new Color(0));
            paint.SetColorFilter(f);
            paint.Alpha = (int)(c & 255);
        }

        void Sprite(Canvas canvas, in Cmd c)
        {
            if ((c.Color & 255) == 0) return;
            var s = c.Sprite;
            Tint(c.Color);
            from.Set(s.X, s.Y, s.X + s.W, s.Y + s.H);
            if (c.Rot == 0 && c.Sx > 0)
            {
                float x = c.X - s.Px * c.Sx, y = c.Y - s.Py * c.Sy;
                if (x > viewW || x + s.W * c.Sx < 0) return;
                to.Set(x, y, x + s.W * c.Sx, y + s.H * c.Sy);
                canvas.DrawBitmap(atlas, from, to, paint);
                return;
            }
            canvas.Save();
            canvas.Translate(c.X, c.Y);
            if (c.Rot != 0) canvas.Rotate(c.Rot * 180 / MathF.PI);
            canvas.Scale(c.Sx, c.Sy);
            to.Set(-s.Px, -s.Py, s.W - s.Px, s.H - s.Py);
            canvas.DrawBitmap(atlas, from, to, paint);
            canvas.Restore();
        }

        void Picture(Canvas canvas, in Cmd c)
        {
            if (!images.TryGetValue(c.Text, out var b)) images[c.Text] = b = Load(c.Text);
            if (c.X > viewW || c.X + b.Width < 0) return;
            Tint(DrawList.White);
            to.Set(c.X, c.Y, c.X + b.Width, c.Y + b.Height);
            canvas.DrawBitmap(b, null, to, paint);
        }

        void Words(Canvas canvas, in Cmd c)
        {
            if (wordSize != c.Size) words.TextSize = wordSize = c.Size;
            if (wordColor != c.Color)
            {
                wordColor = c.Color;
                words.Color = ToColor(c.Color);
            }
            if (wordAlign != c.Anchor) words.TextAlign = aligns[wordAlign = c.Anchor];
            canvas.DrawText(c.Text, c.X, c.Y + middle * c.Size, words);
        }
    }
}
