// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 游戏全局静态，可以在这里声明所有module的实例
// @Date: 2022-11-21
// ==================================================

using GameFramework.Asset;
using GameFramework.Audio;
using GameFramework.Config;
using GameFramework.Data;
using GameFramework.Event;
using GameFramework.GameCamera;
using GameFramework.Net;
using GameFramework.Save;
using GameFramework.UI;
using GameFramework.Video;

namespace GameFramework.GameCore
{
    public static partial class Game
    {
        #region Public Attributes

        public static CameraModule Camera;
        public static EventModule Event;
        public static GestureModule Gesture;
        public static AssetModule Asset;
        public static AudioModule Audio;
        public static UIModule UI;
        public static VideoModule Video;
        public static ConfigModule Config;
        public static SceneModule Scene;
        public static NetModule Net;
        public static DataModule Data;
        public static SaveModule Save;

        #endregion

        #region Public Methods

        public static void Quit()
        {
            GameManager.Instance.Quit();
        }

        #endregion
    }
}