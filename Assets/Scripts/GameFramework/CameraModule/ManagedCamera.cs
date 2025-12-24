// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 受管理的相机
// @Date: 2025-2-21
// ==================================================

using GameFramework.GameCore;
using UnityEngine;

namespace GameFramework.GameCamera
{
    public class ManagedCamera : MonoBehaviour
    {
        private Camera _camera;
        private bool _initSuccess;

        private void Awake()
        {
            if (!TryGetComponent<Camera>(out _camera))
            {
                Debug.LogError("[camera] ManagedCamera must be attached to a Camera component.");
                return;
            }
            TryInit();
        }

        private void Update()
        {
            if (!_initSuccess)
            {
                TryInit();
            }
        }

        private void TryInit()
        {
            if (Game.Camera != null)
            {
                Game.Camera.AddCamera(_camera);
                _initSuccess = true;
                Debug.Log($"[camera] Init GameFramework Managed Camera [{_camera.name}] success!");
            }
        }

        private void OnDestroy()
        {
            if (Game.Camera == null)
            {
                Debug.LogError("[camera] Game.Camera is null.");
                return;
            }
            Game.Camera.RemoveCamera(_camera);
        }
    }
}