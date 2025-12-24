// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: UI相关枚举
// @Date: 2022-11-23
// ==================================================

namespace GameFramework.UI
{
    /// <summary>
    /// UI Layer（值大的会显示在值小的上面）
    /// </summary>
    public enum UILayer
    {
        Default,
        Panel,
        Popup,
        SystemMessage,
        Loading,
        Cutscene,
        Overlay,
    }

    public enum UIEnum
    {
        None,

        // Loading
        LoadingToFirstScene,
        LoadingToHomeScene,
        LoadingToBattleScene,

        // Panel
        CollectPanel,
        CollectStagePanel,
        LoginPanel,
        MainPanel,
        StagePanel,
        StageNewPanel,
        StageInfoPanel,
        StageTimeLimitPanel,
        SettingPanel,
        TapAdPanel,
        ChallengePanel,
        TaskPanel,
        MysteryPanel,
        PuzzlePanel,
        ResultPanel,
        PuzzlePausePanel,
        ShopPanel,
        BackpackPanel,
        RankingPanel,
        MoviePlayPanel,

        // Popup
        DevLoginPopup,
        MsgPopup,
        AwardPopup,
        LoginPopup,
        RenamePopup,
        ShopPurchasePopup,
        PrivacyPolicyPopup,
        UserSettingPopup,
        TeachPopup,
        AnnouncementPopup,
        GiftCodePopup,
    }

    public enum UIWidgetEnum
    {
        TopNavBar,
        SideMenu,
    }
}
