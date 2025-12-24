// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 通用转场加载试图
// @Date: 2022-12-06
// ==================================================

using Cysharp.Threading.Tasks;
using GameFramework.GameCore;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.Loading
{
    public class CommonLoadingView : LoadingViewBase
    {
        [SerializeField] Image _imgBg;
        [SerializeField] TMP_Text _txtTips;

        private const float FADE_TIME = 1.5f;

        #region Public Methods

        public override async UniTask BeforeLoading()
        {
            _imgBg.color = Color.white;
        }

        public override void Loading()
        {
            _imgBg.color = Color.white;
        }

        public override async UniTask AfterLoading()
        {
            //bgImg.CrossFadeAlpha(0f, FADE_TIME, false);
            //await UniTask.Delay(TimeSpan.FromSeconds(FADE_TIME));
            //bgImg.gameObject.SetActive(false);
        }

        #endregion
    }
}