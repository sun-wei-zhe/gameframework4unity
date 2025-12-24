// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: WangXianzhi
// @Maintainer: WangXianzhi
// @Description: 一些逻辑用到的枚举定义
// @Date: 2024-4-24
// ==================================================

/// <summary>
/// 稀有度
/// </summary>
public enum Rarity
{
    None = 0,
    Common = 1,
    Rare = 2,
    Epic = 3,
    Legendary = 4,
    Gold = 5,
    Red = 6
}

/// <summary>
/// 稀有度颜色
/// </summary>
public enum RarityColor
{
    White = 0x383131, // 灰色 ,0x383131
    Green = 0x002727, //绿色,0x002727
    Blue = 0x081249, // 蓝色,0x081249
    Purple = 0x200445, // 紫色,0x200445
    Yellow = 0x905c07, //橙色,0x905c07
    Red = 0x3d0b08// 红色,0x3d0b08
}

/// <summary>
/// 商店类型
/// </summary>
public enum ShopType
{
    Chest = 101,
    Props = 102,
    Point = 103,
}

/// <summary>
/// 货币类型
/// </summary>
public enum CurrencyType
{
    Coin = 1001,
    Gem = 1002,
    Bitcoin = 1003,
    Token1 = 1004,
    Stamina = 1005,
}

/// <summary>
/// 关卡类型,世界观使用
/// </summary>
public enum StageType
{
    Main = 1,  //主线
    Side = 2,  //支线
    Resource,  //资源关卡
    Challenge,
    Other
}

/// <summary>
/// 错误码类型
/// </summary>
public enum RetCodeType
{
    ConfirmPopup, // 带确认的弹窗
    FadeOut,      // 淡出的弹窗
    System,       // 系统级，需要退出
}