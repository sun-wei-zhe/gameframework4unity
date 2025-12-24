// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 游戏启动器，负责启动流程
// @Date: 2022-12-05
// ==================================================

using System;
using System.Threading;
using UnityEngine;
using Cysharp.Threading.Tasks;
using GameFramework.Asset;
using GameFramework.Audio;
using GameFramework.Event;
using GameFramework.UI;
using GameFramework.Video;
using GameFramework.Config;
using GameFramework.Net;
using GameFramework.Data;
using GameFramework.Utils;
using GameFramework.GameCamera;
using GameFramework.Save;

namespace GameFramework.GameCore
{
    public struct LaunchProgress
    {
        public float Value;
        public string Tips;
        public LaunchProgress(float progress, string tips)
        {
            Value = progress;
            Tips = tips;
        }
    }

    /// <summary>
    /// 游戏启动器，负责启动流程
    /// </summary>
    public class GameLauncher : Launcher
    {
        #region Const

        /// <summary>
        /// 加载的第一个场景的名字
        /// </summary>
        public const string FIRST_SCENE_NAME = SceneConst.Login;
        
        #endregion

        #region SerializeField

        [SerializeField] Camera _rootCamera;

        /// <summary>
        /// UI根节点
        /// </summary>
        [SerializeField] RectTransform _uiRoot;

        /// <summary>
        /// UI相机
        /// </summary>
        [SerializeField] Camera _uiCamera;

        /// <summary>
        /// UI的EventSystem
        /// </summary>
        [SerializeField] GameObject _uiEvent;

        /// <summary>
        /// 游戏唯一遮罩
        /// </summary>
        [SerializeField] UIOverlay _uiOverlay;

        /// <summary>
        /// 音频模块资源
        /// </summary>
        [SerializeField] AudioModuleSource _audioModuleSource;

        #endregion

        #region Private Attributes

        private CancellationTokenSource _cancelTokenSource;

        #endregion

        #region Override Methods

        public override void Launch()
        {
            _cancelTokenSource = new CancellationTokenSource();
            LaunchAsync().Forget();
        }

        public override void Cancel()
        {
            if (_cancelTokenSource == null)
            {
                return;
            }

            _cancelTokenSource.Cancel();
            _cancelTokenSource.Dispose();
            _cancelTokenSource = null;
            Log.Debug("[Launcher] Launch canceled");
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 异步启动方法，所有需要在启动时分配或初始化的逻辑都可以写在这里，后期如果功能比较分散可以partial
        /// 需要注意：
        /// ********************************************************************
        /// 方法中若存在异步想使用await，都必须增加cancelToken，用作统一cancel
        /// 同步方法不需要
        /// ********************************************************************
        /// 如果想实现launch时的表现，可以在launcher里增加launcherView，在这里控制progress以及显隐等
        /// </summary>
        private async UniTaskVoid LaunchAsync()
        {
            CancellationToken cancelToken = _cancelTokenSource.Token;

            InitSettings();
            await UniTask.NextFrame(cancelToken);

            InitHelpers();
            await UniTask.NextFrame(cancelToken);

            Game.Camera = GameManager.Instance.GetModule<CameraModule>();
            Game.Camera.Init(_rootCamera);

            Game.Event = GameManager.Instance.GetModule<EventModule>();

            Game.Gesture = GameManager.Instance.GetModule<GestureModule>();
            Game.Gesture.Init();

            Game.UI = GameManager.Instance.GetModule<UIModule>();
            Game.UI.Init(_uiCamera, _uiEvent, _uiRoot, _uiOverlay);

            Game.Scene = GameManager.Instance.GetModule<SceneModule>();
            Game.Scene.Init();

            Game.Net = GameManager.Instance.GetModule<NetModule>();
            Game.Net.Init();

            Game.Asset = GameManager.Instance.GetModule<AssetModule>();
            Game.Scene.LoadFirstScene(GameScene.Login);
            await Game.Asset.Init(cancelToken, new Progress<LaunchProgress>(p =>
            {
                Game.Event.Publish(EventEnum.OnLaunchProgressChanged, p);
            }));

            Game.Config = GameManager.Instance.GetModule<ConfigModule>();
            Game.Config.Init();

            Game.Save = GameManager.Instance.GetModule<SaveModule>();
            Game.Save.Init();

            Game.Data = GameManager.Instance.GetModule<DataModule>();
            Game.Data.Init();

            Game.Audio = GameManager.Instance.GetModule<AudioModule>();
            Game.Audio.Init(_audioModuleSource);

            Game.Video = GameManager.Instance.GetModule<VideoModule>();
            Game.Video.Init();

            await UniTask.Delay(TimeSpan.FromSeconds(0.1f), cancellationToken: cancelToken);
            _cancelTokenSource.Dispose();
            _cancelTokenSource = null;
            IsDone = true;

            Log.Debug("[Launcher] Launch done");
        }

        private void InitSettings()
        {
            // 设置主线程语言为英文，保证 ToString 方法在不同语言的设备上输出一致。
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            // 设置帧率。
            Application.targetFrameRate = 60;
            // 设置分辨率。
            InitResolution();
        }

        private void InitHelpers()
        {
            SensitiveWordsHelper.Init();
        }

        private void InitResolution()
        {
#if !UNITY_IOS
            int designWidth = GameManager.Instance.DesignWidth;
            int designHeight = GameManager.Instance.DesignHeight;
            int screenWidth = Screen.width;
            int screenHeight = Screen.height;
            int fitWidth = designWidth;
            int fitHeight = designHeight;
            float designRatio = (float) designWidth / designHeight;
            float screenRatio = (float) screenWidth / screenHeight;
            if (designRatio < screenRatio)
            {
                fitWidth = Mathf.CeilToInt(fitHeight * screenRatio);
            }
            else if (designRatio > screenRatio)
            {
                fitHeight = Mathf.CeilToInt(fitWidth / screenRatio);
            }

            Log.Debug($"[Launcher] InitResolution: ({screenWidth}, {screenHeight}) -> ({fitWidth}, {fitHeight}), DesignSize = ({designWidth}, {designHeight}), DesignRatio = {designRatio}, ScreenRatio = {screenRatio}");
            if (fitWidth < screenWidth)
            {
                Screen.SetResolution(fitWidth, fitHeight, true);
            }
#endif
        }

        #endregion
    }
}