// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: GPTAssistant
// @Description: Generate poster (first frame) textures for selected video clips in Editor
// ==================================================

#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Video;

public static class VideoPosterGenerator
{
    private class GenContext
    {
        public string VideoAssetPath;
        public string PosterAssetPath;
        public GameObject Go;
        public VideoPlayer Vp;
        public RenderTexture Rt;
        public double StartTime;
        public bool Done;
    }
    
    private static readonly System.Collections.Generic.Dictionary<VideoPlayer, GenContext> _contexts = new();
    private static bool _updateHooked;
    
    [MenuItem("GameTools/Video/Generate Poster From Selected (First Frame)")] 
    private static void GeneratePosterForSelection()
    {
        var selection = Selection.assetGUIDs;
        if (selection == null || selection.Length == 0)
        {
            EditorUtility.DisplayDialog("Generate Poster", "Please select one or more VideoClip assets in Project window.", "OK");
            return;
        }

        try
        {
            for (int i = 0; i < selection.Length; i++)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(selection[i]);
                var clip = AssetDatabase.LoadAssetAtPath<VideoClip>(assetPath);
                if (clip == null)
                {
                    // Skip non-video assets
                    continue;
                }

                EditorUtility.DisplayProgressBar("Generating Poster", Path.GetFileName(assetPath), (float)i / selection.Length);
                GeneratePosterInternal(assetPath, clip);
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    private static void GeneratePosterInternal(string videoAssetPath, VideoClip clip)
    {
        string dir = Path.GetDirectoryName(videoAssetPath).Replace('\\', '/');
        string nameNoExt = Path.GetFileNameWithoutExtension(videoAssetPath);
        string posterAssetPath = Path.Combine(dir, nameNoExt + ".poster.png").Replace('\\', '/');

        var go = new GameObject("__VideoPosterGen__");
        go.hideFlags = HideFlags.HideAndDontSave;
        var vp = go.AddComponent<VideoPlayer>();
        vp.playOnAwake = false;
        vp.isLooping = false;
        vp.waitForFirstFrame = true;
        vp.renderMode = VideoRenderMode.RenderTexture;
        vp.source = VideoSource.VideoClip;
        vp.clip = clip;
        vp.sendFrameReadyEvents = true;

        var ctx = new GenContext
        {
            VideoAssetPath = videoAssetPath,
            PosterAssetPath = posterAssetPath,
            Go = go,
            Vp = vp,
            Rt = null,
            StartTime = EditorApplication.timeSinceStartup,
            Done = false
        };
        _contexts[vp] = ctx;

        vp.prepareCompleted += OnPrepared;
        vp.frameReady += OnFrameReady;
        vp.errorReceived += OnError;
        vp.Prepare();

        if (!_updateHooked)
        {
            _updateHooked = true;
            EditorApplication.update += Update;
        }
    }

    private static void Update()
    {
        // Timeout/cleanup guard
        var toRemove = new System.Collections.Generic.List<VideoPlayer>();
        foreach (var kv in _contexts)
        {
            var ctx = kv.Value;
            if (ctx.Done) { toRemove.Add(kv.Key); continue; }
            if (EditorApplication.timeSinceStartup - ctx.StartTime > 20.0f)
            {
                Debug.LogError($"[VideoPosterGenerator] Timeout: {ctx.VideoAssetPath}");
                Cleanup(kv.Key);
                toRemove.Add(kv.Key);
            }
        }
        foreach (var vp in toRemove) _contexts.Remove(vp);
        if (_contexts.Count == 0)
        {
            EditorApplication.update -= Update;
            _updateHooked = false;
        }
    }

    private static void OnPrepared(VideoPlayer vp)
    {
        if (!_contexts.TryGetValue(vp, out var ctx)) return;

        int width = (int)vp.width;
        int height = (int)vp.height;
        if (width <= 0 || height <= 0)
        {
            // Try clip dimensions; fallback to 1920x1080
            if (vp.clip != null)
            {
                width = Mathf.Max(16, (int)vp.clip.width);
                height = Mathf.Max(16, (int)vp.clip.height);
            }
            if (width <= 0 || height <= 0)
            {
                width = 1920; height = 1080;
            }
        }

        ctx.Rt = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
        vp.targetTexture = ctx.Rt;

        // Start playback to trigger frameReady(0)
        vp.Pause();
        vp.time = 0;
        vp.Play();
    }

    private static void OnFrameReady(VideoPlayer vp, long frameIdx)
    {
        if (!_contexts.TryGetValue(vp, out var ctx) || ctx.Done) return;
        // Only capture first frame
        if (frameIdx != 0) return;

        try
        {
            if (ctx.Rt == null)
            {
                Debug.LogError("[VideoPosterGenerator] RenderTexture missing.");
                return;
            }

            var tex = new Texture2D(ctx.Rt.width, ctx.Rt.height, TextureFormat.RGBA32, false);
            var old = RenderTexture.active;
            RenderTexture.active = ctx.Rt;
            tex.ReadPixels(new Rect(0, 0, ctx.Rt.width, ctx.Rt.height), 0, 0);
            tex.Apply();
            RenderTexture.active = old;

            var png = tex.EncodeToPNG();
            var diskPath = Path.GetFullPath(ctx.PosterAssetPath);
            File.WriteAllBytes(diskPath, png);

            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(ctx.PosterAssetPath, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(ctx.PosterAssetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.mipmapEnabled = false;
                importer.alphaSource = TextureImporterAlphaSource.FromInput;
                importer.alphaIsTransparency = true;
                importer.sRGBTexture = true;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.SaveAndReimport();
            }

            Debug.Log($"[VideoPosterGenerator] Poster generated: {ctx.PosterAssetPath}");
        }
        finally
        {
            ctx.Done = true;
            Cleanup(vp);
        }
    }

    private static void OnError(VideoPlayer vp, string message)
    {
        if (_contexts.TryGetValue(vp, out var ctx))
        {
            Debug.LogError($"[VideoPosterGenerator] Error: {ctx.VideoAssetPath} => {message}");
            ctx.Done = true;
            Cleanup(vp);
        }
    }

    private static void Cleanup(VideoPlayer vp)
    {
        if (!_contexts.TryGetValue(vp, out var ctx)) return;
        try
        {
            if (vp != null)
            {
                vp.frameReady -= OnFrameReady;
                vp.prepareCompleted -= OnPrepared;
                vp.errorReceived -= OnError;
                vp.Stop();
                vp.targetTexture = null;
            }
            if (ctx.Rt != null)
            {
                ctx.Rt.Release();
                Object.DestroyImmediate(ctx.Rt);
                ctx.Rt = null;
            }
        }
        finally
        {
            if (ctx.Go != null)
            {
                Object.DestroyImmediate(ctx.Go);
                ctx.Go = null;
            }
        }
    }
}
#endif