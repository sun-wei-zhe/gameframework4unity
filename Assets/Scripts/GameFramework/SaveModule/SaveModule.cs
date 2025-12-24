// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 存档模块, 负责保存一些本地数据
// @Date: 2024-3-10
// ==================================================

using GameFramework.GameCore;
using GameFramework.Utils;
using System.Net.Security;
using UnityEngine;

namespace GameFramework.Save
{
    /// <summary>
    /// 存档模块, 负责保存一些本地数据
    /// </summary>
    public class SaveModule : GameModule
    {
        private EncryptionPolicy _encryptor;

        public void Init()
        {
            // 初始化加密器
        }

        #region Set

        public void SetInt(SaveKey key, int value, bool withUser = true)
        {
            var userKey = ConvertKey2UserKey(key.ToString(), withUser);
            PlayerPrefs.SetInt(userKey, value);
        }

        public void SetFloat(SaveKey key, float value, bool withUser = true)
        {
            var userKey = ConvertKey2UserKey(key.ToString(), withUser);
            PlayerPrefs.SetFloat(userKey, value);
        }

        public void SetBool(SaveKey key, bool value, bool withUser = true)
        {
            var userKey = ConvertKey2UserKey(key.ToString(), withUser);
            PlayerPrefs.SetInt(userKey, value ? 1 : 0);
        }

        public void SetString(SaveKey key, string value, bool withUser = true)
        {
            var userKey = ConvertKey2UserKey(key.ToString(), withUser);
            PlayerPrefs.SetString(userKey, value);
        }

        public void Set<T>(SaveKey key, T value, bool withUser = true)
        {
            var userKey = ConvertKey2UserKey(key.ToString(), withUser);
            var json = JsonHelper.ToJson(value);
            PlayerPrefs.SetString(userKey, json);
        }

        #endregion

        #region Get

        public int GetInt(SaveKey key, int defaultVal = 0, bool withUser = true)
        {
            var userKey = ConvertKey2UserKey(key.ToString(), withUser);
            if (!PlayerPrefs.HasKey(userKey))
            {
                Log.Warning($"[save] key:{key} not found, userKey:{userKey}");
                return defaultVal;
            }
            return PlayerPrefs.GetInt(userKey);
        }

        public float GetFloat(SaveKey key, float defaultVal = 0, bool withUser = true)
        {
            var userKey = ConvertKey2UserKey(key.ToString(), withUser);
            if (!PlayerPrefs.HasKey(userKey))
            {
                Log.Warning($"[save] key:{key} not found, userKey:{userKey}");
                return defaultVal;
            }
            return PlayerPrefs.GetFloat(userKey);
        }

        public bool GetBool(SaveKey key, bool defaultVal = false, bool withUser = true)
        {
            var userKey = ConvertKey2UserKey(key.ToString(), withUser);
            if (!PlayerPrefs.HasKey(userKey))
            {
                Log.Warning($"[save] key:{key} not found, userKey:{userKey}");
                return defaultVal;
            }
            return PlayerPrefs.GetInt(userKey) == 1;
        }

        public string GetString(SaveKey key, string defaultVal = "", bool withUser = true)
        {
            var userKey = ConvertKey2UserKey(key.ToString(), withUser);
            if (!PlayerPrefs.HasKey(userKey))
            {
                Log.Warning($"[save] key:{key} not found, userKey:{userKey}");
                return defaultVal;
            }
            return PlayerPrefs.GetString(userKey);
        }

        public T Get<T>(string key, bool withUser = true)
        {
            var userKey = ConvertKey2UserKey(key, withUser);
            if (!PlayerPrefs.HasKey(userKey))
            {
                Log.Warning($"[save] key:{key} not found, userKey:{userKey}");
                return default;
            }
            var json = PlayerPrefs.GetString(key);
            return JsonHelper.FromJson<T>(json);
        }

        #endregion

        public bool HasKey(SaveKey key, bool withUser = true)
        {
            var userKey = ConvertKey2UserKey(key.ToString(), withUser);
            return PlayerPrefs.HasKey(userKey);
        }

        public void RemoveKey(SaveKey key, bool withUser = true)
        {
            var userKey = ConvertKey2UserKey(key.ToString(), withUser);
            if (!PlayerPrefs.HasKey(userKey))
            {
                return;
            }
            PlayerPrefs.DeleteKey(userKey);
        }

        /// <summary>
        /// 将key转换为带用户标识的key
        /// </summary>
        /// <param name="key"></param>
        /// <param name="withUser">是否和user相关</param>
        /// <returns></returns>
        private string ConvertKey2UserKey(string key, bool withUser)
        {
            if (!withUser)
            {
                return key;
            }

            //var userModel = Game.Data.GetModel<UserModel>();
            //if (userModel == null)
            //{
            //    Log.Error("[save] userModel is null");
            //    return key;
            //}

            var userId = "";//userModel.GetUserID();
            return $"{userId}_{key}";
        }

        private T EncryptValue<T>(T value)
        {
            return value;
        }

        private void DecryptValue()
        {
            //AesDecrypt();
        }
    }
}