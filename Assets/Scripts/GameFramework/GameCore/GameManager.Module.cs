// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 游戏总管理器 - 模块部分
// @Date: 2022-11-21
// ==================================================

using GameFramework.Utils;
using System;
using System.Collections.Generic;

namespace GameFramework.GameCore
{
    public partial class GameManager
    {
        #region Private Attributes

        private readonly List<GameModule> _modules = new List<GameModule>();

        #endregion

        #region Public Methods

        /// <summary>
        /// 获取指定类型的模块实例，如果没有则新建。
        /// </summary>
        public T GetModule<T>() where T : GameModule
        {
            Type moduleType = typeof(T);
            if (IsQuitted)
            {
                Log.Error($"[GameManager] Can't get module '{moduleType.FullName}' after quit.");
                return default;
            }

            // 查找返回。
            foreach (GameModule module in _modules)
            {
                if (module.GetType() == moduleType)
                {
                    return module as T;
                }
            }

            // 新建实例。
            T newModule = (T) Activator.CreateInstance(moduleType);
            if (newModule == null)
            {
                Log.Error($"[GameManager] Create module '{moduleType.FullName}' failed.");
                return null;
            }

            int insertIdx = _modules.Count;
            int modulePriority = newModule.Priority;
            for (int i = 0, n = _modules.Count; i < n; i++)
            {
                if (modulePriority > _modules[i].Priority)
                {
                    insertIdx = i;
                }
            }

            _modules.Insert(insertIdx, newModule);
            return newModule;
        }

        /// <summary>
        /// 删除并关闭指定类型的模块实例。
        /// </summary>
        public void RemoveModule<T>() where T : GameModule
        {
            Type moduleType = typeof(T);
            for (int i = 0, n = _modules.Count; i < n; i++)
            {
                GameModule module = _modules[i];
                if (module.GetType() == moduleType)
                {
                    _modules.RemoveAt(i);
                    try
                    {
                        module.Shutdown();
                    }
                    catch (Exception e)
                    {
                        Log.Error($"[GameManager] Module '{GetModuleName(module)}' Shutdown exception.\n{e}");
                    }

                    break;
                }
            }
        }

        #endregion

        #region Private Methods

        private void UpdateModules()
        {
            foreach (GameModule module in _modules)
            {
                try
                {
                    module.OnUpdate();
                }
                catch (Exception e)
                {
                    Log.Error($"[GameManager] Module '{GetModuleName(module)}' OnUpdate exception.\n{e}");
                }

                UpdateUpdatables(module);
            }
        }

        private void PauseModules()
        {
            for (int i = _modules.Count - 1; i >= 0; i--)
            {
                GameModule module = _modules[i];
                try
                {
                    module.OnPause();
                }
                catch (Exception e)
                {
                    Log.Error($"[GameManager] Module '{GetModuleName(module)}' OnPause exception.\n{e}");
                }
            }
        }

        private void ResumeModules()
        {
            foreach (GameModule module in _modules)
            {
                try
                {
                    module.OnResume();
                }
                catch (Exception e)
                {
                    Log.Error($"[GameManager] Module '{GetModuleName(module)}' OnResume exception.\n{e}");
                }
            }
        }

        private void LowMemoryModules()
        {
            foreach (GameModule module in _modules)
            {
                try
                {
                    module.OnLowMemory();
                }
                catch (Exception e)
                {
                    Log.Error($"[GameManager] Module '{GetModuleName(module)}' Shutdown exception.\n{e}");
                }
            }
        }

        private void RestartModules()
        {
            for (int i = _modules.Count - 1; i >= 0; i--)
            {
                GameModule module = _modules[i];
                try
                {
                    module.OnRestart();
                }
                catch (Exception e)
                {
                    Log.Error($"[GameManager] Module '{GetModuleName(module)}' Shutdown exception.\n{e}");
                }
            }
        }

        private void ShutdownModules()
        {
            for (int i = _modules.Count - 1; i >= 0; i--)
            {
                GameModule module = _modules[i];
                try
                {
                    module.Shutdown();
                }
                catch (Exception e)
                {
                    Log.Error($"[GameManager] Module '{GetModuleName(module)}' Shutdown exception.\n{e}");
                }
            }

            _modules.Clear();
        }

        private string GetModuleName(GameModule module)
        {
            string moduleName = module.Name;
            if (string.IsNullOrEmpty(moduleName))
            {
                moduleName = module.GetType().FullName;
            }

            return moduleName;
        }

        #endregion
    }
}