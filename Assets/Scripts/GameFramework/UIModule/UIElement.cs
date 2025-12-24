// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: UI元素基础对象
// @Date: 2022-11-23
// ==================================================

using Cysharp.Threading.Tasks;
using GameFramework.GameCore;
using GameFramework.Utils;
using System;
using System.Threading;
using UnityEngine;

namespace GameFramework.UI
{
    /*
     生命周期:

    ->OpenUI
    OnDataSet
    
    OnPreparing  (first create
    DoPrepare    (first create
    OnPrepared   (first create

    OnInit       (first create

    OnShowStart
    DoShow
    OnShowDone

    ->CloseUI
    OnHideStart
    DoHide
    OnHideDone

     */

    /// <summary>
    /// UI元素基类
    /// </summary>
    public abstract class UIElement : MonoBehaviour
    {
        #region UI Status

        private enum UIStatus
        {
            None,
            Preparing,
            Prepared,
            Showing,
            Idle,
            Hiding,
            Hidden,
            Destroyed
        }

        #endregion

        #region Public Attributes
        
        public UIEnum UIEnum
        {
            get
            {
                if (_uiEnum == UIEnum.None)
                {
                    var clsName = GetType().Name;
                    if (Enum.TryParse<UIEnum>(clsName, out var uiEnum))
                    {
                        _uiEnum = uiEnum;
                    }
                    else
                    {
                        Log.Error($"[UIElement] {name}: Can not parse UIEnum from {clsName}.", LogTag.UI);
                    }
                }
                return _uiEnum;
            }
        }

        public UIData Data
        {
            get => _data;
            set
            {
                _data = value;
                OnDataSet();
            }
        }

        #endregion

        #region Private & Protected Attributes

        private UIStatus _status = UIStatus.None;
        private bool _isClosing;
        private UIEnum _uiEnum;

        protected UIData _data;
        protected UIAnimator _uiAnimator;
        protected CancellationTokenSource _showCTS;
        protected CancellationTokenSource _hideCTS;
        protected UnityEngine.Object _assetObj;

        #endregion

        #region Protected Attributes

        /// <summary>
        /// 资源的路径，当前资源加载机制都是使用的Resources 确保资源路径在Resources下存在
        /// </summary>
        protected virtual string AssetPath => null;
        protected virtual string ShowAnimName => null;
        protected virtual string HideAnimName => null;
        protected virtual string ShowSound => null;
        protected virtual string HideSound => null;

        #endregion

        #region Public & Protected Methods

        public bool IsIdle()
        {
            return _status == UIStatus.Idle;
        }

        public bool IsHidden()
        {
            return _status == UIStatus.Hidden;
        }

        public bool IsClosing()
        {
            return _isClosing;
        }

        public bool IsDestroyed()
        {
            return _status == UIStatus.Destroyed;
        }

        public async UniTask Prepare()
        {
            gameObject.SetActive(false);
            _status = UIStatus.Preparing;
            OnPreparing();
            await DoPrepare();
            _status = UIStatus.Prepared;
            OnPrepared();
        }

        public void Init()
        {
            OnInit();
        }

        protected virtual void OnInit() { }

        protected virtual void OnDataSet() { }

        protected virtual void OnPreparing() { }

        protected virtual async UniTask DoPrepare()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                if (transform.GetChild(i).TryGetComponent<UIAnimator>(out _uiAnimator))
                {
                    break;
                }
            }

