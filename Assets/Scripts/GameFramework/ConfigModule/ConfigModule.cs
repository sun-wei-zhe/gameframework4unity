// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 配置表模块
// @Date: 2023-9-18
// ==================================================

using System;
using System.Collections.Generic;
using System.Reflection;
using GameFramework.GameCore;
using GameFramework.Utils;
using UnityEngine;

namespace GameFramework.Config
{
    /// <summary>
    /// 配置表模块
    /// </summary>
    public class ConfigModule : GameModule
    {
        #region Public Attributes
       
        public Dictionary<Type, object> TypeConfigCategarys { get; } = new Dictionary<Type, object>();

        #endregion

        #region Public Methods

        public void Init()
        {
            if (Game.Asset == null)
            {
                Log.Error("[Config] AssetModule 未初始化，无法加载配置表。");
                return;
            }

            TypeConfigCategarys.Clear();

            var assembly = Assembly.GetAssembly(typeof(GameModule));
            if (assembly == null)
            {
                Log.Error("[Config] 未能获取游戏程序集。");
                return;
            }

            foreach (Type type in assembly.GetTypes())
            {
                if (!typeof(Category).IsAssignableFrom(type) || type.IsAbstract)
                {
                    continue;
                }

                if (type.GetCustomAttribute<ConfigAttribute>() == null)
                {
                    continue;
                }

                if (Activator.CreateInstance(type) is not Category configCategory)
                {
                    Log.Warning($"[Config] 无法实例化 {type.Name}");
                    continue;
                }

                Type configType = configCategory.ConfigType;
                string assetPath = GetConfigAssetPath(configType);
                TextAsset textAsset = Game.Asset.Load<TextAsset>(assetPath);
                if (textAsset == null)
                {
                    Log.Warning($"[Config] 未找到配置文件: {assetPath}");
                    continue;
                }

                configCategory.ConfigText = textAsset.text;
                configCategory.BeginInit();
                TypeConfigCategarys[configType] = configCategory;
            }
        }

        public T Get<T>(int key) where T : class, IConfig
        {
            return GetConfigByOneKey<T>(key);
        }

        public T Get<T>(int key1, int key2) where T : class, IConfig
        {
            return GetConfigByTwoKey<T>(key1, key2);
        }

        public T Get<T>(int key1, int key2, int key3) where T : class, IConfig
        {
            return GetConfigByThreeKey<T>(key1, key2, key3);
        }

        public IReadOnlyDictionary<int, T> GetAll<T>() where T : class, IConfig
        {
            var category = TypeConfigCategarys[typeof(T)] as Category<T>;
            return category.GetAll();
        }

        public IReadOnlyList<T> GetAllList<T>() where T : class, IConfig
        {
            var category = TypeConfigCategarys[typeof(T)] as Category<T>;
            return category.GetList();
        }

        public T GetGlobal<T>(string key)
        {
            return GetKVConfig<GlobalConfig, T>(key);
        }

        #endregion

        #region Private Methods

        private T GetConfigByOneKey<T>(int key) where T : class, IConfig
        {
            var category = TypeConfigCategarys[typeof(T)] as Category<T>;
            return category.Get(key);
        }

        private T GetConfigByTwoKey<T>(int key1, int key2) where T : class, IConfig
        {
            var category = TypeConfigCategarys[typeof(T)] as Category<T>;
            return category.Get(key1);
        }

        private T GetConfigByThreeKey<T>(int key1, int key2, int key3) where T : class, IConfig
        {
            var category = TypeConfigCategarys[typeof(T)] as Category<T>;
            return category.Get(key1);
        }

        private V GetKVConfig<T, V>(string key) where T : class, IKVConfig
        {
            var category = TypeConfigCategarys[typeof(T)] as KVCategory<T>;
            return category.Get<V>(key);
        }

        private static string GetConfigAssetPath(Type configType)
        {
            const string suffix = "Config";
            string configName = configType.Name;
            if (configName.EndsWith(suffix, StringComparison.Ordinal))
            {
                configName = configName[..^suffix.Length];
            }

            string tableName = $"{configName}Table.json";
            return $"Configs/{tableName}";
        }

        #endregion
    }
}