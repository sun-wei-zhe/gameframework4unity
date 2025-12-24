// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 射线检测工具
// @Date: 2024-5-10
// ==================================================

using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Utils
{
    /// <summary>
    /// 射线检测工具
    /// </summary>
    public static class RaycastHelper
    {
        private static RaycastHit2D hitResult;

        public static GameObject PickObjectAt(Camera mainCamera, Vector2 screenPosition, int layerMask = -1)
        {
            Vector3 mousePos = mainCamera.ScreenToWorldPoint(screenPosition);
            Vector2 mousePos2D = new Vector2(mousePos.x, mousePos.y);
            hitResult = Physics2D.Raycast(mousePos2D, Vector2.zero, Mathf.Infinity, layerMask);
            if (hitResult.collider != null)
            {
                return hitResult.collider.gameObject;
            }
            return null;
        }

        public static T PickObjectAt<T>(Camera mainCamera, Vector2 screenPosition, int layerMask = -1)
            where T : Component
        {
            Vector3 mousePos = mainCamera.ScreenToWorldPoint(screenPosition);
            Vector2 mousePos2D = new Vector2(mousePos.x, mousePos.y);
            hitResult = Physics2D.Raycast(mousePos2D, Vector2.zero, Mathf.Infinity, layerMask);
            if (hitResult.collider != null)
            {
                return hitResult.transform.GetComponentInParent<T>();
            }
            return null;
        }

        public static IEnumerable<GameObject> PickObjectsAt(Camera mainCamera, Vector2 screenPosition, int layerMask = -1)
        {
            Vector3 mousePos = mainCamera.ScreenToWorldPoint(screenPosition);
            Vector2 mousePos2D = new Vector2(mousePos.x, mousePos.y);
            var results = Physics2D.RaycastAll(mousePos2D, Vector2.zero, Mathf.Infinity, layerMask);
            foreach (var result in results)
                if (result.collider != null)
                    yield return result.transform.gameObject;
        }

        public static IEnumerable<T> PickObjectsAt<T>(Camera mainCamera, Vector2 screenPosition, int layerMask = -1) where T : Component
        {
            Vector3 mousePos = mainCamera.ScreenToWorldPoint(screenPosition);
            Vector2 mousePos2D = new Vector2(mousePos.x, mousePos.y);
            var results = Physics2D.RaycastAll(mousePos2D, Vector2.zero, Mathf.Infinity, layerMask);
            foreach (var result in results)
                if (result.collider != null)
                {
                    var component = result.transform.GetComponentInParent<T>();
                    if (component)
                        yield return component;
                }
        }

        public static bool TryPickObjectAt(Camera mainCamera, Vector2 screenPosition, out GameObject pickedObject, int layerMask = -1)
        {
            pickedObject = PickObjectAt(mainCamera, screenPosition, layerMask);
            return pickedObject;
        }
    }
}