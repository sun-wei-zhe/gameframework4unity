// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 跳转至主页的Loading
// @Date: 2024-07-8
// ==================================================

using System;
using Cysharp.Threading.Tasks;
using GameFramework.GameCore;
using GameFramework.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameFramework.Loading
{
    public class LoadingToHomeScene : LoadingBase
    {
        public override GameScene TargetScene => GameScene.Home;

        protected override async UniTaskVoid DoLoading()
        {
            Log.Debug($"[LoadingToHomeScene] Start {Time.realtimeSinceStartup}", LogTag.Loading);

            Game.UI.CloseOthers();

            await SceneManager.LoadSceneAsync(LOADING_SCENE_PATH).ToUniTask();
            await UniTask.Delay(TimeSpan.FromSeconds(0.5));
            await LoadTargetSceneAsync();

            Game.UI.CloseLoadingView();

            Log.Debug($"[LoadingToHomeScene] Done {Time.realtimeSinceStartup}", LogTag.Loading);
        }
    }
}