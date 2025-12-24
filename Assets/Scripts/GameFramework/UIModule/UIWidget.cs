// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: UI小组件基类
// @Date: 2024-11-20
// ==================================================

using GameFramework.GameCore;
using GameFramework.Utils;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameFramework.UI
{
    public class UIWidget<T> : UIWidget where T : UIData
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

    public class UIWidget : UIElement
    {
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
                            OnClick(objName);
                        }
                    });
                }
                // Toggle
                else if (component is Toggle)
                {
                    (component as Toggle).onValueChanged.AddListener((value) =>
                    {
                        OnToggleValueChanged(objName, value);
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