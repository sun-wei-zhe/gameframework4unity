// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 通用消息弹窗
// @Date: 2024-8-23
// ==================================================

using System;
using GameFramework.GameCore;
using GameFramework.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Common
{
    public enum MsgPopupStyle
    {
        YES = 1,        // 只显示确认按钮
        YES_NO = 2,     // 显示确认和取消按钮
        YES_NO_OPT = 3  // 显示确认、取消和选项开关按钮
    }

    public class MsgPopupData : UIData
    {
        public MsgPopupStyle Style;
        public string Title;
        public string Content;
        public string ToggleContent;
        public Action OnConfirm;
        public Action OnCancel;
    }

    /// <summary>
    /// 通用消息弹窗
    /// </summary>
    public class MsgPopup : UIPanel<MsgPopupData>
    {
        [SerializeField] TMP_Text _txtTitle;
        [SerializeField] TMP_Text _txtContent;
        [SerializeField] Button _btnConfirm;
        [SerializeField] Button _btnCancel;
        [SerializeField] Toggle _optionToggle;
        [SerializeField] TMP_Text _togTip;

        public override UILayer Layer => UILayer.Popup;

        MsgPopupData _msgData;

        protected override void OnShowDone()
        {
            _msgData = Data as MsgPopupData;
            if (_msgData == null)
            {
                return;
            }
            _txtTitle.text = _msgData.Title;
            _txtContent.text = _msgData.Content;
            _togTip.text = _msgData.ToggleContent;

            UpdateUIByStyle(_msgData.Style);
        }

        void UpdateUIByStyle(MsgPopupStyle style)
        {
            _btnConfirm.gameObject.SetActiveOptimize(true);
            _btnCancel.gameObject.SetActiveOptimize(style >= MsgPopupStyle.YES_NO);
            _optionToggle.gameObject.SetActiveOptimize(style == MsgPopupStyle.YES_NO_OPT);
        }

        protected override void OnClick(string btnName)
        {
            switch (btnName)
            {
                case "Btn_Confirm":
                    Game.UI.Close(UIEnum.MsgPopup);
                    _msgData.OnConfirm?.Invoke();
                    break;

                case "Btn_Cancel":
                    Game.UI.Close(UIEnum.MsgPopup);
                    _msgData.OnCancel?.Invoke();
                    break;
            }
        }
    }
}