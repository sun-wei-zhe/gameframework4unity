// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 游戏资源模块，负责资源加载，卸载等，该模块需要依赖于UniTask
// @Date: 2022-11-28
// ==================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFramework.GameCore;
using GameFramework.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Playables;
using UnityEngine.U2D;
using UnityEngine.Video;
using Object = UnityEngine.Object;

namespace GameFramework.Asset
{
    [Serializable]
    public class BundleBuildInfo
    {
        public string version;
        public List<AssetMeta> assets;
        public List<BundleMeta> bundles;
    }

    [Serializable]
    public class AssetMeta
    {
        public string name;
        public string bundle;
        public string assetPath;
    }

    [Serializable]
    public class BundleMeta
    {
        public string name;
        public string md5;
    }

    public enum AssetLoadMode
    {
        /// <summary>
        /// 编辑器模式，直接读取工程资源
        /// </summary>
        Editor,

        /// <summary>
        /// Resources模式，读取Resources下的资源
        /// </summary>
        Resources,

        /// <summary>
        /// 本地Bundle模式，读取本地AssetBundle资源
        /// 目录: 打包时的输出目录
        /// </summary>
        LocalBundle,

        /// <summary>
        /// 远程Bundle模式，读取远程AssetBundle资源
        /// 目录: Application.persistentDataPath + /AssetBundles/
        /// </summary>
        RemoteBundle
    }

    /// <summary>
    /// 游戏资源模块，负责资源加载，卸载等，该模块需要依赖于UniTask
    /// 该模块目前还支持Http Get的下载资源功能，需要提供下载URL以及存放路径，并且会执行下载回调
    /// </summary>
    public class AssetModule : GameModule
    {
        private readonly Dictionary<string, string> _asset2bundleName = new();
        private readonly Dictionary<string, AssetBundle> _loadedBundles = new();
        private AssetBundleManifest _manifest;

        public bool IsInit { get; private set; } = false;

        /// <summary>
        /// 资源加载模式
        /// 1. Editor: 直接读取工程资源
        /// 2. Resources: 读取Resources下的资源
        /// 3. LocalBundle: 读取本地AssetBundle资源
        /// 4. RemoteBundle: 读取远程AssetBundle资源
        /// </summary>
        public static AssetLoadMode LoadMode
        {
            get
            {
#if UNITY_EDITOR
                string loadMode = EditorPrefs.GetString(AssetConst.AssetLoadModePrefsKey, AssetConst.EditorModeValue);
                return loadMode switch
                {
                    AssetConst.EditorModeValue => AssetLoadMode.Editor,
                    AssetConst.ResourcesModeValue => AssetLoadMode.Resources,
                    AssetConst.LocalBundleModeValue => AssetLoadMode.LocalBundle,
                    AssetConst.RemoteBundleModeValue => AssetLoadMode.RemoteBundle,
                    _ => AssetLoadMode.Resources,
                };
#elif BUNDLE_RESOURCES
                return AssetLoadMode.RemoteBundle;
#else
                return AssetLoadMode.Resources;
#endif
            }
        }

        /// <summary>
        /// 本地Bundle存放路径
        /// 1. 编辑器模式下，如果是EditorMode，则为打包输出目录，否则为沙盒目录
        /// 2. 非编辑器模式下，为沙盒目录（Application.persistant）
        /// </summary>
        public static string LocalBundlePath
        {
            get
            {
#if UNITY_EDITOR
                bool useRemoteBundles = LoadMode == AssetLoadMode.RemoteBundle;
                string bundleDirectory = useRemoteBundles ? GetBundleCachePath() : GetEditorBundleOutputPath();
                return bundleDirectory;
#else
                return GetBundleCachePath();
#endif
            }
        }

        #region Public Methods

