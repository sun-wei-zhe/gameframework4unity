// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: WangXianzhi
// @Maintainer: WangXianzhi
// @Description: 扩展方法来为 List<T> 添加随机排序的功能
// @Date: 2025-8-06
// ==================================================

using System.Collections.Generic;

namespace GameFramework.Utils
{
    public static class ListExtensions
    {
        private static System.Random _rng = new System.Random();

        public static void Shuffle<T>(this IList<T> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = _rng.Next(n + 1);
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }
    }
}
