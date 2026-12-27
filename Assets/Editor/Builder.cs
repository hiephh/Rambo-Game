using System;
using System.IO;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DoiLacHong.EditorTools
{
    /// <summary>
    /// Project settings and the Android build live in code, so that a clean checkout always gives the same APK.
    /// In the editor: menu Đội Lạc Hồng. On the command line:
    ///   Unity -batchmode -quit -projectPath . -buildTarget Android -executeMethod DoiLacHong.EditorTools.Builder.BuildApk
    /// </summary>
    public static class Builder
    {
        const string ScenePath = "Assets/Scenes/Main.unity";
        const string Version = "0.1.0";
        const int VersionCode = 1;

        [InitializeOnLoadMethod]
        static void PrepareProject()
        {
            // the scene is empty: the game builds everything itself
            if (!File.Exists(ScenePath)) EditorApplication.delayCall += () => { if (!Application.isPlaying) EnsureScene(); };
        }

        static void EnsureScene()
        {
            if (File.Exists(ScenePath)) return;
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        [MenuItem("Đội Lạc Hồng/Build APK")]
        public static void BuildApk()
        {
            EnsureScene();
            Configure();
            string path = Argument("-customBuildPath") ?? "Build/Android/DoiLacHong-" + Version + ".apk";
            if (!path.EndsWith(".apk", StringComparison.OrdinalIgnoreCase)) path += ".apk";
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = path,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.CompressWithLz4HC
            });
            Debug.Log("Build " + report.summary.result + ": " + path + ", " + report.summary.totalSize / 1048576 + " MB");
            if (Application.isBatchMode) EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }

        [MenuItem("Đội Lạc Hồng/Apply project settings")]
        public static void Configure()
        {
            var android = NamedBuildTarget.Android;
            PlayerSettings.companyName = "Game Tini";
            PlayerSettings.productName = "Đội Lạc Hồng";
            PlayerSettings.SetApplicationIdentifier(android, "com.gametini.doilachong");
            PlayerSettings.bundleVersion = Version;
            PlayerSettings.Android.bundleVersionCode = VersionCode;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.colorSpace = ColorSpace.Gamma;
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
            PlayerSettings.Android.renderOutsideSafeArea = true;
            PlayerSettings.Android.forceInternetPermission = false;
            PlayerSettings.Android.useCustomKeystore = false;      // test builds carry the debug signature
            EditorUserBuildSettings.buildAppBundle = false;
            UseClassicInput();
            SetIcons(android);
            AssetDatabase.SaveAssets();
        }

        static void UseClassicInput()
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (assets.Length == 0) return;
            var settings = new SerializedObject(assets[0]);
            var handler = settings.FindProperty("activeInputHandler");
            if (handler == null || handler.intValue == 0) return;
            handler.intValue = 0;
            settings.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetIcons(NamedBuildTarget target)
        {
            var full = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icons/icon.png");
            var back = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icons/icon_back.png");
            var front = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icons/icon_front.png");
            var adaptive = PlayerSettings.GetPlatformIcons(target, AndroidPlatformIconKind.Adaptive);
            foreach (var i in adaptive) i.SetTextures(back, front);
            PlayerSettings.SetPlatformIcons(target, AndroidPlatformIconKind.Adaptive, adaptive);
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { full }, IconKind.Any);
        }

        static string Argument(string name)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, name);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        }
    }

    /// <summary>Pixel art must stay sharp: no filtering, no compression, no resizing.</summary>
    sealed class PixelArtImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Resources/Art/") && !assetPath.StartsWith("Assets/Icons/")) return;
            var t = (TextureImporter)assetImporter;
            t.textureType = TextureImporterType.Default;
            t.npotScale = TextureImporterNPOTScale.None;
            t.mipmapEnabled = false;
            t.filterMode = FilterMode.Point;
            t.wrapMode = TextureWrapMode.Clamp;
            t.alphaIsTransparency = true;
            t.maxTextureSize = 2048;
            t.textureCompression = TextureImporterCompression.Uncompressed;
        }

        void OnPreprocessAudio()
        {
            var a = (AudioImporter)assetImporter;
            if (!Path.GetFileName(assetPath).StartsWith("music")) return;
            var s = a.defaultSampleSettings;
            s.loadType = AudioClipLoadType.CompressedInMemory;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.quality = .5f;
            a.defaultSampleSettings = s;
        }
    }
}