        /// <summary>
        /// 模块初始化
        /// </summary>
        public async UniTask Init(CancellationToken cancelToken, IProgress<LaunchProgress> progress = null)
        {
            IsInit = false;

            await UniTask.NextFrame(cancelToken);

            if (LoadMode == AssetLoadMode.Editor || LoadMode == AssetLoadMode.Resources)
            {
                Log.Debug("跳过 AssetModule 初始化。", LogTag.Asset);
                IsInit = true;
                return;
            }
            bool useRemoteBundles = LoadMode == AssetLoadMode.RemoteBundle;
            string bundleDirectory = LocalBundlePath;

            if (useRemoteBundles)
            {
                EnsureDirectory(bundleDirectory);
            }

            progress?.Report(new LaunchProgress(0, "Initializing Assets..."));
            string buildInfoPath = Path.Combine(bundleDirectory, Const.BuildInfoFileName);
            BundleBuildInfo buildInfo = await PrepareBundlesAsync(bundleDirectory, buildInfoPath, useRemoteBundles, cancelToken, progress);
            progress?.Report(new LaunchProgress(1, "Assets Initialized."));
            if (buildInfo == null)
            {
                Log.Error("初始化失败，无法获取有效的 BuildInfo", LogTag.Asset);
                return;
            }

            InitAssetMappings(buildInfo);
            progress?.Report(new LaunchProgress(0, "Loading Asset Bundles..."));
            await LoadBundlesAsync(buildInfo, bundleDirectory, cancelToken, progress);
            progress?.Report(new LaunchProgress(1, "Asset Bundles Loaded."));

            IsInit = true;
            Log.Debug($"AssetModule 初始化完成，bundle version:{buildInfo.version}", LogTag.Asset);
        }

        /// <summary>
        /// 泛型同步加载资源，并未实例化
        /// </summary>
        /// <param name="relativePath">
        /// asset root folder下的相对路径
        /// 例如：Prefabs/UI/xxxPanel
        /// </param>
        public T Load<T>(string relativePath) where T : Object
        {
            return LoadSync<T>(relativePath);
        }

        /// <summary>
        /// 异步加载资源，以及加载完的回调，默认回调传回加载好的资源Obj
        /// </summary>
        public void LoadAsync<T>(string path, Action<T> onLoadSuccess)
            where T : Object
        {
            LoadAsyncInternal(path, onLoadSuccess).Forget();
        }

        public Sprite GetSprite(string atlasName, string spriteName)
        {
            var atals = Load<SpriteAtlas>($"Atlas/{atlasName}");
            return atals?.GetSprite(spriteName);
        }

        public Sprite GetSprite(string spritePath)
        {
            return Load<Sprite>(spritePath);
        }

        /// <summary>
        /// Unload All UnUsed Assets
        /// </summary>
        public void UnloadAll()
        {
            Resources.UnloadUnusedAssets();
        }

        /// <summary>
        /// Unload
        /// 注意这个不是Instantiate的Obj
        /// </summary>
        public void UnloadAsset(Object asset)
        {
            Resources.UnloadAsset(asset);
        }

        #endregion

        #region Prepare (Init + Download)

        private void InitAssetMappings(BundleBuildInfo buildInfo)
        {
            _asset2bundleName.Clear();
            if (buildInfo?.assets == null)
            {
                return;
            }

            foreach (var asset in buildInfo.assets)
            {
                if (asset == null)
                {
                    continue;
                }

                string path = NormalizeAssetPath(asset.assetPath);
                if (string.IsNullOrEmpty(path) || string.IsNullOrEmpty(asset.bundle))
                {
                    continue;
                }

                _asset2bundleName[path] = asset.bundle;
            }
        }

        private async UniTask<BundleBuildInfo> PrepareBundlesAsync(
            string bundleDirectory,
            string buildInfoPath,
            bool useRemoteBundles,
            CancellationToken token,
            IProgress<LaunchProgress> progress)
        {
            BundleBuildInfo localInfo = await LoadBuildInfoAsync(buildInfoPath, token);
            BundleBuildInfo remoteInfo = useRemoteBundles ? await FetchRemoteBuildInfoAsync(token) : null;

            if (useRemoteBundles)
            {
                if (remoteInfo != null)
                {
                    var downloadPlan = BuildDownloadPlan(remoteInfo, bundleDirectory);
                    if (downloadPlan.Count > 0)
                    {
                        await ExecuteDownloadPlan(downloadPlan, bundleDirectory, buildInfoPath, remoteInfo, token);
                    }

                    return remoteInfo;
                }

                if (localInfo != null)
                {
                    Log.Warning("使用本地 BuildInfo（无法获取远端数据）", LogTag.Asset);
                    return localInfo;
                }

                return null;
            }

            if (localInfo == null)
            {
                Log.Error("Local Bundle Mode 需要本地 BuildInfo 文件", LogTag.Asset);
            }

            return localInfo;
        }

