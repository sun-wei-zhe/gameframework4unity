// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: Collections扩展函数
// @Date: 2024-4-15
// ==================================================

using System.Linq;

namespace System.Collections.Generic
{
    /// <summary>
    /// Collections扩展函数
    /// </summary>
    public static class SystemCollectionsGenericExtensions
    {
        public static bool IsNullOrEmpty<T>(this IReadOnlyList<T> @this)
        {
            return @this == null || @this.Count <= 0;
        }

        public static bool IsNullOrEmpty<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> @this)
        {
            return @this == null || @this.Count() <= 0;
        }
        
        public static bool IsNullOrEmpty<T>(this T[] @this)
        {
            return @this == null || @this.Length <= 0;
        }

        /// <summary>
        /// 判断索引是否合法
        /// </summary>
        /// <param name="collection"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        static public bool IsIndexValid<T>(this IReadOnlyCollection<T> collection, int index)
        {
            if (collection == null)
                return false;
            else
                return index >= 0 && index < collection.Count;
        }
    }
}