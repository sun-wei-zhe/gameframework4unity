// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 转场基类
// @Date: 2022-12-06
// ==================================================

using Cysharp.Threading.Tasks;
using GameFramework.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GameFramework.Loading
{
    /// <summary>
    /// 转场基类
    /// </summary>
    public abstract class LoadingBase : UIPanel
    {
        [SerializeField] TMP_Text _txtProgress;
        [SerializeField] Slider _sldProgress;

        #region Const

        protected const string LOADING_SCENE_PATH = "Loading";

        #endregion

        public abstract GameScene TargetScene { get; }

        #region Override Attributes

        public override UILayer Layer => UILayer.Loading;
        protected override string ShowSound => null;
        protected override string HideSound => null;

        #endregion

        #region Protected Attributes

        protected LoadingViewBase _loadingView;

        #endregion

        #region Override & Abstract Methods

        protected override void OnPrepared()
        {
            _loadingView = GetComponent<LoadingViewBase>();
        }

        protected override async UniTask DoShow()
        {
            await _loadingView.BeforeLoading();
        }

        protected override void OnShowDone()
        {
            SetProgress(0);
            _loadingView.Loading();
            DoLoading().Forget();
        }

        protected override async UniTask DoHide()
        {
            await _loadingView.AfterLoading();
        }

        protected abstract UniTaskVoid DoLoading();

        protected async virtual UniTask<AsyncOperation> LoadTargetSceneAsync()
        {
            AsyncOperation ao = SceneManager.LoadSceneAsync(TargetScene.ToString());
            ao.allowSceneActivation = false;
            while (!ao.isDone)
            {
                float progressNormalized = ao.progress;
                float progress = progressNormalized < 0.9f ? progressNormalized * 100 : 100;
                SetProgress(progress);

                if (progressNormalized >= 0.9f)
                    ao.allowSceneActivation = true;
                
                await UniTask.Yield();
            }
            ao.allowSceneActivation = true;
            await UniTask.Yield();
            return ao;
        }

        protected void SetProgress(float progress)
        {
            if (_txtProgress != null)
            {
                _txtProgress.text = $"Loading... {progress}%";
            }
            if (_sldProgress != null)
            {
                _sldProgress.value = progress;
            }
        }

        /// <param name="progress">0-1</param>
        /// <param name="tips"></param>
        protected void SetProgress(float progress, string tips)
        {
            if (_txtProgress != null)
            {
                _txtProgress.text = $"{tips} {(int)(progress * 100)}%";
            }
            if (_sldProgress != null)
            {
                _sldProgress.value = progress * 100;
            }
        }

        #endregion
    }
}