        private async UniTask DownloadBundleIfNeededAsync(string bundleName, string rootPath, CancellationToken token, bool force)
        {
            if (string.IsNullOrEmpty(bundleName))
            {
                return;
            }

            string bundlePath = Path.Combine(rootPath, bundleName);
            if (!force && File.Exists(bundlePath))
            {
                return;
            }

            string tempPath = bundlePath + ".tmp";
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }

            string remoteUrl = CombineUrl(GetRemoteBundleDirectoryUrl(), bundleName);
            if (string.IsNullOrEmpty(remoteUrl))
            {
                Log.Warning("未配置 Bundle CDN 地址，无法下载 AssetBundle", LogTag.Asset);
                return;
            }

            try
            {
                Log.Debug($"正在下载 bundle: {bundleName}", LogTag.Asset);
                using UnityWebRequest request = UnityWebRequest.Get(remoteUrl);
                request.downloadHandler = new DownloadHandlerFile(tempPath, false);
                await request.SendWebRequest().ToUniTask(cancellationToken: token);
                if (request.result != UnityWebRequest.Result.Success)
                {
                    Log.Error($"下载 bundle 失败: {bundleName}, error:{request.error}", LogTag.Asset);
                    if (File.Exists(tempPath))
                    {
                        File.Delete(tempPath);
                    }
                }
                else
                {
                    if (File.Exists(bundlePath))
                    {
                        File.Delete(bundlePath);
                    }

                    File.Move(tempPath, bundlePath);
                }
            }
            catch (Exception e)
            {
                Log.Error($"下载 bundle 异常: {bundleName}, error:{e.Message}", LogTag.Asset);
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
        }

        private async UniTask SaveBuildInfoAsync(string localPath, BundleBuildInfo data, CancellationToken token)
        {
            if (string.IsNullOrEmpty(localPath) || data == null)
            {
                return;
            }

            string json = JsonUtility.ToJson(data, true);
            await UniTask.RunOnThreadPool(() => File.WriteAllText(localPath, json), cancellationToken: token);
        }

        private async UniTask<BundleBuildInfo> FetchRemoteBuildInfoAsync(CancellationToken token)
        {
            string baseUrl = GetRemoteBundleDirectoryUrl();
            string url = CombineUrl(baseUrl, Const.BuildInfoFileName);
            using UnityWebRequest request = UnityWebRequest.Get(url);
            try
            {
                await request.SendWebRequest().ToUniTask(cancellationToken: token);
                if (request.result != UnityWebRequest.Result.Success)
                {
                    Log.Warning($"下载 BuildInfo 失败: {request.error}", LogTag.Asset);
                    return null;
                }

                string json = request.downloadHandler.text;
                if (string.IsNullOrEmpty(json))
                {
                    return null;
                }

                return JsonUtility.FromJson<BundleBuildInfo>(json);
            }
            catch (Exception e)
            {
                Log.Error($"获取远端 BuildInfo 异常: {e.Message}, url:{url}", LogTag.Asset);
                return null;
            }
        }

        private static string CombineUrl(string baseUrl, string relative)
        {
            if (string.IsNullOrEmpty(baseUrl)) return relative ?? string.Empty;
            if (string.IsNullOrEmpty(relative)) return baseUrl;
            return baseUrl.TrimEnd('/') + "/" + relative.TrimStart('/');
        }

        private static string GetRemoteBundleDirectoryUrl()
        {
            string platform = GetPlatformFolderName();
            return CombineUrl(Const.BundleCDNDownloadUrl, platform);
        }

        private static string GetManifestBundleName()
        {
            if (string.IsNullOrEmpty(Const.AssetBundleOutputPath))
            {
                return string.Empty;
            }

            return Const.AssetBundleOutputPath["Asset/".Length..];
        }

        private static string GetPlatformFolderName()
        {
#if UNITY_EDITOR
            return EditorUserBuildSettings.activeBuildTarget.ToString();
#else
            switch (Application.platform)
            {
                case RuntimePlatform.Android:
                    return "Android";
                case RuntimePlatform.IPhonePlayer:
                    return "iOS";
                case RuntimePlatform.WindowsPlayer:
                case RuntimePlatform.WindowsEditor:
                    return "StandaloneWindows";
                case RuntimePlatform.OSXPlayer:
                case RuntimePlatform.OSXEditor:
                    return "StandaloneOSX";
                default:
                    return Application.platform.ToString();
            }
#endif
        }

        #endregion

        #region Load

