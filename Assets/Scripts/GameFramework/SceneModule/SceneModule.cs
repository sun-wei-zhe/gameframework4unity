// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 场景切换模块
// @Date: 2023-10-9
// ==================================================

using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using GameFramework.GameCore;
using GameFramework.UI;
using GameFramework.Utils;
using UnityEngine.SceneManagement;

/// <summary>
/// 定义游戏场景
/// 枚举值需与场景资源的名字保持一致
/// </summary>
public enum GameScene
{
    None,
    Login,
    Home,
    Puzzle,
}

/// <summary>
/// 需要和场景名称保持一致
/// </summary>
public static class SceneConst
{
    public const string Login = "Login";
    public const string Home = "Home";
    public const string Puzzle = "Puzzle";
}

public class SceneSnapshot
{
    public GameScene Scene;
    public List<(UIEnum UIEnum, UIData Data)> UIStack = new();
}

/// <summary>
/// 场景切换模块
/// </summary>
public class SceneModule : GameModule
{
    public GameScene PreviousScene { get; private set; }
    public GameScene CurrentScene { get; private set; }
    public bool IsLoading => CurrentScene == GameScene.None && PreviousScene != GameScene.None;

    private Dictionary<GameScene, SceneSnapshot> _sceneSnapshots = new();
    private Action _onLoaded;
    private object _sceneData;
    private UIEnum? _uiRestoredOnLoaded;
    private GameScene _targetScene;
    private SceneBase _curSceneCtrl;

    public void Init()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    /// <summary>
    /// 加载场景
    /// </summary>
    /// <param name="scene"></param>
    /// <param name="sceneData"></param>
    /// <param name="onLoaded">PostEnterScene后才执行onLoad回调</param>
    /// <param name="uiRestoredOnLoaded">OnLoad回调后才会执行RestoreUI流程</param>
    public void LoadScene(GameScene scene, object sceneData = null, Action onLoaded = null, UIEnum? uiRestoredOnLoaded = null)
    {
        _sceneData = sceneData;
        _onLoaded = onLoaded;
        _uiRestoredOnLoaded = uiRestoredOnLoaded;
        _targetScene = scene;

        TakeCurrentSceneSnapshot();

        _curSceneCtrl?.ExitScene();
        _curSceneCtrl = null;

        // 如果没找到对应场景的LoadingView，则直接加载场景
        if (!Game.UI.TryOpenLoadingView(scene))
        {
            SceneManager.LoadScene(scene.ToString());
        }
    }

    public void LoadFirstScene(GameScene scene, object sceneData = null)
    {
        _sceneData = sceneData;
        _onLoaded = null;
        _uiRestoredOnLoaded = null;
        _targetScene = scene;

        Game.UI.OpenFirstLoadingView();
    }

    public T GetSceneData<T>()
    {
        return (T)_sceneData;
    }

    private void TakeCurrentSceneSnapshot()
    {
        if (!_sceneSnapshots.TryGetValue(CurrentScene, out var snapshot))
        {
            snapshot = new SceneSnapshot()
            {
                Scene = CurrentScene
            };
            _sceneSnapshots.Add(CurrentScene, snapshot);
        }

        // 记录当前场景的UI状态
        var reversedUIStack = new List<UIPanel>();
        foreach (var panel in Game.UI.OpenedStack)
        {
            reversedUIStack.Add(panel);
        }
        foreach (var panel in Game.UI.SuspendedStack)
        {
            reversedUIStack.Add(panel);
        }
        snapshot.UIStack.Clear();
        for (int i = reversedUIStack.Count - 1; i >= 0; i--)
        {
            var panel = reversedUIStack[i];
            snapshot.UIStack.Add((panel.UIEnum, panel.Data));
        }
    }

    #region Event Callback

    /// <summary>
    /// 场景加载完毕Callback
    /// 场景中全部资源、脚本加载完毕才会被调用
    /// </summary>
    /// <param name="scene"></param>
    /// <param name="mode"></param>
    private async void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single)
        {
            Log.Error($"[scene] LoadSceneMode is not Single, mode: {mode}");
            return;
        }
        
        // Record CurSceneName
        CurrentScene = scene.name switch
        {
            SceneConst.Login => GameScene.Login,
            SceneConst.Home => GameScene.Home,
            SceneConst.Puzzle => GameScene.Puzzle,
            _ => GameScene.None
        };
        
        // Init SceneCtrl
        var roots = scene.GetRootGameObjects();
        if (!roots.IsNullOrEmpty())
        {
            foreach (var root in roots)
            {
                var sceneCtrl = root.GetComponent<SceneBase>();
                if (sceneCtrl != null)
                {
                    _curSceneCtrl = sceneCtrl;
                    sceneCtrl.SetData(_sceneData);
                    sceneCtrl.Init();
                    sceneCtrl.PreEnterScene();
                    await UniTask.WaitUntil(() => !Game.UI.InLoading);
                    sceneCtrl.PostEnterScene();
                    break;
                }
            }
        }

        // Process OnLoaded & RestoreUI
        if (_targetScene != GameScene.None && _targetScene == CurrentScene)
        {
            if (_uiRestoredOnLoaded != null)
            {
                if (_sceneSnapshots.TryGetValue(_targetScene, out var snapshot))
                {
                    int targetUIIndex = snapshot.UIStack.FindIndex(x => x.UIEnum == _uiRestoredOnLoaded);
                    if (targetUIIndex != -1)
                    {
                        for (int i = 0; i <= targetUIIndex; i++)
                        {
                            var (uiEnum, data) = snapshot.UIStack[i];
                            Game.UI.Open(uiEnum, data);
                        }
                    }
                    else
                    {
                        Game.UI.Open(_uiRestoredOnLoaded.Value);
                    }
                }
                else
                {
                    Log.Warning($"[scene] Scene[{_targetScene}] Snapshot is null, Failed to restore UI!");
                }
            }
            _uiRestoredOnLoaded = null;

            _onLoaded?.Invoke();
            _onLoaded = null;

            _targetScene = GameScene.None;
        }
    }


    private void OnSceneUnloaded(Scene scene)
    {
        PreviousScene = scene.name switch
        {
            SceneConst.Login => GameScene.Login,
            SceneConst.Home => GameScene.Home,
            SceneConst.Puzzle => GameScene.Puzzle,
            _ => GameScene.None
        };

        CurrentScene = GameScene.None;
    }

    #endregion
}