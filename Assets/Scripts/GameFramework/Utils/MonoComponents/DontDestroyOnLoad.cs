// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 切场景时对象不可销毁组件
// @Date: 2022-11-29
// ==================================================

using UnityEngine;

namespace GameFramework.Utils
{
    /// <summary>
    /// 对象不可销毁组件
    /// </summary>      
    public class DontDestroyOnLoad : MonoBehaviour
    {
        #region Unity Methods

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        #endregion
    }
}