        /// <summary>
        /// 同步加载
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="relativePath">asset root folder下的相对路径</param>
        /// <returns></returns>
        private T LoadSync<T>(string relativePath) where T : Object
        {
            if (!IsInit)
            {
                return Resources.Load<T>(RemoveExtension(relativePath));
            }
            switch (LoadMode)
            {
                case AssetLoadMode.Editor:
                    return LoadAssetInEditor<T>(relativePath);
                case AssetLoadMode.Resources:
                    return LoadAssetFromResources<T>(relativePath);
                case AssetLoadMode.LocalBundle:
                case AssetLoadMode.RemoteBundle:
                    return LoadAssetFromBundle<T>(relativePath);
                default:
                    Log.Error($"LoadSync Fail, unsupported LoadMode:{LoadMode}", LogTag.Asset);
                    return null;
            }
        }

        private T LoadAssetInEditor<T>(string relativePath) where T : Object
        {
#if UNITY_EDITOR
            var assetRootFolder = Const.BundleResourcesPath;
            var full = Path.Combine(assetRootFolder, relativePath).Replace('\\', '/');

            if (!full.StartsWith("Asset"))
            {
                Log.Error($"LoadSync Fail, must start with \"Asset\", path invalid, relativePath:{relativePath}, fullPath:{full}", LogTag.Asset);
                return null;
            }

            if (Path.HasExtension(full))
            {
                return AssetDatabase.LoadAssetAtPath<T>(full);
            }

            var exts = GuessExtensions<T>();
            foreach (var ext in exts)
            {
                var tryPath = full + ext;
                var tItem = AssetDatabase.LoadAssetAtPath<T>(tryPath);
                if (tItem != null)
                {
                    return tItem;
                }
            }

            Log.Error($"LoadSync Fail, not found, relativePath:{relativePath}, fullPath:{full}", LogTag.Asset);
            return null;
#else
            Log.Warning($"LoadAssetInEditor Fail, not in Editor mode, relativePath:{relativePath}", LogTag.Asset);
            return null;
#endif
        }

        private T LoadAssetFromResources<T>(string relativePath) where T : Object
        {
            var pathWithoutExt = RemoveExtension(relativePath);
            var tItem = Resources.Load<T>(pathWithoutExt);
            if (tItem != null)
            {
                return tItem;
            }
            Log.Warning($"LoadAssetFromResources Fail, not found asset, relativePath:{relativePath}", LogTag.Asset);
            return null;
        }

        private T LoadAssetFromBundle<T>(string relativePath) where T : Object
        {
            var fullPath = Path.Combine(Const.BundleResourcesPath, relativePath).Replace('\\', '/');
            var hasExtension = Path.HasExtension(fullPath);
            if (!hasExtension)
            {
                var exts = GuessExtensions<T>();
                foreach (var ext in exts)
                {
                    var tryPath = fullPath + ext;
                    var tItem = LoadAssetFromBundleInternal<T>(tryPath);
                    if (tItem != null)
                    {
                        return tItem;
                    }
                }
                Log.Warning($"LoadAssetFromBundle Fail, not found asset with guessed extensions, fullPath:{fullPath}", LogTag.Asset);
                return null;
            }
            else
            {
                return LoadAssetFromBundleInternal<T>(fullPath);
            }
        }

        private T LoadAssetFromBundleInternal<T>(string fullPathWithExt) where T : Object
        {
            if (string.IsNullOrEmpty(fullPathWithExt))
            {
                Log.Warning($"LoadAssetFromBundle Fail, fullPathWithExt is null or empty", LogTag.Asset);
                return null;
            }
            if (!Path.HasExtension(fullPathWithExt))
            {
                Log.Warning($"LoadAssetFromBundle Fail, fullPathWithExt has no extension, fullPathWithExt:{fullPathWithExt}", LogTag.Asset);
                return null;
            }
            if (!_asset2bundleName.TryGetValue(fullPathWithExt, out var bundleName))
            {
                //Log.Warning($"LoadAssetFromBundle Fail, not found bundle mapping, fullPathWithExt:{fullPathWithExt}", LogTag.Asset);
                return null;
            }
            if (!_loadedBundles.TryGetValue(bundleName, out var bundle))
            {
                Log.Warning($"LoadAssetFromBundle Fail, bundle not loaded, bundleName:{bundleName}", LogTag.Asset);
                return null;
            }
            var tItem = bundle.LoadAsset<T>(fullPathWithExt);
            if (tItem != null)
            {
                return tItem;
            }
            return null;
        }

