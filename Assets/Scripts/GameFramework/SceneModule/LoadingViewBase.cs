using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GameFramework.Loading
{
    public abstract class LoadingViewBase : MonoBehaviour
    {
        public abstract UniTask BeforeLoading();
        public abstract void Loading();
        public abstract UniTask AfterLoading();
    }
}