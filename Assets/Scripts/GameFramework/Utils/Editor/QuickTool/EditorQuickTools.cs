// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 快捷工具菜单和窗口
// @Date: 2022-12-02
// ==================================================

using UnityEngine;
using UnityEditor;

namespace GameFramework
{
    public sealed class EditorQuickTools : EditorWindow
    {
        [MenuItem("Tools/小工具（Gadgets）/Quick Tools", false, 302)]
        public static void CreateWindow()
        {
            var window = GetWindow<EditorQuickTools>();
            window.titleContent = new GUIContent("Quick Tools");
            window.minSize = new Vector2(150f, 50f);
            window.Show();
        }

        private void OnGUI()
        {
            EditorGUILayout.Space();
            EditorGUILayout.BeginVertical();
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Open C# Project"))
            {
                EditorApplication.ExecuteMenuItem("Assets/Open C# Project");
            }

            if (GUILayout.Button("Refresh"))
            {
                EditorApplication.ExecuteMenuItem("Assets/Refresh");
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Align Camera View"))
            {
                QuickToolsHotKey.AlignViewToMainCamera();
            }

            //if (GUILayout.Button("Clear Console"))
            //{
            //    QuickToolsHotKey.ClearConsole();
            //}

            if (GUILayout.Button("Open Launch Scene"))
            {
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Launch.unity");
            }

            if (GUILayout.Button("Open Puzzle Scene"))
            {
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Puzzle.unity");
            }

            if (GUILayout.Button("Open Test Scene"))
            {
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Test.unity");
            }

            if (GUILayout.Button("Open TestPuzzle Scene"))
            {
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/TestPuzzleTile.unity");
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();
        }
    }
}