        private static string[] GuessExtensions<T>() where T : Object
        {
            var t = typeof(T);
            if (t == typeof(GameObject)) return new[] { ".prefab" };
            if (t == typeof(Material)) return new[] { ".mat" };
            if (t == typeof(Shader)) return new[] { ".shader" };
            if (t == typeof(AnimationClip)) return new[] { ".anim" };
            if (t == typeof(Sprite) || t == typeof(Texture2D)) return new[] { ".png", ".jpg", ".tga", ".psd" };
            if (t == typeof(AudioClip)) return new[] { ".wav", ".mp3", ".ogg" };
            if (t == typeof(VideoClip)) return new[] { ".mp4", ".mov" };
            if (t == typeof(TextAsset)) return new[] { ".txt", ".bytes", ".json", ".xml" };
            if (t == typeof(SpriteAtlas)) return new[] { ".spriteatlas", ".spriteatlasv2" };
            if (t == typeof(PlayableAsset)) return new[] { ".playable" };
            if (t == typeof(Font)) return new[] { ".ttf", ".otf" };
            if (t == typeof(RenderTexture)) return new[] { ".rendertexture" };
            if (typeof(ScriptableObject).IsAssignableFrom(t)) return new[] { ".asset" };
            return new[] { ".asset", ".prefab" };
        }

        private static string RemoveExtension(string pathValue)
        {
            int lastIndexOf = pathValue.LastIndexOf('.');
            if (lastIndexOf == -1)
                return pathValue;
            return pathValue.Substring(0, pathValue.LastIndexOf('.'));
        }

        private async UniTask LoadAsyncInternal<T>(string pathValue, Action<T> onLoadSuccess)
            where T : Object
        {
            var process = Resources.LoadAsync(pathValue);
            await UniTask.WaitUntil(() => process.isDone);
            onLoadSuccess?.Invoke(process.asset as T);
        }

        private static void EnsureDirectory(string directory)
        {
            if (string.IsNullOrEmpty(directory))
            {
                return;
            }

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        private async UniTask<BundleBuildInfo> LoadBuildInfoAsync(string buildInfoPath, CancellationToken token)
        {
            if (string.IsNullOrEmpty(buildInfoPath) || !File.Exists(buildInfoPath))
            {
                Log.Warning($"未找到 BuildInfo 文件，path:{buildInfoPath}", LogTag.Asset);
                return null;
            }

            try
            {
                string json = await UniTask.RunOnThreadPool(() => File.ReadAllText(buildInfoPath), cancellationToken: token);
                if (string.IsNullOrEmpty(json))
                {
                    Log.Warning($"BuildInfo 文件为空，path:{buildInfoPath}", LogTag.Asset);
                    return null;
                }

                return JsonUtility.FromJson<BundleBuildInfo>(json);
            }
            catch (Exception e)
            {
                Log.Error($"解析 BuildInfo 失败: {e.Message}", LogTag.Asset);
                return null;
            }
        }

        private async UniTask LoadBundlesAsync(
            BundleBuildInfo buildInfo,
            string rootPath,
            CancellationToken token,
            IProgress<LaunchProgress> progress = null)
        {
            if (buildInfo?.bundles == null || buildInfo.bundles.Count == 0)
            {
                Log.Warning("BuildInfo 中没有可加载的 bundle", LogTag.Asset);
                return;
            }

            if (_manifest == null)
            {
                string manifestName = GetManifestBundleName();
                await EnsureManifestLoaded(rootPath, manifestName, token);
            }

            for (int i = 0; i < buildInfo.bundles.Count; i++)
            {
                var bundleMeta = buildInfo.bundles[i];
                if (bundleMeta == null || string.IsNullOrEmpty(bundleMeta.name))
                {
                    continue;
                }
                await LoadBundleWithDependencies(bundleMeta.name, rootPath, token);
                progress?.Report(new LaunchProgress((i + 1) / (float)buildInfo.bundles.Count, $"Loading Bundle: {bundleMeta.name}"));
            }
        }

        private async UniTask EnsureManifestLoaded(string rootPath, string manifestBundleName, CancellationToken token)
        {
            if (_manifest != null || string.IsNullOrEmpty(manifestBundleName))
            {
                return;
            }

            string manifestPath = Path.Combine(rootPath, manifestBundleName);
            if (!File.Exists(manifestPath))
            {
                return;
            }

            try
            {
                AssetBundleCreateRequest request = AssetBundle.LoadFromFileAsync(manifestPath);
                await request.ToUniTask(cancellationToken: token);
                AssetBundle manifestBundle = request.assetBundle;
                if (manifestBundle == null)
                {
                    Log.Error($"加载 Manifest Bundle 失败: {manifestBundleName}", LogTag.Asset);
                    return;
                }

                _manifest = manifestBundle.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
                manifestBundle.Unload(false);
            }
            catch (Exception e)
            {
                Log.Error($"加载 Manifest 失败: {e.Message}", LogTag.Asset);
            }
        }

        private async UniTask LoadBundleWithDependencies(string bundleName, string rootPath, CancellationToken token)
        {
            if (_loadedBundles.ContainsKey(bundleName))
            {
                return;
            }

            if (_manifest != null)
            {
                string[] dependencies = _manifest.GetDirectDependencies(bundleName);
                foreach (string dependency in dependencies)
                {
                    await LoadBundleWithDependencies(dependency, rootPath, token);
                }
            }

            await LoadBundleInternal(bundleName, rootPath, token);
        }

        private async UniTask LoadBundleInternal(string bundleName, string rootPath, CancellationToken token)
        {
            if (_loadedBundles.ContainsKey(bundleName))
            {
                return;
            }

            string bundlePath = Path.Combine(rootPath, bundleName);
            if (!File.Exists(bundlePath))
            {
                Log.Warning($"Bundle 文件不存在: {bundlePath}", LogTag.Asset);
                return;
            }

            try
            {
                AssetBundleCreateRequest request = AssetBundle.LoadFromFileAsync(bundlePath);
                await request.ToUniTask(cancellationToken: token);
                AssetBundle bundle = request.assetBundle;
                if (bundle == null)
                {
                    Log.Error($"加载 bundle 失败: {bundleName}", LogTag.Asset);
                    return;
                }

                _loadedBundles[bundleName] = bundle;
            }
            catch (Exception e)
            {
                Log.Error($"加载 bundle 异常: {bundleName}, error:{e.Message}", LogTag.Asset);
            }
        }

        private static string NormalizeAssetPath(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath))
            {
                return string.Empty;
            }

