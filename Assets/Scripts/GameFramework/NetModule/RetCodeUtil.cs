using GameFramework.GameCore;
using GameFramework.Utils;

namespace Gameplay.Common
{
    /// <summary>
    /// 错误码类型
    /// </summary>
    public enum RetCodeType
    {
        ConfirmPopup, //带确认的弹窗
        FadeOut, //淡出的弹窗
        System, //系统级，需要退出
    }

    public static class RetCodeUtil
    {
        private const int DefaultRetCode = 2; //默认的错误码，在找不到其他错误码配置时读取

        public static void HandleRetCode(int retCode)
        {
            var retConfig = Game.Config.Get<ErrorConfig>(retCode);
            if (retConfig == null)
            {
                Log.Debug($"ret code[{retCode}] not found in config", LogColor.Red, LogTag.Net);
                retConfig = Game.Config.Get<ErrorConfig>(DefaultRetCode);
            }
            if (retConfig == null)
            {
                Log.Error($"default ret code[{DefaultRetCode}] not found in config", LogTag.Net);
                return;
            }

            switch ((RetCodeType)retConfig.Type)
            {
                case RetCodeType.FadeOut:
                    Game.UI.ShowTips(retConfig.Value);
                    break;
                case RetCodeType.ConfirmPopup:
                    Game.UI.OpenMsgPopup(retConfig.Value);
                    break;
                case RetCodeType.System:
                    Game.UI.OpenMsgPopup(retConfig.Value, "", MsgPopupStyle.YES, () =>
                    {
#if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying = false;
                        // SceneManager.LoadScene(GameLauncher.FIRST_SCENE_NAME);
#else
                        // Application.Quit();
#endif
                    });
                    break;
            }
        }
    }
}