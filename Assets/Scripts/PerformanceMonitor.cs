using UnityEngine;
using Unity.Profiling;

public class PerformanceMonitor : MonoBehaviour
{
    ProfilerRecorder mainThread;
    ProfilerRecorder renderThread;
    ProfilerRecorder drawCalls;

    float fps, dt;
    float gpuMS; // sempre mantém último valor

    public float warnCPU = 16.6f;
    public float warnRender = 10f;
    public float warnGPU = 10f;

    void OnEnable()
    {
        mainThread = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread");
        renderThread = ProfilerRecorder.StartNew(ProfilerCategory.Render, "RenderThread");
        drawCalls = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
    }

    void OnDisable()
    {
        mainThread.Dispose();
        renderThread.Dispose();
        drawCalls.Dispose();
    }

    void Update()
    {
        dt += (Time.deltaTime - dt) * 0.1f;
        fps = 1f / dt;

        FrameTimingManager.CaptureFrameTimings();
        FrameTiming[] timings = new FrameTiming[1];

        if (FrameTimingManager.GetLatestTimings(1, timings) > 0)
        {
            float currentGPU = (float)timings[0].gpuFrameTime;

            if (currentGPU > 0.01f) // só atualiza se for válido
                gpuMS = currentGPU;
        }
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 24;

        float cpu = mainThread.LastValue / 1_000_000f;
        float render = renderThread.LastValue / 1_000_000f;
        long dc = drawCalls.LastValue;

        bool warning =
            cpu > warnCPU || render > warnRender || gpuMS > warnGPU;

        GUI.color = warning ? Color.red : Color.green;

        GUILayout.BeginVertical("box");
        GUILayout.Label($"FPS: {fps:0}");
        GUILayout.Label($"CPU: {cpu:0.0} ms");
        GUILayout.Label($"GPU: {gpuMS:0.0} ms");
        GUILayout.Label($"Draw Calls: {dc}");
        GUILayout.EndVertical();
    }
}
