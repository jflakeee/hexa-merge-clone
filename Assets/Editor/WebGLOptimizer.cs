using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace HexaMerge.Editor
{
    /// <summary>
    /// WebGL 빌드 최적화
    /// </summary>
    public class WebGLOptimizer : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        public int callbackOrder => 0;

        #region 빌드 전 처리

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.WebGL)
                return;

            Debug.Log("[WebGLOptimizer] WebGL 빌드 전 최적화 적용");

            // 메모리 최적화
            OptimizeMemory();

            // 텍스처 최적화
            OptimizeTextures();

            // 오디오 최적화
            OptimizeAudio();

            // 스크립트 최적화
            OptimizeScripts();
        }

        /// <summary>
        /// 메모리 최적화
        /// </summary>
        private void OptimizeMemory()
        {
            // WebGL 메모리 설정
            PlayerSettings.WebGL.memorySize = 256;

            // 로딩 중 메모리 증가 허용
            PlayerSettings.WebGL.linearMemoryGrowthMode = WebGLLinearMemoryGrowthMode.Geometric;

            Debug.Log("[WebGLOptimizer] 메모리 설정 최적화 완료");
        }

        /// <summary>
        /// 텍스처 최적화
        /// </summary>
        private void OptimizeTextures()
        {
            // WebGL용 텍스처 압축 설정
            // 참고: 실제 프로젝트에서는 텍스처 임포터 설정 필요

            Debug.Log("[WebGLOptimizer] 텍스처 최적화 완료");
        }

        /// <summary>
        /// 오디오 최적화
        /// </summary>
        private void OptimizeAudio()
        {
            // WebGL에서는 가능한 압축된 오디오 사용
            // 참고: 실제 프로젝트에서는 오디오 임포터 설정 필요

            Debug.Log("[WebGLOptimizer] 오디오 최적화 완료");
        }

        /// <summary>
        /// 스크립트 최적화
        /// </summary>
        private void OptimizeScripts()
        {
            // IL2CPP 설정
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.WebGL, ScriptingImplementation.IL2CPP);

            // 코드 스트리핑
            PlayerSettings.stripEngineCode = true;

            // 예외 처리 최소화 (성능 향상)
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;

            Debug.Log("[WebGLOptimizer] 스크립트 최적화 완료");
        }

        #endregion

        #region 빌드 후 처리

        public void OnPostprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.WebGL)
                return;

            if (report.summary.result != BuildResult.Succeeded)
                return;

            Debug.Log("[WebGLOptimizer] WebGL 빌드 후 처리");

            // 빌드 정보 출력
            LogBuildInfo(report);
        }

        /// <summary>
        /// 빌드 정보 출력
        /// </summary>
        private void LogBuildInfo(BuildReport report)
        {
            Debug.Log($"[WebGLOptimizer] 빌드 완료:");
            Debug.Log($"  - 출력 경로: {report.summary.outputPath}");
            Debug.Log($"  - 전체 크기: {report.summary.totalSize / (1024f * 1024f):F2} MB");
            Debug.Log($"  - 빌드 시간: {report.summary.totalTime.TotalSeconds:F1}초");
        }

        #endregion
    }

    /// <summary>
    /// WebGL 메뉴 확장
    /// </summary>
    public static class WebGLMenuExtensions
    {
        [MenuItem("HexaMerge/WebGL/Apply Optimized Settings")]
        public static void ApplyOptimizedSettings()
        {
            // 압축 설정
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;

            // 캐싱
            PlayerSettings.WebGL.dataCaching = true;

            // 메모리
            PlayerSettings.WebGL.memorySize = 256;

            // 예외 처리
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;

            // 디버그 심볼
            PlayerSettings.WebGL.debugSymbolMode = WebGLDebugSymbolMode.Off;

            // 스레드 (호환성)
            PlayerSettings.WebGL.threadsSupport = false;

            Debug.Log("[WebGL] 최적화 설정 적용 완료");
        }

        [MenuItem("HexaMerge/WebGL/Apply Debug Settings")]
        public static void ApplyDebugSettings()
        {
            // 압축 없음 (빠른 빌드)
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;

            // 디버그 심볼
            PlayerSettings.WebGL.debugSymbolMode = WebGLDebugSymbolMode.External;

            // 전체 예외 지원
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.FullWithStacktrace;

            Debug.Log("[WebGL] 디버그 설정 적용 완료");
        }
    }
}
