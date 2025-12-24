// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 启动器抽象基类，负责启动流程
// @Date: 2022-11-21
// ==================================================

using UnityEngine;

namespace GameFramework.GameCore
{
    /// <summary>
    /// 启动器抽象基类，负责启动流程。
    /// </summary>
    public abstract class Launcher : MonoBehaviour
    {
        #region Public Attributes

        public bool IsDone { get; protected set; }

        #endregion

        #region Abstract Methods

        public abstract void Launch();
        public abstract void Cancel();

        #endregion
    }
}