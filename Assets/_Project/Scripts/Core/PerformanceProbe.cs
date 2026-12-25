using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheLastSignal.CameraSystem;
using Unity.Profiling;
using UnityEngine;

namespace TheLastSignal.Core
{
    /// <summary>Runs only when the player is started with: -perfprobe &lt;report path&gt; [-uncapped]</summary>
    public sealed class PerformanceProbe : MonoBehaviour
    {
        const float WarmupSeconds = 5f;
        const float SampleSeconds = 30f;

        string reportPath;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void StartIfRequested()
        {
            var args = Environment.GetCommandLineArgs();
            var index = Array.IndexOf(args, "-perfprobe");
            if (index < 0 || index + 1 >= args.Length) return;

            if (args.Contains("-uncapped")) Application.targetFrameRate = -1;
            Application.runInBackground = true;
            new GameObject(nameof(PerformanceProbe)).AddComponent<PerformanceProbe>().reportPath = args[index + 1];
        }

        IEnumerator Start()
        {
            var cameraRig = FindAnyObjectByType<ThirdPersonCameraController>();
            using var mainThread = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 1);
            using var drawCalls = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count", 1);
            using var triangles = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count", 1);
            using var totalMemory = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total Used Memory", 1);
            using var systemMemory = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Used Memory", 1);
            using var gfxMemory = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Gfx Used Memory", 1);

            yield return new WaitForSecondsRealtime(WarmupSeconds);

            var frames = new List<float>();
            var cpu = new List<double>();
            var gpu = new List<double>();
            var timings = new FrameTiming[1];
            var end = Time.realtimeSinceStartup + SampleSeconds;

            while (Time.realtimeSinceStartup < end)
            {
                if (cameraRig != null) cameraRig.SetLook(cameraRig.Yaw + 30f * Time.unscaledDeltaTime, 10f);
                FrameTimingManager.CaptureFrameTimings();
                yield return null;
                frames.Add(Time.unscaledDeltaTime * 1000f);
                cpu.Add(mainThread.LastValue / 1e6);
                if (FrameTimingManager.GetLatestTimings(1, timings) > 0 && timings[0].gpuFrameTime > 0) gpu.Add(timings[0].gpuFrameTime);
            }

            var sorted = frames.OrderBy(f => f).ToList();
            const double mb = 1024.0 * 1024.0;
            File.WriteAllText(reportPath, string.Join("\n",
                $"gpu={SystemInfo.graphicsDeviceName}",
                $"api={SystemInfo.graphicsDeviceType}",
                $"resolution={Screen.width}x{Screen.height}",
                $"targetFrameRate={Application.targetFrameRate}",
                $"frames={frames.Count}",
                $"avgFps={1000.0 / frames.Average():F1}",
                $"avgFrameMs={frames.Average():F2}",
                $"p99FrameMs={sorted[(int)(sorted.Count * 0.99f)]:F2}",
                $"maxFrameMs={sorted[sorted.Count - 1]:F2}",
                $"cpuMainThreadMs={cpu.Average():F2}",
                $"gpuFrameMs={(gpu.Count > 0 ? gpu.Average().ToString("F2") : "unavailable")}",
                $"drawCalls={drawCalls.LastValue}",
                $"triangles={triangles.LastValue}",
                $"unityUsedMemoryMB={totalMemory.LastValue / mb:F0}",
                $"processMemoryMB={systemMemory.LastValue / mb:F0}",
                $"gfxMemoryMB={gfxMemory.LastValue / mb:F0}") + "\n");
            Application.Quit();
        }
    }
}