            return assetPath.Replace('\\', '/');
        }

        private List<BundleDownloadTask> BuildDownloadPlan(BundleBuildInfo remoteInfo, string rootPath)
        {
            var plan = new List<BundleDownloadTask>();
            if (remoteInfo?.bundles == null)
            {
                return plan;
            }

            foreach (var bundleMeta in remoteInfo.bundles)
            {
                if (bundleMeta == null || string.IsNullOrEmpty(bundleMeta.name))
                {
                    continue;
                }

                string bundlePath = Path.Combine(rootPath, bundleMeta.name);
                bool missing = !File.Exists(bundlePath);
                bool mismatched = !missing && !HashUtil.IsMd5Match(bundlePath, bundleMeta.md5);
                if (missing || mismatched)
                {
                    plan.Add(new BundleDownloadTask(bundleMeta.name, mismatched));
                }
            }

            return plan;
        }

        private async UniTask ExecuteDownloadPlan(
            List<BundleDownloadTask> plan,
            string rootPath,
            string buildInfoPath,
            BundleBuildInfo buildInfo,
            CancellationToken token,
            IProgress<LaunchProgress> progress = null)
        {
            if (plan == null || plan.Count == 0)
            {
                return;
            }

            for (int i = 0; i < plan.Count; i++)
            {
                var task = plan[i];
                await DownloadBundleIfNeededAsync(task.Name, rootPath, token, task.Force);
                progress?.Report(new LaunchProgress((i + 1) / (float)plan.Count, $"Downloading Bundle: {task.Name}"));
            }

            if (buildInfo != null)
            {
                await SaveBuildInfoAsync(buildInfoPath, buildInfo, token);
            }
        }

        private readonly struct BundleDownloadTask
        {
            public BundleDownloadTask(string name, bool force)
            {
                Name = name;
                Force = force;
            }

            public string Name { get; }
            public bool Force { get; }
        }

        #endregion

        private static string GetEditorBundleOutputPath()
        {
            string projectRoot = Directory.GetParent(Application.dataPath)?.FullName ?? Application.dataPath;
            string relativePath = Const.AssetBundleOutputPath.TrimStart('/', '\\');
            return Path.Combine(projectRoot, relativePath);
        }

        private static string GetBundleCachePath()
        {
            return Path.Combine(Application.persistentDataPath, "AssetBundles");
        }
    }
}