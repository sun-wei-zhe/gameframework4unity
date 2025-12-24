// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: UI面板基类
// @Date: 2022-11-23
// ==================================================

using GameFramework.GameCore;
using GameFramework.Utils;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameFramework.UI
{
    public abstract class UIPanel<T> : UIPanel where T : UIData
    {
        public new T Data
        {
            get
            {
                if (_data is T tData)
                {
                    return tData;
                }
                return null;
            }
        }
    }

    [DisallowMultipleComponent]
    public abstract class UIPanel : UIElement
    {
        public abstract UILayer Layer { get; }

        #region Public & Override Methods

        public Transform GetChild(string path)
        {
            return transform?.Find(path);
        }

        public T GetChildComponent<T>(string path)
        {
            var child = transform.Find(path);
            Log.Assert(child != null, $"{gameObject.name}: Cant find path of {path}");
            return child.GetComponent<T>();
        }

        protected override void OnPrepared()
        {
            RegisterChildrenComponentsHandler<Button>();
            RegisterChildrenComponentsHandler<ExButton>();
            RegisterChildrenComponentsHandler<Toggle>();
        }

        protected override void OnDestroyed()
        {
            UnregisterChildrenComponentsHandler<Button>();
            UnregisterChildrenComponentsHandler<ExButton>();
            UnregisterChildrenComponentsHandler<Toggle>();
        }

        protected virtual void OnClick(string btnName) { }

        protected virtual bool ShouldPlayDefaultAudio(string btnName)
        {
            return true;
        }

        protected virtual void OnToggleValueChanged(string toggleName, bool value) { }

        #endregion

        #region Private Methods

        /// <summary>
        /// 注册子对象对应组件的处理函数
        /// 注意：目前只支持Button（其他组件考虑到适用面暂不支持）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        private void RegisterChildrenComponentsHandler<T>() where T : UIBehaviour
        {
            T[] components = this.GetComponentsInChildren<T>(true);
            for (int i = 0; i < components.Length; ++i)
            {
                string objName = components[i].gameObject.name;
                var component = components[i];
                // Button
                if (component is Button)
                {
                    (component as Button).onClick.AddListener(() =>
                    {
                        if (IsIdle())
                        {
                            if (ShouldPlayDefaultAudio(objName))
                            {
                                Game.Audio.PlayAudio(2026);
                            }
                            OnClick(objName);
                        }
                    });
                }
                else if (component is ExButton)
                {
                    (component as ExButton).onClick.AddListener(() =>
                    {
                        if (IsIdle())
                        {
                            if (ShouldPlayDefaultAudio(objName))
                            {
                                Game.Audio.PlayAudio(2026);
                            }
                            OnClick(objName);
                        }
                    });
                }
                // Toggle
                else if (component is Toggle toggle)
                {
                    bool isMToggle = component is MToggle;
                    toggle.onValueChanged.AddListener((value) =>
                    {
                        OnToggleValueChanged(objName, value);
                        if (!isMToggle)
                        {
                            Game.Audio?.PlayAudio(2026);
                        }
                    });
                }
            }
        }

        private void UnregisterChildrenComponentsHandler<T>() where T : UIBehaviour
        {
            T[] components = this.GetComponentsInChildren<T>(true);
            for (int i = 0; i < components.Length; ++i)
            {
                string objName = components[i].gameObject.name;
                var component = components[i];
                // Button
                if (component is Button)
                {
                    (component as Button).onClick.RemoveAllListeners();
                }
                else if (component is ExButton)
                {
                    (component as ExButton).onClick.RemoveAllListeners();
                }
                // Toggle
                else if (component is Toggle)
                {
                    (component as Toggle).onValueChanged.RemoveAllListeners();
                }
            }
        }

        #endregion
    }
}
