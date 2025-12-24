using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using GameFramework.Asset;
using GameFramework.Utils;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GameEditor
{
    /// <summary>
    /// 编辑器下的资源打包工具
    /// </summary>
    public class AssetBundleEditorTool
    {
        private const string AssetBundleBuildPath = "Assets/BundleResources";
        private const string AssetBundleOutputPath = "Assets/BundleResourcesOutput";

        #region Asset Load Mode Switch

        [MenuItem("GameTools/Asset/EditorMode", true)]
        static bool ValidateSetEditorMode()
        {
            bool isEditor = AssetModule.LoadMode == AssetLoadMode.Editor;
            Menu.SetChecked("GameTools/Asset/EditorMode", isEditor);
            return !isEditor;
        }
        [MenuItem("GameTools/Asset/EditorMode", false, 220)]
        static void SetEditorMode()
        {
            SetAssetMode(AssetConst.EditorModeValue, "切换至 Editor Mode（直接读取工程资源）");
        }

        [MenuItem("GameTools/Asset/ResourcesMode", true)]
        static bool ValidateSetResourcesMode()
        {
            bool isResources = AssetModule.LoadMode == AssetLoadMode.Resources;
            Menu.SetChecked("GameTools/Asset/ResourcesMode", isResources);
            return !isResources;
        }
        [MenuItem("GameTools/Asset/ResourcesMode", false, 220)]
        static void SetResourcesMode()
        {
            SetAssetMode(AssetConst.ResourcesModeValue, "切换至 Resources Mode（读取 Resources 资源）");
        }

        [MenuItem("GameTools/Asset/LocalBundleMode", true)]
        static bool ValidateSetLocalBundleMode()
        {
            bool isLocalBundle = AssetModule.LoadMode == AssetLoadMode.LocalBundle;
            Menu.SetChecked("GameTools/Asset/LocalBundleMode", isLocalBundle);
            return !isLocalBundle;
        }
        [MenuItem("GameTools/Asset/LocalBundleMode", false, 220)]
        static void SetLocalBundleMode()
        {
            SetAssetMode(AssetConst.LocalBundleModeValue, "切换至 Local Bundle Mode（读取本地 AssetBundle）");
        }

        [MenuItem("GameTools/Asset/RemoteBundleMode", true)]
        static bool ValidateSetRemoteBundleMode()
        {
            bool isRemote = AssetModule.LoadMode == AssetLoadMode.RemoteBundle;
            Menu.SetChecked("GameTools/Asset/RemoteBundleMode", isRemote);
            return !isRemote;
        }
        [MenuItem("GameTools/Asset/RemoteBundleMode", false, 220)]
        static void SetRemoteBundleMode()
        {
            SetAssetMode(AssetConst.RemoteBundleModeValue, "切换至 Remote Bundle Mode（读取远端 AssetBundle）");
        }

        static void SetAssetMode(string modeValue, string logMessage)
        {
            EditorPrefs.SetString(AssetConst.AssetLoadModePrefsKey, modeValue);
            UpdateMenuChecks(modeValue);
            Log.Debug(logMessage);
        }

        static void UpdateMenuChecks(string currentMode)
        {
            Menu.SetChecked("GameTools/Asset/EditorMode", currentMode == AssetConst.EditorModeValue);
            Menu.SetChecked("GameTools/Asset/LocalBundleMode", currentMode == AssetConst.LocalBundleModeValue);
            Menu.SetChecked("GameTools/Asset/RemoteBundleMode", currentMode == AssetConst.RemoteBundleModeValue);
        }

        #endregion

        #region Build AssetBundles

        [MenuItem("GameTools/Asset/Build AssetBundles", false, 250)]
        static void BuildAllAssetBundles()
        {
            Log.Debug("开始打包AssetBundle...");

            if (!Directory.Exists(AssetBundleBuildPath))
            {
                Log.Error($"打包目录不存在: {AssetBundleBuildPath}");
                return;
            }

            if (!Directory.Exists(AssetBundleOutputPath))
            {
                Directory.CreateDirectory(AssetBundleOutputPath);
            }
            else
            {
                FileUtil.DeleteFileOrDirectory(AssetBundleOutputPath);
                Directory.CreateDirectory(AssetBundleOutputPath);
            }

            AssetBundleBuild[] builds = BuildBundleDefinitions();
            if (builds.Length == 0)
            {
                Log.Warning("未找到需要打包的资源。");
                return;
            }

            AssetBundleManifest manifest = BuildPipeline.BuildAssetBundles(
                AssetBundleOutputPath,
                builds,
                BuildAssetBundleOptions.None,
                EditorUserBuildSettings.activeBuildTarget);

            if (manifest == null)
            {
                Log.Error("AssetBundle 打包失败，未能生成 manifest。");
                return;
            }

            GenerateBundleBuildInfo(manifest, builds);

            AssetDatabase.Refresh();
            Log.Debug("AssetBundle 打包完成。", LogColor.Yellow);
        }

        static void GenerateBundleBuildInfo(AssetBundleManifest manifest, AssetBundleBuild[] builds)
        {
            var buildInfo = new BundleBuildInfo
            {
                version = PlayerSettings.bundleVersion,
                assets = new List<AssetMeta>(),
                bundles = new List<BundleMeta>()
            };

            foreach (AssetBundleBuild build in builds)
            {
                foreach (string assetPath in build.assetNames)
                {
                    buildInfo.assets.Add(new AssetMeta
                    {
                        name = GetAssetAlias(assetPath),
                        bundle = build.assetBundleName,
                        assetPath = assetPath
                    });
                }
            }

            foreach (string bundleName in manifest.GetAllAssetBundles())
            {
                string bundlePath = Path.Combine(AssetBundleOutputPath, bundleName);
                string md5 = HashUtil.ComputeFileMd5(bundlePath);
                if (string.IsNullOrEmpty(md5))
                {
                    Log.Warning($"无法计算 {bundleName} 的 MD5。");
                    continue;
                }

                buildInfo.bundles.Add(new BundleMeta
                {
                    name = bundleName,
                    md5 = md5
                });
            }

            string jsonPath = Path.Combine(AssetBundleOutputPath, Const.BuildInfoFileName);
            string json = JsonUtility.ToJson(buildInfo, true);
            File.WriteAllText(jsonPath, json);
            Log.Debug($"已生成 {jsonPath}。");
        }

        static string GetAssetAlias(string assetPath)
        {
            if (!assetPath.StartsWith(AssetBundleBuildPath, StringComparison.OrdinalIgnoreCase))
            {
                return Path.GetFileNameWithoutExtension(assetPath);
            }

            string relative = assetPath.Substring(AssetBundleBuildPath.Length).TrimStart('/', '\\');
            string extension = Path.GetExtension(relative);
            return string.IsNullOrEmpty(extension) ? relative : relative[..^extension.Length];
        }

        static AssetBundleBuild[] BuildBundleDefinitions()
        {
            var bundleBuilds = new List<AssetBundleBuild>();
            string[] subFolders = Directory.GetDirectories(AssetBundleBuildPath);

            foreach (string folder in subFolders)
            {
                string bundleName = Path.GetFileName(folder).ToLower();
                string[] assetPaths = Directory.GetFiles(folder, "*", SearchOption.AllDirectories)
                    .Where(path => !path.EndsWith(".meta"))
                    .Select(NormalizePath)
                    .ToArray();

                if (assetPaths.Length == 0)
                {
                    Log.Warning($"目录 {folder} 下没有可打包的资源，已跳过。");
                    continue;
                }

                bundleBuilds.Add(new AssetBundleBuild
                {
                    assetBundleName = bundleName,
                    assetNames = assetPaths
                });
            }

            return bundleBuilds.ToArray();
        }

        static string NormalizePath(string path)
        {
            string normalized = path.Replace('\\', '/');
            string dataPath = Application.dataPath.Replace('\\', '/');
            if (normalized.StartsWith(dataPath))
            {
                normalized = "Assets" + normalized.Substring(dataPath.Length);
            }

            return normalized;
        }

        #endregion

        #region Upload 2 CDN Server

        [MenuItem("GameTools/Asset/Upload Assets 2 CDN", false, 251)]
        static async void UploadAssets()
        {
            string serverUrl = Const.BundleCDNUploadUrl;
            string auth = Const.BundleCDNAuth;
            string platform = EditorUserBuildSettings.activeBuildTarget.ToString();
            string finalServerUrl = $"{serverUrl}/{platform}/";

            if (!Directory.Exists(AssetBundleOutputPath))
            {
                Log.Error($"找不到 AssetBundle 输出目录: {AssetBundleOutputPath}");
                return;
            }

            string[] files = Directory.GetFiles(AssetBundleOutputPath, "*", SearchOption.AllDirectories)
                .Where(path => !path.EndsWith(".meta", StringComparison.OrdinalIgnoreCase) &&
                               !path.EndsWith(".manifest", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            if (files.Length == 0)
            {
                Log.Warning("没有可上传的 AssetBundle 文件。");
                return;
            }

            Log.Debug($"开始上传 AssetBundle 到 CDN 服务器: {finalServerUrl}");
            using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
            string authToken = Convert.ToBase64String(Encoding.ASCII.GetBytes(auth));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authToken);

            try
            {
                for (int i = 0; i < files.Length; i++)
                {
                    string file = files[i];
                    string fileName = Path.GetFileName(file);
                    string fileUploadUrl = $"{finalServerUrl}{fileName}";
                    float progress = (i + 1f) / files.Length;
                    EditorUtility.DisplayProgressBar("上传 AssetBundle", fileName, progress);

                    byte[] data = File.ReadAllBytes(file);
                    using var content = new ByteArrayContent(data);
                    content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");

                    HttpResponseMessage response = await client.PutAsync(fileUploadUrl, content);
                    if (!response.IsSuccessStatusCode)
                    {
                        Log.Error($"上传 {fileName} 失败，状态码: {response.StatusCode}");
                        break;
                    }

                    Log.Debug($"已上传 {fileName}");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"上传 AssetBundle 失败: {ex.Message}");
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        #endregion

        #region Utils

        [MenuItem("GameTools/Asset/打开沙盒目录", false, 240)]
        static void OpenPersistentFolder()
        {
            string path = Application.persistentDataPath;
            if (Directory.Exists(path))
            {
                EditorUtility.RevealInFinder(path);
            }
            else
            {
                Log.Error($"沙盒目录不存在: {path}");
            }
        }

        /// <summary>
        /// 将 Bundle 资源合并到 Resources 目录中
        /// </summary>
        [MenuItem("GameTools/Asset/Merge Resources", false, 260)]
        static void MergeBundleResourcesInResources()
        {
            string resourcesPath = "Assets/Resources/";
            if (!Directory.Exists(resourcesPath))
            {
                Directory.CreateDirectory(resourcesPath);
            }

            if (!Directory.Exists(AssetBundleBuildPath))
            {
                Log.Error($"打包目录不存在: {AssetBundleBuildPath}");
                return;
            }

            string[] subFolders = Directory.GetDirectories(AssetBundleBuildPath);
            foreach (string folder in subFolders)
            {
                string[] assetPaths = Directory.GetFiles(folder, "*", SearchOption.AllDirectories)
                    .Where(path => !path.EndsWith(".meta"))
                    .ToArray();

                foreach (string assetPath in assetPaths)
                {
                    string relativePath = assetPath.Substring(AssetBundleBuildPath.Length).TrimStart('/', '\\');
                    string destPath = Path.Combine(resourcesPath, relativePath);
                    string destDir = Path.GetDirectoryName(destPath);
                    if (!Directory.Exists(destDir))
                    {
                        Directory.CreateDirectory(destDir);
                    }
                    File.Copy(assetPath, destPath, true);
                }
            }

            AssetDatabase.Refresh();
            Log.Debug("已将 Bundle 资源合并到 Resources 目录中。", LogColor.Yellow);
        }

        /// <summary>
        /// 右击资源合并到Resources目录中
        /// 右击对象可以是文件也可以是文件夹
        /// </summary>
        [MenuItem("Assets/Merge In Resources", false, 261)]
        static void MergeInResources()
        {
            string resourcesPath = "Assets/Resources/";
            if (!Directory.Exists(resourcesPath))
            {
                Directory.CreateDirectory(resourcesPath);
            }

            var selectedObjects = Selection.objects;
            foreach (var obj in selectedObjects)
            {
                string path = AssetDatabase.GetAssetPath(obj);
                if (!path.StartsWith(AssetBundleBuildPath, StringComparison.OrdinalIgnoreCase))
                {
                    Log.Warning($"选中的资源 {path} 不在 {AssetBundleBuildPath} 目录下，已跳过。");
                    continue;
                }

                if (Directory.Exists(path))
                {
                    // 处理文件夹
                    string[] assetPaths = Directory.GetFiles(path, "*", SearchOption.AllDirectories)
                        .Where(p => !p.EndsWith(".meta"))
                        .ToArray();

                    foreach (string assetPath in assetPaths)
                    {
                        string relativePath = assetPath.Substring(AssetBundleBuildPath.Length).TrimStart('/', '\\');
                        string destPath = Path.Combine(resourcesPath, relativePath);
                        string destDir = Path.GetDirectoryName(destPath);
                        if (!Directory.Exists(destDir))
                        {
                            Directory.CreateDirectory(destDir);
                        }
                        File.Copy(assetPath, destPath, true);
                    }
                }
                else if (File.Exists(path))
                {
                    // 处理单个文件
                    string relativePath = path.Substring(AssetBundleBuildPath.Length).TrimStart('/', '\\');
                    string destPath = Path.Combine(resourcesPath, relativePath);
                    string destDir = Path.GetDirectoryName(destPath);
                    if (!Directory.Exists(destDir))
                    {
                        Directory.CreateDirectory(destDir);
                    }
                    File.Copy(path, destPath, true);
                }
            }

            AssetDatabase.Refresh();
            Log.Debug("已将选中的 Bundle 资源合并到 Resources 目录中。", LogColor.Yellow);
        }
        [MenuItem("Assets/Merge In Resources", true)]
        static bool ValidateMergeInResources()
        {
            // 文件或文件夹必须是BundleResources下的
            var selectedObjects = Selection.objects;
            foreach (var obj in selectedObjects)
            {
                string path = AssetDatabase.GetAssetPath(obj);
                if (!path.StartsWith(AssetBundleBuildPath, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
            return selectedObjects.Length > 0;
        }

        /// <summary>
        /// 对游戏进行构建
        /// </summary>
        [MenuItem("GameTools/Build/Game Build", false, 300)]
        static void BuildGame()
        {
            // 如果LoadModel是Resources，则先将Bundle资源合并到Resources目录中，再进行构建
            if (AssetModule.LoadMode == AssetLoadMode.Resources)
            {
                MergeBundleResourcesInResources();
            }

            var enabledScenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();
            
            if (enabledScenes.Length == 0)
            {
                Log.Error("没有可构建的场景，请在 Build Settings 中勾选场景。");
                return;
            }

            string outputPath = EditorUtility.SaveFilePanel("选择构建输出路径", "", Application.productName, EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android ? "apk" : "");
            if (string.IsNullOrEmpty(outputPath))
            {
                Log.Warning("已取消构建。");
                return;
            }

            var options = new BuildPlayerOptions
            {
                scenes = enabledScenes,
                target = EditorUserBuildSettings.activeBuildTarget,
                locationPathName = outputPath,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Log.Error($"构建失败，结果：{report.summary.result}，耗时：{report.summary.totalTime}");
            }
            else
            {
                Log.Debug($"构建成功，耗时：{report.summary.totalTime}，输出路径：{report.summary.outputPath}", LogColor.Green);
            }
        }

        #endregion
    }
}