using System;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using DoiLacHong.Core;

namespace DoiLacHong.Preview
{
    /// <summary>Hosts the game core in a full-screen view, and stores the progress it asks to keep.</summary>
    [Activity(Name = "com.gametini.doilachong.preview.MainActivity", MainLauncher = true, Exported = true,
              LaunchMode = LaunchMode.SingleTask, ScreenOrientation = ScreenOrientation.SensorLandscape,
              ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.SmallestScreenSize |
                                     ConfigChanges.ScreenLayout | ConfigChanges.Density | ConfigChanges.Keyboard |
                                     ConfigChanges.KeyboardHidden | ConfigChanges.Navigation | ConfigChanges.UiMode)]
    public sealed class MainActivity : Activity
    {
        const string SaveKey = "save";

        Game game;
        GameSurface surface;
        Sound sound;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            Window.AddFlags(WindowManagerFlags.KeepScreenOn);
            if (OperatingSystem.IsAndroidVersionAtLeast(28))
            {
                var a = Window.Attributes;
                a.LayoutInDisplayCutoutMode = LayoutInDisplayCutoutMode.ShortEdges;
                Window.Attributes = a;
            }
            VolumeControlStream = Android.Media.Stream.Music;

            string table;
            using (var r = new System.IO.StreamReader(Assets.Open("Art/atlas.txt"))) table = r.ReadToEnd();
            var atlas = Atlas.Parse(table);
            var prefs = GetPreferences(FileCreationMode.Private);
            bool vietnamese = Java.Util.Locale.Default.Language == "vi";
            game = new Game(atlas, SaveData.Read(prefs.GetString(SaveKey, "")), vietnamese);
            sound = new Sound(this);
            surface = new GameSurface(this, game, AfterFrame);
            SetContentView(surface);
            HideBars();
        }

        void AfterFrame()
        {
            sound.Play(game.Sounds, game.Save.Sound);
            sound.PlayMusic(game.Music, game.Save.Music, game.Overlay == Overlay.Pause ? .25f : .55f);
            game.Sounds.Clear();
            if (game.SaveNeeded)
            {
                game.SaveNeeded = false;
                GetPreferences(FileCreationMode.Private).Edit().PutString(SaveKey, game.Save.Write()).Apply();
            }
            if (game.QuitAsked)
            {
                game.QuitAsked = false;
                Finish();
            }
        }

        void HideBars()
        {
#pragma warning disable CA1422, CS0618 // the only way that works on every version from Android 8
            Window.DecorView.SystemUiFlags = SystemUiFlags.ImmersiveSticky | SystemUiFlags.Fullscreen | SystemUiFlags.HideNavigation |
                                             SystemUiFlags.LayoutStable | SystemUiFlags.LayoutFullscreen | SystemUiFlags.LayoutHideNavigation;
#pragma warning restore CA1422, CS0618
        }

        public override void OnWindowFocusChanged(bool hasFocus)
        {
            base.OnWindowFocusChanged(hasFocus);
            if (hasFocus) HideBars();
            else game.Pause();
        }

#pragma warning disable CA1422, CS0672, CS0618 // the manifest keeps the classic back button
        public override void OnBackPressed() => game.Back();
#pragma warning restore CA1422, CS0672, CS0618

        protected override void OnResume()
        {
            base.OnResume();
            surface.Running = true;
        }

        protected override void OnPause()
        {
            game.Pause();
            surface.Running = false;
            sound.Silence();
            base.OnPause();
        }

        protected override void OnDestroy()
        {
            sound.Release();
            base.OnDestroy();
        }
    }
}
