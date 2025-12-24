using GameFramework.Utils;

namespace GameFramework.UI
{
    public partial class UIModule
    {
        public bool InLoading => _loadingUI != UIEnum.None;

        private UIEnum _loadingUI = UIEnum.None;

        public bool TryOpenLoadingView(GameScene toScene)
        {
            var loadingUI = toScene switch
            {
                GameScene.Puzzle => UIEnum.LoadingToBattleScene,
                GameScene.Home => UIEnum.LoadingToHomeScene,
                _ => UIEnum.None,
            };

            if (loadingUI == UIEnum.None)
            {
                Log.Warning($"[UIModule] Invalid loading UI for scene: {toScene}", LogTag.UI);
                return false;
            }

            if (InLoading)
            {
                Log.Error($"[UIModule] Already in loading view: {loadingUI}", LogTag.UI);
                return false;
            }

            if (_loadingUI != UIEnum.None)
            {
                Log.Error($"[UIModule] Cannot open {loadingUI} while {_loadingUI} is already open.", LogTag.UI);
                return false;
            }

            _loadingUI = loadingUI;
            Open(loadingUI);
            return true;
        }

        /// <summary>
        /// Launch -> First 专属加载界面
        /// </summary>
        public void OpenFirstLoadingView()
        {
            if (InLoading)
            {
                Log.Error($"[UIModule] Already in loading view: {_loadingUI}", LogTag.UI);
                return;
            }

            _loadingUI = UIEnum.LoadingToFirstScene;
            Open(_loadingUI);
        }

        public void CloseLoadingView()
        {
            if (!InLoading)
            {
                Log.Warning("[UIModule] No loading view to close.", LogTag.UI);
                return;
            }

            // IMPORTANT:
            // 禁止调换执行顺序
            // 必须先关闭加载界面再清空loadingUI
            // SceneModule会依赖InLoading状态
            Close(_loadingUI);
            _loadingUI = UIEnum.None;
        }
    }
}