// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 游戏模块对象
// @Date: 2022-11-21
// ==================================================

namespace GameFramework.GameCore
{
    /// <summary>
    /// 游戏模块抽象基对象。
    /// </summary>
    public class GameModule
    {
        #region Public Attributes

        /// <summary>
        /// 模块名称。
        /// </summary>
        public string Name => GetType().Name;

        /// <summary>
        /// 模块优先级，默认值 0 。
        /// 注意：优先级较高的模块会优先轮询，但关闭操作会后进行。优先级相同的按添加顺序。
        /// </summary>
        public virtual int Priority => 0;

        #endregion

        #region Public Methods

        /// <summary>
        /// 为模块添加一个可更新对象，执行优先级为模块优先级 + 添加顺序。
        /// </summary>
        /// <param name="updatable">可更新对象。</param>
        public void AddUpdatable(IUpdatable updatable)
        {
            GameManager.Instance.AddUpdatable(this, updatable);
        }

        /// <summary>
        /// 为模块删除一个可更新对象。
        /// </summary>
        /// <param name="updatable">可更新对象。</param>
        public void RemoveUpdatable(IUpdatable updatable)
        {
            GameManager.Instance.RemoveUpdatable(this, updatable);
        }

        /// <summary>
        /// 当游戏帧更新。
        /// </summary>
        public virtual void OnUpdate() { }

        /// <summary>
        /// 当游戏切到后台。
        /// </summary>
        public virtual void OnPause() { }

        /// <summary>
        /// 当游戏返回前台。
        /// </summary>
        public virtual void OnResume() { }

        /// <summary>
        /// 当游戏低内存。
        /// </summary>
        public virtual void OnLowMemory() { }

        /// <summary>
        /// 当游戏重启。
        /// </summary>
        public virtual void OnRestart() { }

        /// <summary>
        /// 关闭模块，在移除模块和游戏退出时调用。
        /// </summary>
        public virtual void Shutdown() { }

        #endregion
    }
}