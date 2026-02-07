using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace HexaMerge.Editor
{
    /// <summary>
    /// 빌드 설정 및 자동화
    /// </summary>
    public static class BuildSettings
    {
        #region 상수

        // 빌드 경로
        private const string BUILD_PATH = "Builds";
        private const string WEBGL_PATH = "Builds/WebGL";
        private const string ANDROID_PATH = "Builds/Android";

        // 씬 목록
        private static readonly string[] SCENES = new string[]
        {
            "Assets/Scenes/MainScene.unity",
            "Assets/Scenes/GameScene.unity"
        };

        // 패키지 이름
        private const string PACKAGE_NAME = "com.hexamerge.clone";

        // 버전
        private const string VERSION = "1.0.0";
        private const int BUNDLE_VERSION_CODE = 1;

        #endregion

        #region 메뉴 항목

        [MenuItem("HexaMerge/Build/WebGL - Development")]
        public static void BuildWebGLDevelopment()
        {
            BuildWebGL(true);
        }

        [MenuItem("HexaMerge/Build/WebGL - Release")]
        public static void BuildWebGLRelease()
        {
            BuildWebGL(false);
        }

        [MenuItem("HexaMerge/Build/Android - APK (Development)")]
        public static void BuildAndroidAPKDevelopment()
        {
            BuildAndroid(false, true);
        }

        [MenuItem("HexaMerge/Build/Android - APK (Release)")]
        public static void BuildAndroidAPKRelease()
        {
            BuildAndroid(false, false);
        }

        [MenuItem("HexaMerge/Build/Android - AAB (Release)")]
        public static void BuildAndroidAABRelease()
        {
            BuildAndroid(true, false);
        }

        [MenuItem("HexaMerge/Build/Open Build Folder")]
        public static void OpenBuildFolder()
        {
            string path = Path.GetFullPath(BUILD_PATH);
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            EditorUtility.RevealInFinder(path);
        }

        #endregion

        #region WebGL 빌드

        /// <summary>
        /// WebGL 빌드
        /// </summary>
        public static void BuildWebGL(bool development = false)
        {
            Debug.Log($"[BuildSettings] WebGL 빌드 시작 (Development: {development})");

            // 빌드 전 설정
            ConfigureWebGLSettings();

            // 빌드 경로
            string buildPath = Path.Combine(WEBGL_PATH, development ? "Development" : "Release");
            EnsureDirectoryExists(buildPath);

            // 빌드 옵션
            BuildOptions options = BuildOptions.None;
            if (development)
            {
                options |= BuildOptions.Development;
                options |= BuildOptions.AllowDebugging;
            }
            else
            {
                options |= BuildOptions.CleanBuildCache;
            }

            // 빌드 실행
            BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
            {
                scenes = GetScenes(),
                locationPathName = buildPath,
                target = BuildTarget.WebGL,
                options = options
            };

            BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);

            // 결과 로그
            LogBuildResult(report, "WebGL");
        }

        /// <summary>
        /// WebGL 설정 적용
        /// </summary>
        private static void ConfigureWebGLSettings()
        {
            // 플레이어 설정
            PlayerSettings.companyName = "HexaMerge";
            PlayerSettings.productName = "HexaMerge Clone";
            PlayerSettings.bundleVersion = VERSION;

            // WebGL 특정 설정
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.WebGL.debugSymbolMode = WebGLDebugSymbolMode.Off;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
            PlayerSettings.WebGL.memorySize = 256; // MB
            PlayerSettings.WebGL.linkerTarget = WebGLLinkerTarget.Wasm;
            PlayerSettings.WebGL.threadsSupport = false; // 호환성을 위해 비활성화
            PlayerSettings.WebGL.template = "PROJECT:HexaMerge"; // 커스텀 템플릿 (있는 경우)

            // 해상도
            PlayerSettings.defaultWebScreenWidth = 960;
            PlayerSettings.defaultWebScreenHeight = 600;
            PlayerSettings.runInBackground = true;

            // 렌더링 설정
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });

            Debug.Log("[BuildSettings] WebGL 설정 적용 완료");
        }

        #endregion

        #region Android 빌드

        /// <summary>
        /// Android 빌드
        /// </summary>
        public static void BuildAndroid(bool aab = false, bool development = false)
        {
            Debug.Log($"[BuildSettings] Android 빌드 시작 (AAB: {aab}, Development: {development})");

            // 빌드 전 설정
            ConfigureAndroidSettings(aab);

            // 빌드 경로
            string extension = aab ? "aab" : "apk";
            string buildType = development ? "dev" : "release";
            string fileName = $"HexaMerge_{VERSION}_{buildType}.{extension}";
            string buildPath = Path.Combine(ANDROID_PATH, fileName);
            EnsureDirectoryExists(ANDROID_PATH);

            // 빌드 옵션
            BuildOptions options = BuildOptions.None;
            if (development)
            {
                options |= BuildOptions.Development;
                options |= BuildOptions.AllowDebugging;
            }

            // AAB 설정
            EditorUserBuildSettings.buildAppBundle = aab;

            // 빌드 실행
            BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
            {
                scenes = GetScenes(),
                locationPathName = buildPath,
                target = BuildTarget.Android,
                options = options
            };

            BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);

            // 결과 로그
            LogBuildResult(report, "Android");
        }

        /// <summary>
        /// Android 설정 적용
        /// </summary>
        private static void ConfigureAndroidSettings(bool aab)
        {
            // 플레이어 설정
            PlayerSettings.companyName = "HexaMerge";
            PlayerSettings.productName = "HexaMerge Clone";
            PlayerSettings.bundleVersion = VERSION;

            // Android 특정 설정
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, PACKAGE_NAME);
            PlayerSettings.Android.bundleVersionCode = BUNDLE_VERSION_CODE;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23; // Android 6.0+
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel33; // Android 13

            // 아키텍처
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;

            // 스크립팅 백엔드
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);

            // 화면 방향
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = true;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            // 풀스크린
            PlayerSettings.Android.startInFullscreen = true;
            PlayerSettings.Android.renderOutsideSafeArea = true;

            // 렌더링 설정
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[]
            {
                UnityEngine.Rendering.GraphicsDeviceType.Vulkan,
                UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3
            });

            // 스플래시 스크린
            PlayerSettings.SplashScreen.show = true;
            PlayerSettings.SplashScreen.showUnityLogo = false; // Pro 라이선스 필요

            // Keystore 설정 (릴리스 빌드용)
            // 주의: 실제 빌드 시 keystore 경로와 암호 설정 필요
            // PlayerSettings.Android.keystoreName = "path/to/keystore.jks";
            // PlayerSettings.Android.keystorePass = "keystore_password";
            // PlayerSettings.Android.keyaliasName = "alias_name";
            // PlayerSettings.Android.keyaliasPass = "alias_password";

            Debug.Log("[BuildSettings] Android 설정 적용 완료");
        }

        #endregion

        #region 유틸리티

        /// <summary>
        /// 씬 목록 가져오기
        /// </summary>
        private static string[] GetScenes()
        {
            var scenes = new System.Collections.Generic.List<string>();

            foreach (var scene in SCENES)
            {
                if (File.Exists(scene))
                {
                    scenes.Add(scene);
                }
                else
                {
                    Debug.LogWarning($"[BuildSettings] 씬 파일 없음: {scene}");
                }
            }

            // 씬이 하나도 없으면 EditorBuildSettings에서 가져옴
            if (scenes.Count == 0)
            {
                foreach (var scene in EditorBuildSettings.scenes)
                {
                    if (scene.enabled)
                    {
                        scenes.Add(scene.path);
                    }
                }
            }

            return scenes.ToArray();
        }

        /// <summary>
        /// 디렉토리 확인/생성
        /// </summary>
        private static void EnsureDirectoryExists(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        /// <summary>
        /// 빌드 결과 로그
        /// </summary>
        private static void LogBuildResult(BuildReport report, string platform)
        {
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[BuildSettings] {platform} 빌드 성공!");
                Debug.Log($"  - 경로: {summary.outputPath}");
                Debug.Log($"  - 크기: {summary.totalSize / (1024 * 1024):F2} MB");
                Debug.Log($"  - 시간: {summary.totalTime.TotalSeconds:F1}초");

                // 빌드 폴더 열기
                EditorUtility.RevealInFinder(summary.outputPath);
            }
            else
            {
                Debug.LogError($"[BuildSettings] {platform} 빌드 실패!");
                Debug.LogError($"  - 결과: {summary.result}");
                Debug.LogError($"  - 에러: {summary.totalErrors}개");
                Debug.LogError($"  - 경고: {summary.totalWarnings}개");
            }
        }

        #endregion

        #region 빌드 전 검증

        /// <summary>
        /// 빌드 전 검증
        /// </summary>
        [MenuItem("HexaMerge/Build/Validate Build")]
        public static void ValidateBuild()
        {
            Debug.Log("[BuildSettings] 빌드 검증 시작...");

            bool valid = true;

            // 씬 검증
            var scenes = GetScenes();
            if (scenes.Length == 0)
            {
                Debug.LogError("[BuildSettings] 빌드할 씬이 없습니다!");
                valid = false;
            }
            else
            {
                Debug.Log($"[BuildSettings] 씬 {scenes.Length}개 확인됨");
            }

            // 필수 설정 검증
            if (string.IsNullOrEmpty(PlayerSettings.productName))
            {
                Debug.LogError("[BuildSettings] Product Name이 설정되지 않았습니다!");
                valid = false;
            }

            if (string.IsNullOrEmpty(PlayerSettings.companyName))
            {
                Debug.LogError("[BuildSettings] Company Name이 설정되지 않았습니다!");
                valid = false;
            }

            // Android Keystore 검증 (릴리스 빌드용)
            if (string.IsNullOrEmpty(PlayerSettings.Android.keystoreName))
            {
                Debug.LogWarning("[BuildSettings] Android Keystore가 설정되지 않았습니다. 릴리스 빌드 시 설정 필요.");
            }

            if (valid)
            {
                Debug.Log("[BuildSettings] 빌드 검증 완료 - 문제 없음");
            }
            else
            {
                Debug.LogError("[BuildSettings] 빌드 검증 실패 - 위 오류를 수정하세요");
            }
        }

        #endregion
    }
}
