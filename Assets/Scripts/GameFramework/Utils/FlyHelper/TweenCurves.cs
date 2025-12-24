// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: Curve曲线库
// @Date: 2022-12-01
// ==================================================

using UnityEngine;

namespace GameFramework.Utils
{
    /// <summary>
    /// Curve曲线库
    /// </summary>
    [CreateAssetMenu(fileName = "NewTweenCurve.asset", menuName = "Tween/Curve Asset")]
    public class TweenCurves : ScriptableObject
    {
        #region Curve Item

        [System.Serializable]
        public class CurveItem
        {
            #region SerializeField

            [SerializeField] private string _name;
            [SerializeField] private AnimationCurve _curve;

            #endregion

            #region Public Attributes

            public string Name
            {
                get { return _name; }
            }

            public AnimationCurve Curve
            {
                get { return _curve; }
            }

            #endregion
        }

        #endregion

        #region Public Attributes

        [SerializeField] private CurveItem[] _items;

        #endregion

        #region Public Methods

        /// <summary>
        /// 根据曲线的名字获取曲线
        /// </summary>
        public AnimationCurve GetCurve(string curveNameValue)
        {
            if (string.IsNullOrEmpty(curveNameValue))
            {
                return null;
            }

            if (_items == null || _items.Length == 0)
            {
                return null;
            }

            foreach (CurveItem item in _items)
            {
                if (item.Name == curveNameValue)
                {
                    return item.Curve;
                }
            }

            return null;
        }

        #endregion
    }
}