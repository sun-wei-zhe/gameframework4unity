// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 场景跳转工具
// @Date: 2025-9-26
// ==================================================

using GameFramework.Utils;
using UnityEditor;

namespace GameEditor
{
    /// <summary>
    /// 场景跳转工具
    /// </summary>
    public class JumpSceneEditorTool : EditorWindow
    {
        [MenuItem("GameTools/Scene/Launch", false, 200)]
        static void JumpLaunchScene()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Launch.unity");
        }

        [MenuItem("GameTools/Scene/Login", false, 201)]
        static void JumpLoginScene()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Login.unity");
        }

        [MenuItem("GameTools/Scene/Home", false, 202)]
        static void JumpHomeScene()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Home.unity");
        }

        [MenuItem("GameTools/Scene/Puzzle", false, 203)]
        static void JumpPuzzleScene()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Puzzle.unity");
        }

        [MenuItem("GameTools/Scene/Test", false, 210)]
        static void JumpTestScene()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/ScenesEditor/Test.unity");
        }
    }
}