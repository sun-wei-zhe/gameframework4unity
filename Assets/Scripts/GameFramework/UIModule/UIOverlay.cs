// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 游戏全局唯一背景遮罩
// @Date: 2022-11-23
// ==================================================

using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.UI
{
    public class UIOverlay : MonoBehaviour, IUIOverlay
    {
        #region UI Element

        [SerializeField] private Image _blockImage;

        #endregion

        #region Interface Methods

        public bool IsActive()
        {
            return gameObject.activeSelf;

        }

        public void SetActive(bool active)
        {
            gameObject.SetActive(active);
        }

        public void SetParent(RectTransform parent)
        {
            transform.SetParent(parent, false);
        }

        public void SetSiblingIndex(int index)
        {
            transform.SetSiblingIndex(index);
        }

        public void Show()
        {
            SetActive(true);
        }

        public void Hide()
        {
            SetActive(false);
        }

        #endregion
    }
}