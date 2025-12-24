// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: Proto编译工具
// @Date: 2024-4-7
// ==================================================

using System.IO;
using GameFramework.Utils;
using UnityEditor;
using UnityEngine;

namespace GameEditor
{
    /// <summary>
    /// Proto编译工具
    /// </summary>
    public sealed class CompileProtosEditorTool : EditorWindow
    {
#if UNITY_EDITOR_OSX
        // 批处理文件名
        public static string CommandFileName = "compile_pb_mac.sh";
#else
        // 批处理文件名
        public static string CommandFileName = "compile_pb.bat";
#endif
        // 目标目录：Unity工程中存放Proto文件的目录
        public static string DestProtoDirectoryFullPath = Application.dataPath + "/Scripts/Protos";

        [MenuItem("GameTools/Net/重新编译protobuf", false, 1)]
        public static void CompilePBandReimportCSGenerated()
        {
            // 删除Unity工程Proto文件夹里原来的文件
            if (Directory.Exists(DestProtoDirectoryFullPath))
            {
                DirectoryInfo directory = new DirectoryInfo(DestProtoDirectoryFullPath);
                FileInfo[] files = directory.GetFiles("*", SearchOption.AllDirectories);

                for (int i = 0; i < files.Length; i++)
                {
                    FileInfo file = files[i];
                    File.Delete(file.FullName);
                }
            }
            else //创建文件夹
            {
                Directory.CreateDirectory(DestProtoDirectoryFullPath);
            }

            string path = Path.Combine(Application.dataPath, $"../CommandFiles/{CommandFileName}");
#if UNITY_EDITOR_WIN
            EditorToolUtils.RunBatchScript(path, PathHelper.ProtoProjRootPath);
#elif UNITY_EDITOR_OSX
            EditorToolUtils.RunShellScript(path, PathHelper.ProtoProjRootPath);
#endif
            AssetDatabase.Refresh();
            Log.Debug("编译protobuf完成", LogColor.Green);
        }
    }
}