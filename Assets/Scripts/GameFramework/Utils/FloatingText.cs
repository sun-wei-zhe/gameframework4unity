// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 飘字管理器
// @Date: 2024-5-6
// ==================================================

using DG.Tweening;
using GameFramework.GameCore;
using GameFramework.Utils;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Color = UnityEngine.Color;

public enum FloatingType
{
    MsgTips,
    DamageNum,
}

// 文字样式参数结构体
public struct FloatingTextStyle
{
    public string Content;        // 显示内容
    public Color TextColor;       // 文字颜色
    public int FontSize;         // 字体大小
    public float Duration;       // 持续时间
    public float OffsetY;        // Y轴偏移

    public FloatingTextStyle(string content, Color color = default, int fontSize = 35, float duration = 0.5f, float offsetY = 1.5f)
    {
        Content = content;
        TextColor = color == default ? Color.white : color;
        FontSize = fontSize;
        Duration = duration;
        OffsetY = offsetY;
    }
}


/// <summary>
/// 飘字管理器
/// </summary>
public class FloatingText
{
    public static FloatingText Instance { get; } = new FloatingText();

    private readonly Dictionary<FloatingType, HashSet<GameObject>> _pools = new Dictionary<FloatingType, HashSet<GameObject>>();
    private readonly Dictionary<FloatingType, GameObject> _prefabCache = new Dictionary<FloatingType, GameObject>();
    private readonly Dictionary<FloatingType, string> floatingTextAssetPathDic = new Dictionary<FloatingType, string>
    {
        [FloatingType.MsgTips] = "Prefabs/MsgTips",
        [FloatingType.DamageNum] = "Prefabs/Battle/DamageText",
    };
    private float CritFontScale = 1.5f;

    public void ShowMsgTips(string content)
    {

    }

    public void Show(Vector3 pos, FloatingTextStyle style)
    {
        GameObject floatingTextObj = SpawnFloatingText(FloatingType.DamageNum);
        if (floatingTextObj == null)
        {
            Log.Error("[FloatingText] Show floatingTextObj is null");
            return;
        }

        var floatingText = floatingTextObj.GetComponent<Text>();
        var CanvasTrm = GameObject.Find("Canvas").transform;
        floatingText.transform.SetParent(CanvasTrm);
        floatingText.transform.position = pos + new Vector3(0, style.OffsetY, 0);
        floatingText.transform.localScale = Vector3.one;
        floatingText.transform.localEulerAngles = Vector3.zero;

        // 应用样式
        floatingText.text = style.Content;
        Color color = style.TextColor;
        color.a = 0;
        floatingText.color = color;
        floatingText.fontSize = style.FontSize;

        // 动画效果
        Sequence sequence = DOTween.Sequence();
        var rt = floatingText.rectTransform;
        Tweener move1 = rt.DOLocalMoveY(rt.position.y + 50, style.Duration);
        Tweener move2 = rt.DOLocalMoveY(rt.position.y + 100, style.Duration);
        Tweener alpha1 = floatingText.DOColor(new Color(color.r, color.g, color.b, 1), style.Duration);
        Tweener alpha2 = floatingText.DOColor(new Color(color.r, color.g, color.b, 0), style.Duration);

        sequence.Append(move1);
        sequence.Join(alpha1);
        sequence.Append(move2);
        sequence.Join(alpha2);

        sequence.onComplete = () =>
        {
            RecycleFloatingText(FloatingType.DamageNum, floatingTextObj);
        };
    }

    #region Private Methods

    private GameObject SpawnFloatingText(FloatingType type)
    {
        GameObject ret = null;

        if (!_pools.ContainsKey(type))
        {
            _pools[type] = new HashSet<GameObject>();
        }

        var pool = _pools[type];
        pool.RemoveWhere(item => !item);
        if (pool.Count > 0)
        {
            foreach (var item in pool)
            {
                ret = item;
                break;
            }
            pool.Remove(ret);
        }
        else
        {
            if (!_prefabCache.TryGetValue(type, out var prefab))
            {
                var path = floatingTextAssetPathDic[type];
                prefab = Game.Asset.Load<GameObject>(path);
                Log.Assert(prefab != null, $"[FloatingText] prefab is null, path: {path}");
                _prefabCache[type] = prefab;
            }
            ret = GameObject.Instantiate(prefab);
            pool.Add(ret);
        }
        ret.SetActiveOptimize(true);
        return ret;
    }

    private void RecycleFloatingText(FloatingType type, GameObject obj)
    {
        if (!_pools.ContainsKey(type))
        {
            _pools[type] = new HashSet<GameObject>();
        }

        obj.SetActiveOptimize(false);
        var pool = _pools[type];
        pool.Add(obj);
    }

    #endregion
}