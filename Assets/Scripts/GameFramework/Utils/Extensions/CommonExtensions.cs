// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: Common扩展函数
// @Date: 2024-4-16
// ==================================================

using GameFramework.GameCore;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

public static class CommonExtensions
{
    /// <summary>
    /// Returns TRUE if the string is null or empty
    /// </summary>
    /// <param name="s"></param>
    /// <param name="trimSpaces">If TRUE (default) and the string contains only spaces, considers it empty</param>
    public static bool IsNullOrEmpty(this string s, bool trimSpaces = true)
    {
        if (s == null)
        {
            return true;
        }
        if (!trimSpaces)
        {
            return s.Length == 0;
        }
        return s.Trim().Length == 0;
    }

    public static void SetActiveOptimize(this GameObject go, bool isActive)
    {
        if (go.activeSelf != isActive)
        {
            go.SetActive(isActive);
        }
    }

    public static void SetActiveOptimize<TComp>(this TComp comp, bool isActive)
    where TComp : Component
    => SetActiveOptimize(comp?.gameObject, isActive);

    #region Transform & GameObject GetChild GetComponent

    public static GameObject GetChild(this Transform trans, string path)
    {
        var child = trans.Find(path);
        Assert.IsNotNull(child, path);
        return child.gameObject;
    }

    public static GameObject GetChild(this GameObject obj, string path)
    {
        var child = obj.transform.Find(path);
        Assert.IsNotNull(child, path);
        return child.gameObject;
    }

    public static T GetComponent<T>(this Transform trans, string path = null) where T : Component
    {
        if (path == null)
        {
            return trans.GetComponent<T>();
        }
        else
        {
            var child = trans.GetChild(path);
            Assert.IsNotNull(child, path);
            return child.GetComponent<T>();
        }
    }

    public static T GetComponent<T>(this GameObject obj, string path = null) where T : Component
    {
        if (path == null)
        {
            return obj.GetComponent<T>();
        }
        else
        {
            var child = obj.transform.GetChild(path);
            Assert.IsNotNull(child, path);
            return child.GetComponent<T>();
        }
    }

    public static T GetOrAddComponent<T>(this GameObject obj) where T : Component
    {
        if (!obj.TryGetComponent<T>(out var comp))
        {
            comp = obj.AddComponent<T>();
        }
        return comp;
    }

    public static T GetOrAddComponent<T>(this Component comp) where T : Component
    {
        return comp.gameObject.GetOrAddComponent<T>();
    }

    #endregion

    #region Sprite

    public enum SpriteAtlasCode { }

    public static void SetSprite(this Image image, SpriteAtlasCode atlas, string spriteName) => image.SetSprite(atlas.ToString(), spriteName);
    
    public static void SetSprite(this Image image, (SpriteAtlasCode atlas, string spriteName) atlas_sprite) => image.SetSprite(atlas_sprite.atlas, atlas_sprite.spriteName);

    public static void SetSprite(this Image image, string atlasName, string spriteName)
    {
        image.sprite = Game.Asset.GetSprite(atlasName, spriteName);
    }
    
    public static void SetSprite(this Image image, (string atlas, string sprite) atlas_sprite)
    {
        if (string.IsNullOrEmpty(atlas_sprite.atlas) || string.IsNullOrEmpty(atlas_sprite.sprite))
            return;
        image.sprite = Game.Asset.GetSprite(atlas_sprite.atlas, atlas_sprite.sprite);
    }

    public static void SetSprite(this SpriteRenderer spriteRenderer, string atlasName, string spriteName)
    {
        spriteRenderer.sprite = Game.Asset.GetSprite(atlasName, spriteName);
    }

    public static void SetSprite(this Image image,string spritePath)
    {
        image.sprite = Game.Asset.GetSprite(spritePath);
    }

    public static void SetRawImage(this RawImage image, string path)
	{
		image.texture = Game.Asset.Load<Texture2D>(path);
	}

	#endregion
}