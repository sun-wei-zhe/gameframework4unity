// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 场景基类
// @Date: 2024-4-16
// ==================================================

using UnityEngine;

public abstract class SceneBase : MonoBehaviour
{
    public abstract GameScene Scene { get; }

    public object SceneData { get; private set; }

    public void SetData(object data)
    {
        SceneData = data;
    }

    /*
     * 调用顺序：
       onSceneLoaded
       SceneBaseComponet find
    -> Init
    -> PreEnterScene
       wait LoadingView closed
    -> PostEnterScene
       load another scene
    -> ExitScene
     */

    public void Init()
    {
        OnSceneInit();
    }

    public void PreEnterScene()
    {
        OnScenePreEnter();
    }

    public void PostEnterScene()
    {
        OnScenePostEnter();
    }

    public void ExitScene()
    {
        OnSceneExit();
    }

    /// <summary>
    /// 设置完场景数据后调用
    /// SetData -> Init
    /// </summary>
    protected virtual void OnSceneInit() { }

    /// <summary>
    /// 初始化完场景后调用
    /// Init -> PreEnterScene
    /// </summary>
    protected virtual void OnScenePreEnter() { }

    /// <summary>
    /// 等待 LoadingView 关闭后调用
    /// LoadingView closed -> PostEnterScene
    /// </summary>
    protected virtual void OnScenePostEnter() { }

    /// <summary>
    /// 切换场景前调用
    /// </summary>
    protected virtual void OnSceneExit() { }
}

public abstract class SceneBase<T> : SceneBase where T : class
{
    public new T SceneData => base.SceneData as T;
}