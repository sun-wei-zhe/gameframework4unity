// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 相机相关的管理
// @Date: 2024-5-8
// ==================================================

using GameFramework.GameCore;
using GameFramework.Utils;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public enum CameraSortingLayer
{
    BackgroundCamera= -10,
    PuzzleCamera = 0,
    UICamera = 10,
}

namespace GameFramework.GameCamera
{
    /// <summary>
    /// 相机相关的管理
    /// </summary>
    public class CameraModule : GameModule
    {
        #region Public Attributes

        public Camera RootCamera { get; private set; }

        public Camera UICamera { get; set; }

        public Camera PuzzleCamera { get; set; }

        #endregion

        #region Public Methods

        public void Init(Camera rootCamera)
        {
            RootCamera = rootCamera;
        }

        public void AddCamera(Camera camera)
        {
            if (!Enum.TryParse<CameraSortingLayer>(camera.name, true, out var _))
            {
                Log.Error($"Camera {camera.name} has no defination in CameraSortingLayer.");
                return;
            }

            var rootCameraData = RootCamera.GetUniversalAdditionalCameraData();
            if (rootCameraData == null) return;

            var targetCameraData = camera.GetUniversalAdditionalCameraData();
            if (targetCameraData == null) return;

            if (targetCameraData.renderType != CameraRenderType.Overlay) return;
            rootCameraData.cameraStack.Add(camera);
            rootCameraData.cameraStack.Sort((a, b) =>
            {
                bool aResult = Enum.TryParse<CameraSortingLayer>(a.name, true, out var aLayer);
                bool bResult = Enum.TryParse<CameraSortingLayer>(b.name, true, out var bLayer);
                if (aResult && bResult)
                {
                    return aLayer.CompareTo(bLayer);
                }
                return 0;
            });
            camera.GetOrAddComponent<RemoveFromCameraStackOnDestroy>();
        }

        public void AddCameras(Camera[] cameras)
        {
            if (cameras.IsNullOrEmpty())
            {
                Log.Error("Cameras is null or empty");
                return;
            }
            foreach (var camera in cameras)
            {
                AddCamera(camera);
            }
        }

        public void RemoveCamera(Camera camera)
        {
            if (GameManager.Instance.IsQuitted)
            {
                return;
            }
            if (camera == null)
            {
                return;    
            }
            var rootCamData = RootCamera?.GetUniversalAdditionalCameraData();
            rootCamData?.cameraStack.Remove(camera);
        }

        #endregion
    }

    public class RemoveFromCameraStackOnDestroy : MonoBehaviour
    {
        private void OnDestroy()
        {
            Game.Camera.RemoveCamera(GetComponent<Camera>());
        }
    }
}    