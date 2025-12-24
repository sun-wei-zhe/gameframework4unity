// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 手势识别模块
// @Date: 2024-5-10
// ==================================================

using DigitalRubyShared;
using GameFramework.Event;
using GameFramework.GameCore;
using GameFramework.Utils;
using UnityEngine;

/// <summary>
/// 手势识别模块
/// </summary>
public sealed class GestureModule : GameModule
{
    private TapGestureRecognizer tapGesture;
    private TapGestureRecognizer doubleTapGesture;
    private TapGestureRecognizer tripleTapGesture;
    private SwipeGestureRecognizer swipeGesture;
    private LongPressGestureRecognizer longPressGesture;
    private PanGestureRecognizer panGesture;
    private ScaleGestureRecognizer scaleGesture;
    private RotateGestureRecognizer rotateGesture;
    private DragGestureRecognizer dragGesture;

    #region Public Methods

    public void Init()
    {
        // IMPORTANT: 不允许调换调用顺序
        CreateDoubleTapGesture();
        CreateTapGesture();
        CreateDragGesture();
        CreateSwipeGesture();
        CreatePanGesture();
        CreateScaleGesture();
        CreateRotateGesture();
        CreateLongPressGesture();

        FingersScript.Instance.CaptureGestureHandler = CaptureGestureHandler;
    }

    #endregion

    #region Private Methods

    private static bool? CaptureGestureHandler(GameObject obj)
    {
        // e.g.
        // if (obj.name.StartsWith("PassThrough")) return false;
        // else if (obj.name.StartsWith("NoPass")) return true;
        // return null;
        return false;
    }

    // 触击
    private void CreateTapGesture()
    {
        tapGesture = new TapGestureRecognizer();
        tapGesture.StateUpdated += TapGestureCallback;
        tapGesture.RequireGestureRecognizerToFail = doubleTapGesture;
        FingersScript.Instance.AddGesture(tapGesture);
    }

    // 拖拽
    private void CreateDragGesture()
    {
        dragGesture = new DragGestureRecognizer();
        dragGesture.StateUpdated += DragGestureCallback;
        dragGesture.MinimumNumberOfTouchesToTrack = 1;
        dragGesture.MaximumNumberOfTouchesToTrack = 1;
        dragGesture.RequireGestureRecognizerToFail = tapGesture;
        FingersScript.Instance.AddGesture(dragGesture);
    }

    // 双击
    private void CreateDoubleTapGesture()
    {
        doubleTapGesture = new TapGestureRecognizer();
        doubleTapGesture.NumberOfTapsRequired = 2;
        doubleTapGesture.StateUpdated += DoubleTapGestureCallback;
        doubleTapGesture.RequireGestureRecognizerToFail = tripleTapGesture;
        FingersScript.Instance.AddGesture(doubleTapGesture);
    }

    // 滑动
    private void CreateSwipeGesture()
    {
        swipeGesture = new SwipeGestureRecognizer();
        swipeGesture.Direction = SwipeGestureRecognizerDirection.Any;
        swipeGesture.StateUpdated += SwipeGestureCallback;
        swipeGesture.DirectionThreshold = 1.0f; // allow a swipe, regardless of slope
        FingersScript.Instance.AddGesture(swipeGesture);
    }

    // 长按
    private void CreateLongPressGesture()
    {
        longPressGesture = new LongPressGestureRecognizer();
        longPressGesture.MaximumNumberOfTouchesToTrack = 1;
        longPressGesture.StateUpdated += LongPressGestureCallback;
        longPressGesture.MinimumDurationSeconds = 1f;
        FingersScript.Instance.AddGesture(longPressGesture);
    }

    // 长距离滑动
    // 手指在屏幕上滑动, 超过一定距离后触发一次Pan
    private void CreatePanGesture()
    {
        panGesture = new PanGestureRecognizer();
        panGesture.MinimumNumberOfTouchesToTrack = 2;
        panGesture.StateUpdated += PanGestureCallback;
        FingersScript.Instance.AddGesture(panGesture);
    }

    // 缩放
    private void CreateScaleGesture()
    {
        scaleGesture = new ScaleGestureRecognizer();
        scaleGesture.StateUpdated += ScaleGestureCallback;
        FingersScript.Instance.AddGesture(scaleGesture);
    }

    // 旋转
    private void CreateRotateGesture()
    {
        rotateGesture = new RotateGestureRecognizer();
        rotateGesture.StateUpdated += RotateGestureCallback;
        FingersScript.Instance.AddGesture(rotateGesture);
    }

