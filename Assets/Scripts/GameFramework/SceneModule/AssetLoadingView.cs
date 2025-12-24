using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.Loading
{
    public class AssetLoadingView : LoadingViewBase
    {
        [SerializeField] Image _imgBg;
        [SerializeField] TMP_Text _txtTips;

        public override async UniTask BeforeLoading()
        {
            await UniTask.CompletedTask;
        }

        public override void Loading()
        {
        }

        public override async UniTask AfterLoading()
        {
            await UniTask.CompletedTask;
        }
    }
}