            if (!string.IsNullOrEmpty(AssetPath) && _assetObj == null)
            {
                await LoadAsyncAsset(AssetPath);
            }
        }

        protected async UniTask LoadAsyncAsset(string pathValue)
        {
            var loadRequest = Resources.LoadAsync(pathValue);
            await UniTask.WaitUntil(() => loadRequest.isDone);
            _assetObj = loadRequest.asset;
        }

        protected virtual void OnPrepared() { }

        public void DoUpdate()
        {
            OnUpdate();
        }

        protected virtual void OnUpdate() { }

        public async UniTask Show()
        {
            if (_isClosing)
            {
                Log.Error($"[UIElement] {name}: Can not show when closing.", LogTag.UI);
                return;
            }

            if (!CanShow())
            {
                if (_status == UIStatus.Showing)
                {
                    await UniTask.WaitUntil(IsIdle, cancellationToken: _showCTS.Token);
                }

                return;
            }

            _status = UIStatus.Showing;
            gameObject.SetActive(true);
            OnShowStart();
            if (!string.IsNullOrEmpty(ShowSound))
            {
                Game.Audio.PlaySound(ShowSound);
            }

            await DoShow();
            _status = UIStatus.Idle;

            OnShowDone();
        }

        protected virtual bool CanShow()
        {
            if (_status == UIStatus.Prepared || _status == UIStatus.Hidden)
            {
                return true;
            }

            if (_status == UIStatus.Showing || _status == UIStatus.Idle)
            {
                return false;
            }

            Log.Error($"[UIElement] {name}: Can not show when status is {_status}.", LogTag.UI);
            return false;
        }

        protected virtual void OnShowStart() { }

        protected virtual async UniTask DoShow()
        {
            string showAnimName = ShowAnimName;
            if (!string.IsNullOrEmpty(showAnimName) && _uiAnimator != null)
            {
                _showCTS = new CancellationTokenSource();
                CancellationToken cancelToken = _showCTS.Token;
                double showTime = _uiAnimator.Play(showAnimName);
                await UniTask.Delay(TimeSpan.FromSeconds(showTime), cancellationToken: cancelToken);
                _showCTS.Dispose();
                _showCTS = null;
            }
        }

        protected virtual void OnShowDone() { }

        public async UniTask Hide()
        {
            if (!CanHide())
            {
                if (_status == UIStatus.Hiding)
                {
                    await UniTask.WaitUntil(IsHidden, cancellationToken: _hideCTS.Token);
                }

                return;
            }

            _status = UIStatus.Hiding;
            OnHideStart();
            if (!string.IsNullOrEmpty(HideSound))
            {
                //这里原因和处理方式同上面注释
                // AudioModule audioModule = GameManager.Instance.GetModule<AudioModule>();
                // audioModule.PlaySound(HideSound);
            }
            await DoHide();
            gameObject.SetActive(false);
            _status = UIStatus.Hidden;
            OnHideDone();
        }

        protected virtual bool CanHide()
        {
            if (_status == UIStatus.Idle)
            {
                return true;
            }

            if (_status == UIStatus.Hiding || _status == UIStatus.Hidden)
            {
                return false;
            }

            Log.Error($"[UIElement] {name}: Can not hide when status is {_status}.", LogTag.UI);
            return false;
        }

        protected virtual void OnHideStart() { }

        protected virtual async UniTask DoHide()
        {
            string hideAnimName = HideAnimName;
            if (!string.IsNullOrEmpty(hideAnimName) && _uiAnimator != null)
            {
                _hideCTS = new CancellationTokenSource();
                CancellationToken cancelToken = _hideCTS.Token;
                double hideTime = _uiAnimator.Play(hideAnimName);
                await UniTask.Delay(TimeSpan.FromSeconds(hideTime), cancellationToken: cancelToken);
                _hideCTS.Dispose();
                _hideCTS = null;
            }
        }

        protected virtual void OnHideDone() { }

        public async UniTask Close()
        {
            if (_isClosing)
            {
                Log.Error($"[UIElement] {name}: Can not close when closing.", LogTag.UI);
                return;
            }

            if (!CanClose())
            {
                return;
            }

            _isClosing = true;
            await Hide();
            _isClosing = false;
        }

        public void Destroy()
        {
            OnCleanup();
            Destroy(gameObject);
            if (!string.IsNullOrEmpty(AssetPath) && _assetObj != null)
            {
                Resources.UnloadAsset(_assetObj);
            }
            _status = UIStatus.Destroyed;
            OnDestroyed();
        }

        protected virtual bool CanClose()
        {
            if (_status == UIStatus.Idle || _status == UIStatus.Hiding || _status == UIStatus.Hidden)
            {
                return true;
            }

            Log.Error($"[UIElement] {name}: Can not close when status is {_status}.", LogTag.UI);
            return false;
        }

        protected virtual void OnCleanup()
        {
            if (Data != null)
            {
                Game.UI.ReleaseUIData(Data);
            }
        }

        protected virtual void OnDestroyed() { }

        #endregion
    }
}