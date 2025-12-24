// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 把导表工具导出的配置表Json文件导入到工程中来
// @Date: 2023-10-6
// ==================================================

using System.IO;
using GameFramework.Utils;
using UnityEditor;
using UnityEngine;

namespace GameEditor
{
    /// <summary>
    /// 把导表工具导出的配置表Json文件导入到工程中来
    /// </summary>
    public sealed class ImportConfigsEditorTool : EditorWindow
    {
#if UNITY_EDITOR_OSX
        // 批处理文件名
        public static string CommandFileName = "refresh_config_mac.sh";
#else
        // 批处理文件名
        public static string CommandFileName = "refresh_config.bat";
#endif

        [MenuItem("GameTools/Config/拉新 & 刷新配置", false, 20)]
        public static void ReimportAllConfigAndVO()
        {
            //拉取最新配置
            string path = Path.Combine(Application.dataPath, $"../CommandFiles/{CommandFileName}");
            string param = $"{PathHelper.ConfigProjRootPath} true"; // param1：Config工程根目录，param2：Config工程是否拉新
#if UNITY_EDITOR_WIN
            param = param.Replace('/', '\\');
            EditorToolUtils.RunBatchScript(path, param);
#elif UNITY_EDITOR_OSX
            EditorToolUtils.RunShellScript(path, param);
#endif
            AssetDatabase.Refresh();
            Log.Debug("刷新配置完成", LogColor.Green);
        }

        [MenuItem("GameTools/Config/不拉新 & 直接刷新配置", false, 20)]
        public static void CopyConfigAndVO()
        {
            //拉取最新配置
            string path = Path.Combine(Application.dataPath, $"../CommandFiles/{CommandFileName}");
            string param = PathHelper.ConfigProjRootPath;
#if UNITY_EDITOR_WIN
            param = param.Replace('/', '\\');
            EditorToolUtils.RunBatchScript(path, param);
#elif UNITY_EDITOR_OSX
            EditorToolUtils.RunShellScript(path, param);
#endif
            AssetDatabase.Refresh();
            Log.Debug("拷贝配置完成", LogColor.Green);
        }
    }
}