// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 快捷工具菜单
// @Date: 2022-12-02
// ==================================================

using System.Reflection;
using UnityEngine;
using UnityEditor;
using GameFramework.Utils;

namespace GameFramework
{
    #region HotKey

    public static class QuickToolsHotKey
    {
        [MenuItem("Tools/小工具（Gadgets）/HotKey/Clear Console &c", false, 300)]
        public static void ClearConsole()
        {
            var assembly = Assembly.GetAssembly(typeof(SceneView));
            var logEntries = assembly.GetType("UnityEditor.LogEntries");
            var method = logEntries.GetMethod("Clear", BindingFlags.Static | BindingFlags.Public);
            if (method != null)
            {
                method.Invoke(null, null);
                GUIUtility.keyboardControl = 0;
            }
            else
            {
                Log.Warning("Can't find clear method");
            }
        }

        [MenuItem("Tools/小工具（Gadgets）/HotKey/Align View to MainCamera &#f", false, 301)]
        public static void AlignViewToMainCamera()
        {
            if (SceneView.lastActiveSceneView != null && Camera.main != null)
            {
                SceneView.lastActiveSceneView.orthographic = true;
                SceneView.lastActiveSceneView.AlignViewToObject(Camera.main.transform);
            }
        }
    }

    #endregion
}