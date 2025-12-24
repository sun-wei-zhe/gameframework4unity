// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: Loading至第一个场景
// @Date: 2022-12-06
// ==================================================

using System;
using Cysharp.Threading.Tasks;
using GameFramework.GameCore;
using GameFramework.Save;
using GameFramework.UI;
using GameFramework.Utils;
using UnityEngine;

namespace GameFramework.Loading
{
    public class LoadingToFirstScene : LoadingBase
    {
        public override GameScene TargetScene
        {
            get
            {
                if (Enum.TryParse<GameScene>(GameLauncher.FIRST_SCENE_NAME, out var scene))
                {
                    return scene;
                }
                Log.Error($"[LoadingToFirstScene] Parse FIRST_SCENE_NAME {GameLauncher.FIRST_SCENE_NAME} to GameScene failed!", LogTag.Loading);
                return GameScene.None;
            }
        }

        #region Override Methods

        protected override void OnShowDone()
        {
            base.OnShowDone();
            Game.Event.Subscribe<LaunchProgress>(Event.EventEnum.OnLaunchProgressChanged, OnLaunchProgressChanged);
        }

        protected override async UniTaskVoid DoLoading()
        {
            Log.Debug($"[LoadingToFirstScene] Start {Time.realtimeSinceStartup}");

            Game.UI.CloseOthers();

            await PrepareAssets();

            await PlayIntroductionMovie();

            Game.UI.CloseLoadingView();

            Log.Debug($"[LoadingToFirstScene] Done {Time.realtimeSinceStartup}");
        }

        #endregion

        private async UniTask PrepareAssets()
        {
            await UniTask.WaitUntil(() => Game.Asset != null && Game.Asset.IsInit);
        }

        private void OnLaunchProgressChanged(LaunchProgress progress)
        {
            SetProgress(progress.Value, progress.Tips);
        }

        private async UniTask PlayIntroductionMovie()
        {
            // 判断是否是第一次登录,测试先注释的第一次登录的逻辑
            bool isFirstLogin = !Game.Save.HasKey(SaveKey.HasLoggedIn); //true;
            if (isFirstLogin)
            {
                Game.Save.SetBool(SaveKey.HasLoggedIn, true);

                var videoFinishCTS = new UniTaskCompletionSource();
                var moviePlayPanelData = new MoviePlayPanelData
                {
                    TargetPanel = UIEnum.None,
                    OnVideoFinishedCallback = () => videoFinishCTS.TrySetResult(),
                    VideoID = 1003,
                    SkipButtonDelay = 8.0f
                };
                Game.UI.Open(UIEnum.MoviePlayPanel, moviePlayPanelData);

                await UniTask.WhenAll(
                    LoadTargetSceneAsync(),
                    videoFinishCTS.Task
                );
            }
            else
            {
                await UniTask.Delay(TimeSpan.FromSeconds(0.5));
                await LoadTargetSceneAsync();
            }
        }
    }
}