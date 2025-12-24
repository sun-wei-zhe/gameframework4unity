// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 根据Sprite尺寸自动调整Icon大小
// @Date: 2022-11-29
// ==================================================

using UnityEngine;

namespace GameFramework.Utils
{
    /// <summary>
    /// 根据Sprite尺寸自动调整Icon的Scale
    /// </summary>
    [ExecuteInEditMode]
    public class IconSizeFitter : MonoBehaviour
    {
        [SerializeField] float _fitSize = 1;

        private SpriteRenderer _spriteRender;

        private void Awake()
        {
            _spriteRender ??= GetComponent<SpriteRenderer>();
            _spriteRender?.RegisterSpriteChangeCallback(AdjustIconSizeToFit);
        }

        private void AdjustIconSizeToFit(SpriteRenderer spriteRender)
        {
            if (spriteRender.sprite == null)
                return;
            Vector2 spriteSize = spriteRender.sprite.bounds.size;
            float scaleX = _fitSize / spriteSize.x;
            float scaleY = _fitSize / spriteSize.y;
            float scale = Mathf.Min(scaleX, scaleY);
            transform.localScale = new Vector3(scale, scale, 1);
        }

        private void OnDestroy()
        {
            _spriteRender?.UnregisterSpriteChangeCallback(AdjustIconSizeToFit);
        }

        private void OnValidate()
        {
            // 检查依赖组件是否存在
            if (GetComponent<SpriteRenderer>() == null)
            {
                Debug.LogWarning("此组件依赖SpriteRenderer, 需挂载后SizeFitter才能正常生效", this);
            }
        }
    }
}