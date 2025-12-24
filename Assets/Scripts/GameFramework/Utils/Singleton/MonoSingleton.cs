// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: MonoBehaviour单例类
// @Date: 2024-6-13
// ==================================================

using UnityEngine;

namespace GameFramework.Utils
{
    /// <summary>
    /// Mono单例类
    /// </summary>
    public class MonoSingleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T _instance;
        private static readonly object _lock = new object();
        private static bool _isQuitted = false;

        public static T Instance
        {
            get
            {
                if (_isQuitted)
                {
                    Log.Error("Try to access a quitting singleton instance");
                    return null;
                }
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = FindObjectOfType<T>();
                            if (_instance == null)
                            {
                                Log.Error($"通过FindObjectOfType获取MonoSingleton<{typeof(T).Name}>失败, 准备重新New一个新的");
                                var go = new GameObject(typeof(T).Name);
                                _instance = go.AddComponent<T>();
                            }
                        }
                    }
                }
                return _instance;
            }
        }

        private void OnDestroy()
        {
            _instance = null;
        }

        private void OnApplicationQuit()
        {
            _instance = null;
            _isQuitted = true;
        }
    }
}