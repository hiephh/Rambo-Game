using DoiLacHong.Core;
using UnityEngine;

namespace DoiLacHong.UnityApp
{
    /// <summary>
    /// The only component of the game. It starts by itself in any scene, passes time and one finger
    /// to the core, then shows, plays and stores what the core asks for.
    /// </summary>
    public sealed class Boot : MonoBehaviour
    {
        const string SaveKey = "save";

        Core.Game game;
        View view;
        Sound sound;
        int finger = -1;
        bool touching;
        Vector2 lastTouch;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Launch()
        {
            var go = new GameObject("Game");
            DontDestroyOnLoad(go);
            go.AddComponent<Boot>();
        }

        void Awake()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            UnityEngine.Screen.sleepTimeout = SleepTimeout.NeverSleep;
            var atlas = Atlas.Parse(Resources.Load<TextAsset>("Art/atlas").text);
            var save = SaveData.Read(PlayerPrefs.GetString(SaveKey, ""));
            game = new Core.Game(atlas, save, Application.systemLanguage == SystemLanguage.Vietnamese);
            view = new View(transform, atlas);
            sound = new Sound(gameObject);
        }

        void Update()
        {
            view.Fit();
            game.SafeLeft = view.SafeLeft;
            game.SafeRight = view.SafeRight;
            if (Input.GetKeyDown(KeyCode.Escape)) game.Back();
            game.Frame(Time.unscaledDeltaTime, ReadFinger(), view.Width);
            view.Show(game.Draw);
            sound.Play(game.Sounds, game.Save.Sound);
            sound.PlayMusic(game.Music, game.Save.Music, game.Overlay == Overlay.Pause ? .25f : .55f);
            game.Sounds.Clear();
            if (game.SaveNeeded) Store();
            if (game.QuitAsked)
            {
                game.QuitAsked = false;
                Application.Quit();
            }
        }

        /// <summary>Follows the first finger until it is lifted. Any further finger is ignored.</summary>
        Finger ReadFinger()
        {
            bool down = false;
            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    var t = Input.GetTouch(i);
                    bool ended = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
                    if (!touching && t.phase == TouchPhase.Began)
                    {
                        touching = true;
                        finger = t.fingerId;
                    }
                    if (!touching || t.fingerId != finger) continue;
                    lastTouch = t.position;
                    down = !ended;
                }
                touching = down;
            }
            else
            {
                touching = false;
                if (Input.mousePresent && !Application.isMobilePlatform)
                {
                    down = Input.GetMouseButton(0);
                    lastTouch = Input.mousePosition;
                }
            }
            var p = view.ToView(lastTouch);
            return new Finger { Down = down, X = p.x, Y = p.y };
        }

        void Store()
        {
            game.SaveNeeded = false;
            PlayerPrefs.SetString(SaveKey, game.Save.Write());
            PlayerPrefs.Save();
        }

        void OnApplicationPause(bool paused)
        {
            if (paused && game != null) game.Pause();
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused && !Application.isEditor && game != null) game.Pause();
        }
    }
}