    #endregion

    #region Gestures Callbacks

    private void DragGestureCallback(GestureRecognizer gesture)
    {
        if (gesture.State == GestureRecognizerState.Began)
        {
            //Log.Debug($"Drag began at {gesture.FocusX}, {gesture.FocusY}", LogColor.Red);
            Game.Event.Publish(EventEnum.OnBeginDrag, gesture);
        }
        else if (gesture.State == GestureRecognizerState.Executing)
        {
            //Log.Debug($"Dragging at {gesture.FocusX}, {gesture.FocusY}", LogColor.Red);
            Game.Event.Publish(EventEnum.OnDrag, gesture);
        }
        else if (gesture.State == GestureRecognizerState.Ended)
        {
            //Log.Debug($"Drag ended at {gesture.FocusX}, {gesture.FocusY}", LogColor.Red);
            Game.Event.Publish(EventEnum.OnDragEnd, gesture);
        }
    }

    private void TapGestureCallback(GestureRecognizer gesture)
    {
        if (gesture.State == GestureRecognizerState.Began)
        {
            Log.Debug($"Began Tapped at {gesture.FocusX}, {gesture.FocusY}", LogColor.Red);
        }
        else if (gesture.State == GestureRecognizerState.Ended)
        {
            //Log.Debug($"Tapped at {gesture.FocusX}, {gesture.FocusY}", LogColor.Red);
            Game.Event.Publish(EventEnum.OnTap, gesture);
        }
    }

    private void DoubleTapGestureCallback(GestureRecognizer gesture)
    {
        if (gesture.State == GestureRecognizerState.Ended)
        {
            //Log.Debug($"Double tapped at {gesture.FocusX}, {gesture.FocusY}");
            Game.Event.Publish(EventEnum.OnDoubleTap, gesture);
        }
    }

    private void SwipeGestureCallback(GestureRecognizer gesture)
    {
        if (gesture.State == GestureRecognizerState.Ended)
        {
            //Log.Debug($"Swiped from {gesture.StartFocusX},{gesture.StartFocusY} to {gesture.FocusX},{gesture.FocusY}; velocity: {swipeGesture.VelocityX}, {swipeGesture.VelocityY}", LogColor.Red);
            Game.Event.Publish(EventEnum.OnSwipe, gesture, swipeGesture);
        }
    }

    private void LongPressGestureCallback(GestureRecognizer gesture)
    {
        if (gesture.State == GestureRecognizerState.Began)
        {
            //Log.Debug($"Long press began: {gesture.FocusX}, {gesture.FocusY}", LogColor.Red);
            Game.Event.Publish(EventEnum.OnBeginLongPress, gesture);
        }
        else if (gesture.State == GestureRecognizerState.Executing)
        {
            //Log.Debug($"Long press moved: {gesture.FocusX}, {gesture.FocusY}", LogColor.Red);
            Game.Event.Publish(EventEnum.OnLongPress, gesture);
        }
        else if (gesture.State == GestureRecognizerState.Ended)
        {
            //Log.Debug($"Long press end: {gesture.FocusX}, {gesture.FocusY}, delta: {gesture.DeltaX}, {gesture.DeltaY}", LogColor.Red);
            Game.Event.Publish(EventEnum.OnLongPressEnd, gesture);
        }
    }

    private void PanGestureCallback(GestureRecognizer gesture)
    {
        if (gesture.State == GestureRecognizerState.Executing)
        {
            Game.Event.Publish(EventEnum.OnPan, gesture);
        }
    }

    private void ScaleGestureCallback(GestureRecognizer gesture)
    {
        if (gesture.State == GestureRecognizerState.Executing)
        {
            //Log.Debug($"Scaled: {scaleGesture.ScaleMultiplier}, Focus: {scaleGesture.FocusX}, {scaleGesture.FocusY}");
            Game.Event.Publish(EventEnum.OnScale, scaleGesture);
        }
    }

    private void RotateGestureCallback(GestureRecognizer gesture)
    {
        if (gesture.State == GestureRecognizerState.Executing)
        {
            //Earth.transform.Rotate(0.0f, 0.0f, rotateGesture.RotationRadiansDelta * Mathf.Rad2Deg);
            Game.Event.Publish(EventEnum.OnRotate, rotateGesture.RotationRadiansDelta);
        }
    }

    #endregion
}