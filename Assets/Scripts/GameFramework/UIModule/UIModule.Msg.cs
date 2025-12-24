using Gameplay.Common;
using System;
using UnityEngine;

namespace GameFramework.UI
{
    public partial class UIModule
    {
        public void OpenMsgPopup(
            string msg,
            string title = "",
            MsgPopupStyle style = MsgPopupStyle.YES,
            Action onConfirm = null,
            Action onCancel = null)
        {
            var msgData = UIData.Create<MsgPopupData>();
            msgData.Title = title;
            msgData.Content = msg;
            msgData.Style = style;
            msgData.OnConfirm = onConfirm;
            msgData.OnCancel = onCancel;
            Open(UIEnum.MsgPopup, msgData);
        }

        public void ShowTips(string msg)
        {
            OpenFadeOutMessage(msg, Color.white);
        }

        private void OpenFadeOutMessage(string content, Color color)
        {
            var parent = GameObject.Find("UI/Root"); // 父节点位置
            var prefab = Resources.Load<GameObject>("Prefabs/UI/FadeOutMessage");
            if (parent == null || prefab == null)
            {
                return;
            }

            var child = GameObject.Instantiate(prefab, parent.transform);
            var fadeOutMsg = child.GetComponent<FadeOutMessage>();
            fadeOutMsg.Init(content, color);
        }
    }
}