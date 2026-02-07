using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace HexaMerge.Editor
{
    /// <summary>
    /// Android 빌드 최적화
    /// </summary>
    public class AndroidOptimizer : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        public int callbackOrder => 0;

        #region 빌드 전 처리

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.Android)
                return;

            Debug.Log("[AndroidOptimizer] Android 빌드 전 최적화 적용");

            // 그래픽 최적화
            OptimizeGraphics();

            // 입력 최적화
            OptimizeInput();

            // 앱 크기 최적화
            OptimizeAppSize();
        }

        /// <summary>
        /// 그래픽 최적화
        /// </summary>
        private void OptimizeGraphics()
        {
            // Vulkan + OpenGLES3 지원
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[]
            {
                UnityEngine.Rendering.GraphicsDeviceType.Vulkan,
                UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3
            });

            // GPU 스키닝
            PlayerSettings.gpuSkinning = true;

            Debug.Log("[AndroidOptimizer] 그래픽 최적화 완료");
        }

        /// <summary>
        /// 입력 최적화
        /// </summary>
        private void OptimizeInput()
        {
            // 터치 입력 최적화
            PlayerSettings.Android.androidIsGame = true;

            // 멀티터치 지원
            Input.multiTouchEnabled = true;

            Debug.Log("[AndroidOptimizer] 입력 최적화 완료");
        }

        /// <summary>
        /// 앱 크기 최적화
        /// </summary>
        private void OptimizeAppSize()
        {
            // 스크립트 백엔드
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);

            // 코드 스트리핑
            PlayerSettings.stripEngineCode = true;

            // 아키텍처 (ARM64 + ARMv7)
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;

            Debug.Log("[AndroidOptimizer] 앱 크기 최적화 완료");
        }

        #endregion

        #region 빌드 후 처리

        public void OnPostprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.Android)
                return;

            if (report.summary.result != BuildResult.Succeeded)
                return;

            Debug.Log("[AndroidOptimizer] Android 빌드 후 처리");

            // 빌드 정보 출력
            LogBuildInfo(report);
        }

        /// <summary>
        /// 빌드 정보 출력
        /// </summary>
        private void LogBuildInfo(BuildReport report)
        {
            Debug.Log($"[AndroidOptimizer] 빌드 완료:");
            Debug.Log($"  - 출력 파일: {report.summary.outputPath}");
            Debug.Log($"  - 전체 크기: {report.summary.totalSize / (1024f * 1024f):F2} MB");
            Debug.Log($"  - 빌드 시간: {report.summary.totalTime.TotalSeconds:F1}초");
        }

        #endregion
    }

    /// <summary>
    /// Android 메뉴 확장
    /// </summary>
    public static class AndroidMenuExtensions
    {
        [MenuItem("HexaMerge/Android/Apply Optimized Settings")]
        public static void ApplyOptimizedSettings()
        {
            // 패키지 이름
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.hexamerge.clone");

            // 최소 SDK
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel33;

            // 아키텍처
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;

            // 스크립팅
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);

            // 그래픽 API
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[]
            {
                UnityEngine.Rendering.GraphicsDeviceType.Vulkan,
                UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3
            });

            // 화면 설정
            PlayerSettings.Android.startInFullscreen = true;
            PlayerSettings.Android.renderOutsideSafeArea = true;

            Debug.Log("[Android] 최적화 설정 적용 완료");
        }

        [MenuItem("HexaMerge/Android/Setup Keystore")]
        public static void SetupKeystore()
        {
            string keystorePath = EditorUtility.OpenFilePanel("Select Keystore", "", "jks,keystore");
            if (string.IsNullOrEmpty(keystorePath))
                return;

            PlayerSettings.Android.keystoreName = keystorePath;

            // 암호 입력 (실제로는 보안 저장소 사용 권장)
            Debug.Log("[Android] Keystore 설정됨: " + keystorePath);
            Debug.LogWarning("[Android] keystorePass, keyaliasName, keyaliasPass를 수동으로 설정하세요.");
        }

        [MenuItem("HexaMerge/Android/Create Debug Keystore")]
        public static void CreateDebugKeystore()
        {
            string path = Path.Combine(Application.dataPath, "..", "user.keystore");

            if (File.Exists(path))
            {
                Debug.Log("[Android] 디버그 Keystore 이미 존재: " + path);
                return;
            }

            // 디버그용 Keystore 생성 명령어 안내
            Debug.Log("[Android] 디버그 Keystore 생성:");
            Debug.Log("다음 명령어를 터미널에서 실행하세요:");
            Debug.Log($"keytool -genkey -v -keystore \"{path}\" -alias androiddebugkey -keyalg RSA -keysize 2048 -validity 10000 -storepass android -keypass android -dname \"CN=Debug, OU=Debug, O=Debug, L=Debug, ST=Debug, C=US\"");
        }

        [MenuItem("HexaMerge/Android/Open APK/AAB Folder")]
        public static void OpenBuildFolder()
        {
            string path = Path.GetFullPath("Builds/Android");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            EditorUtility.RevealInFinder(path);
        }
    }
}
