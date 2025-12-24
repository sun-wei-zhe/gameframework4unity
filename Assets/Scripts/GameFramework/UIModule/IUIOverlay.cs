// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: UI全屏遮盖接口
// @Date: 2022-11-23
// ==================================================

using UnityEngine;

namespace GameFramework.UI
{
    /// <summary>
    /// UI全屏遮盖接口
    /// </summary>
    public interface IUIOverlay
    {
        #region Methods

        /// <summary>
        /// 是否激活
        /// </summary>
        bool IsActive();

        /// <summary>
        /// 设置激活bool状态
        /// </summary>
        void SetActive(bool active);

        /// <summary>
        /// 设置父节点
        /// </summary>
        void SetParent(RectTransform parent);

        /// <summary>
        /// 设置位置
        /// </summary>
        void SetSiblingIndex(int index);

        /// <summary>
        /// 显示
        /// </summary>
        void Show();

        /// <summary>
        /// 隐藏
        /// </summary>
        void Hide();

        #endregion
    }
}