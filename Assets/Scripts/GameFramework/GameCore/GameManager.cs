// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 游戏总管理器，管理各个模块，控制游戏生命周期。
// @Date: 2022-11-21
// ==================================================

using DG.Tweening;
using GameFramework.Utils;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.GameCore
{
    /// <summary>
    /// 游戏总管理器，管理各个模块，控制游戏生命周期。
    /// </summary>
    public partial class GameManager : MonoBehaviour
    {
        #region Public Attributes

        public static GameManager Instance { get; private set; }

        /// <summary>
        /// 设计分辨率宽。
        /// </summary>
        public int DesignWidth => _designResolution.x;

        /// <summary>
        /// 设计分辨率高。
        /// </summary>
        public int DesignHeight => _designResolution.y;

        /// <summary>
        /// 游戏是否已获得焦点。
        /// </summary>
        public bool IsFocused { get; private set; }

        /// <summary>
        /// 游戏是否已暂停。
        /// </summary>
        public bool IsPaused { get; private set; }

        /// <summary>
        /// 游戏正在退出中。
        /// </summary>
        public bool IsQuitting { get; private set; }

        /// <summary>
        /// 游戏是否已退出。
        /// </summary>
        public bool IsQuitted { get; private set; }
        
        /// <summary>
        /// 用来判断框架是否加载完成，暂时这么处理，之后再改
        /// </summary>
        public bool IsDone { get; private set; }

        public float TimeScale
        {
            get => _timeScale;
            set {
                _timeScale = value;
                DOTween.timeScale = value;
                var playingTweens = DOTween.PlayingTweens();
                if (!playingTweens.IsNullOrEmpty())
                {
                    playingTweens.ForEach(tween => tween.timeScale = value);
                }
                Game.Event?.Publish(Event.EventEnum.OnTimeScaleChanged, value);
            }
        }

        #endregion

        #region Private Attributes

        [SerializeField] Vector2Int _designResolution = new Vector2Int(1920, 1080);

        [SerializeField] Launcher _launcher;

        private Dictionary<string, List<IUpdatable>> _updatables;

        private Dictionary<IUpdatable, string> _readyRemoveUpdatables;

        private float _timeScale = 1.0f;
        private bool _previousRunInBackground;

        #endregion

        #region Unity Methods

        private void Awake()
        {
            Log.Debug("[GameManager] Awake.");
            _updatables = new Dictionary<string, List<IUpdatable>>(8);
            _readyRemoveUpdatables = new Dictionary<IUpdatable, string>(8);
            Instance = this;
            Application.lowMemory += OnLowMemory;
        }

        private void Start()
        {
            Log.Debug("[GameManager] Start.");
            if (_launcher != null)
            {
                _launcher.Launch();
            }
            else
            {
                Log.Error("[GameManager] Launcher can't be null.");
            }
        }

        private void Update()
        {
            if (_launcher != null && _launcher.IsDone)
            {
                _launcher = null;
                IsDone = true;
            }

            UpdateUpdatables(null);
            UpdateModules();
        }

        private void OnDestroy()
        {
            Log.Debug("[GameManager] OnDestroy. Start quitting all modules");
            TryQuit();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            Log.Debug($"[GameManager] OnApplicationFocus: hasFocus = {hasFocus}.");
            IsFocused = hasFocus;
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            Log.Debug($"[GameManager] OnApplicationPause: pauseStatus = {pauseStatus}.");
            if (pauseStatus)
            {
                IsPaused = true;
                PauseModules();
                _previousRunInBackground = Application.runInBackground;
                Application.runInBackground = false;
            }
            else
            {
                Application.runInBackground = _previousRunInBackground;
                IsPaused = false;
                ResumeModules();
            }
        }

        /// <summary>
        /// 比Application.quitting更早调用
        /// </summary>
        private void OnApplicationQuit()
        {
            Log.Debug("[GameManager] OnApplicationQuit. Start quitting all modules");
            IsQuitting = true;
            Application.lowMemory -= OnLowMemory;
            TryQuit();
            Log.Enable = false;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// 为指定模块添加一个可更新对象，执行优先级为模块优先级 + 添加顺序。
        /// 注意：如果 module 传 null 则表示主模块，执行优先级最高。
        /// </summary>
        /// <param name="module">模块对象 或 null（主模块）。</param>
        /// <param name="updatable">可更新对象。</param>
        public void AddUpdatable(GameModule module, IUpdatable updatable)
        {
            if (updatable == null)
            {
                return;
            }

            string moduleName = module != null ? GetModuleName(module) : string.Empty;
            if (!_updatables.TryGetValue(moduleName, out List<IUpdatable> moduleUpdatables))
            {
                moduleUpdatables = new List<IUpdatable>(8);
                _updatables.Add(moduleName, moduleUpdatables);
            }

            if (!moduleUpdatables.Contains(updatable))
            {
                moduleUpdatables.Add(updatable);
            }
        }

        /// <summary>
        /// 为指定模块删除一个可更新对象。
        /// 注意：如果 module 传 null 则表示主模块。
        /// </summary>
        /// <param name="module">模块对象 或 null（主模块）。</param>
        /// <param name="updatable">可更新对象。</param>
        public void RemoveUpdatable(GameModule module, IUpdatable updatable)
        {
            if (updatable == null)
            {
                return;
            }

            string moduleName = module != null ? GetModuleName(module) : string.Empty;
            if (!_readyRemoveUpdatables.ContainsKey(updatable))
            {
                _readyRemoveUpdatables.Add(updatable, moduleName);
            }
        }

        /// <summary>
        /// 重启游戏。
        /// </summary>
        public void Restart()
        {
            Log.Debug("[GameManager] Restart.");
            RestartModules();
        }

        /// <summary>
        /// 退出游戏。
        /// </summary>
        public void Quit()
        {
            Log.Debug("[GameManager] Quit.");
            if (TryQuit())
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.ExitPlaymode();
#else
                Application.Quit();
#endif
            }
        }

        #endregion

        #region Private Methods

        private void UpdateUpdatables(GameModule module)
        {
            string moduleName = module != null ? GetModuleName(module) : string.Empty;
            if (!_updatables.TryGetValue(moduleName, out List<IUpdatable> moduleUpdatables))
            {
                return;
            }

            foreach (IUpdatable updatable in moduleUpdatables)
            {
                if (updatable == null)
                {
                    RemoveUpdatable(module, updatable);
                    continue;
                }

                if (!_readyRemoveUpdatables.ContainsKey(updatable))
                {
                    try
                    {
                        updatable.OnUpdate();
                    }
                    catch (Exception e)
                    {
                        Log.Error($"[GameManager] Updatable '{GetModuleName(module)}/{updatable.GetType().FullName}' OnUpdate exception.\n{e}");
                    }
                }
            }

            foreach (var kv in _readyRemoveUpdatables)
            {
                _updatables[kv.Value].Remove(kv.Key);
            }

            _readyRemoveUpdatables.Clear();
        }

        /// <summary>
        /// 尝试退出。
        /// 注意：如果已退出直接返回 false, 否则执行退出操作并返回 true
        /// </summary>
        private bool TryQuit()
        {
            if (IsQuitted)
            {
                return false;
            }

            IsQuitted = true;
            if (_launcher != null)
            {
                _launcher.Cancel();
                _launcher = null;
            }

            ShutdownModules();
            return true;
        }

        private void OnLowMemory()
        {
            Log.Debug("[GameManager] OnLowMemory.");
            LowMemoryModules();
        }

        #endregion
    }
}