// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 飞行效果帮助类
// @Date: 2022-12-01
// ==================================================

using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GameFramework.Utils
{
    /// <summary>
    /// 飞行效果帮助类
    /// </summary>
    public static class FlyHelper
    {
        #region Const

        /// <summary>
        /// 通用曲线
        /// </summary>
        public const string COMMON_CURVE_PATH = "Curves/CommonCurve";

        #endregion

        #region Public Methods

        /// <summary>
        /// RectTransform，根据设置好的结束点等信息，按照曲线飞行，无dynamic follow
        /// </summary>
        public static void Fly
        (
            this RectTransform rt,
            string curvesPath,
            float duration,
            bool flip,
            string posCurveName,
            Vector2 startPos,
            Vector2 endPos,
            string rotCurveName,
            float startRot,
            float endRot,
            string scaleCurveName,
            Vector3 startScale,
            Vector3 endScale,
            string speedCurveName,
            Action onFlyEnd)
        {
            DoMoveAlongCurve(rt, curvesPath, duration, posCurveName, startPos,
                endPos, speedCurveName, flip, false, onFlyEnd).Forget();
            DoScaleAlongCurve(rt, curvesPath, duration, scaleCurveName, startScale, endScale, null).Forget();
            DoRotateAlongCurve(rt, curvesPath, duration, rotCurveName, startRot, endRot, null).Forget();
        }

        /// <summary>
        /// Transform，根据设置好的结束点等信息，按照曲线飞行，无dynamic follow
        /// </summary>
        public static void Fly
        (
            this Transform tf,
            string curvesPath,
            float duration,
            bool flip,
            string posCurveName,
            Vector3 startPos,
            Vector3 endPos,
            string rotCurveName,
            float startRot,
            float endRot,
            string scaleCurveName,
            Vector3 startScale,
            Vector3 endScale,
            string speedCurveName,
            Action onFlyEnd,
            bool useLinearPattern)
        {
            DoMoveAlongCurve(tf, curvesPath, duration, posCurveName, startPos,
                endPos, speedCurveName, flip, useLinearPattern, onFlyEnd).Forget();
            if (!string.IsNullOrEmpty(scaleCurveName))
            {
                DoScaleAlongCurve(tf, curvesPath, duration, scaleCurveName, startScale, endScale, null).Forget();
            }

            if (!string.IsNullOrEmpty(rotCurveName))
            {
                DoRotateAlongCurve(tf, curvesPath, duration, rotCurveName, startRot, endRot, null).Forget();
            }
        }

        /// <summary>
        /// RectTransform，根据设置好的结束点等信息，按照曲线飞行，有dynamic follow
        /// </summary>
        public static void FlyWithDynamicFollow
        (
            this RectTransform rt,
            Vector2 startPos,
            RectTransform targetRectTransform,
            float duration,
            bool flip,
            string posCurveName,
            string rotCurveName,
            float startRot,
            float endRot,
            string scaleCurveName,
            Vector3 startScale,
            Vector3 endScale,
            string speedCurveName,
            Action onFlyEnd)
        {
            DoFlyAlongCurveToRectTransform
            (
                rt,
                startPos,
                targetRectTransform,
                duration,
                flip,
                posCurveName,
                rotCurveName,
                startRot,
                endRot,
                scaleCurveName,
                startScale,
                endScale,
                speedCurveName,
                onFlyEnd).Forget();
        }

        public static async UniTask DoMoveAlongCurve
        (
            Transform trans,
            string curvesPath,
            float duration,
            string posCurveName,
            Vector3 startPos,
            Vector3 endPos,
            string speedCurveName,
            bool flip,
            bool useLinearPattern,
            Action onMoveEnd)
        {
            TweenCurves curves = Resources.Load(curvesPath) as TweenCurves;
            if (curves == null)
            {
                return;
            }

            AnimationCurve posCurve = curves.GetCurve(posCurveName);

            AnimationCurve speedCurve = speedCurveName != null ? curves.GetCurve(speedCurveName) : null;

            SetTransPos(trans, startPos);

            Vector2 distance = endPos - startPos;
            float distanceAngle = Mathf.Atan2(distance.y, distance.x) - Mathf.PI * 0.25f;
            float cos = Mathf.Cos(distanceAngle);
            float sin = Mathf.Sin(distanceAngle);
            float len = Mathf.Sqrt(distance.x * distance.x + distance.y * distance.y) / Mathf.Sqrt(2);
            Vector3 curPos = startPos;

            float time = 0;
            while (time < duration)
            {
                await UniTask.DelayFrame(1);
                time = Mathf.Min(time + Time.deltaTime, duration);
                float progress = time / duration;

                float x = progress;
                if (speedCurve != null)
                {
                    x = speedCurve.Evaluate(x);
                }

                float y = posCurve.Evaluate(x);
                if (useLinearPattern)
                {
                    curPos.x = startPos.x + distance.x * x;
                    curPos.y = startPos.y + distance.y * y;
                }
                else
                {
                    if (flip)
                    {
                        curPos.x = startPos.x + len * (y * cos - x * sin);
                        curPos.y = startPos.y + len * (y * sin + x * cos);
                    }
                    else
                    {
                        curPos.x = startPos.x + len * (x * cos - y * sin);
                        curPos.y = startPos.y + len * (x * sin + y * cos);
                    }
                }

                SetTransPos(trans, curPos);
            }

            onMoveEnd?.Invoke();
        }

        public static async UniTask DoMoveXAlongCurve
        (
            Transform trans,
            string curvesPath,
            float duration,
            string posCurveName,
            float startPosX,
            float endPosX,
            Action onMoveEnd)
        {
            TweenCurves curves = Resources.Load(curvesPath) as TweenCurves;
            if (curves == null)
            {
                return;
            }
            
            AnimationCurve posCurve = curves ? curves.GetCurve(posCurveName) : null;

            SetTransPosX(trans, startPosX);

            float distance = endPosX - startPosX;
            float time = 0;
            while (time < duration)
            {
                await UniTask.DelayFrame(1);
                time = Mathf.Min(time + Time.deltaTime, duration);
                float progress = time / duration;

                float y = posCurve?.Evaluate(progress) ?? progress;
                float curPosX = startPosX + distance * y;

                SetTransPosX(trans, curPosX);
            }

            onMoveEnd?.Invoke();
        }

        public static async UniTask DoMoveYAlongCurve(
            Transform trans,
            string curvesPath,
            float duration,
            string posCurveName,
            float startPosY,
            float endPosY,
            Action onMoveEnd)
        {
            TweenCurves curves = Resources.Load(curvesPath) as TweenCurves;
            if (curves == null)
            {
                return;
            }
            
            AnimationCurve posCurve = curves ? curves.GetCurve(posCurveName) : null;

            SetTransPosY(trans, startPosY);

            float distance = endPosY - startPosY;
            float time = 0;
            while (time < duration)
            {
                await UniTask.DelayFrame(1);
                time = Mathf.Min(time + Time.deltaTime, duration);
                float progress = time / duration;

                float y = posCurve?.Evaluate(progress) ?? progress;
                float curPosX = startPosY + distance * y;

                SetTransPosY(trans, curPosX);
            }

            onMoveEnd?.Invoke();
        }

        public static async UniTask DoMoveXPathAloneCurve(
            Transform trans,
            string curvesPath,
            float duration,
            string posCurveName,
            float[] xPath,
            Action onMoveEnd)
        {
            TweenCurves curves = Resources.Load(curvesPath) as TweenCurves;
            if (curves == null)
            {
                return;
            }
            
            AnimationCurve posCurve = curves.GetCurve(posCurveName);

            SetTransPosX(trans, xPath[0]);

            float distance = 0;
            var progressPath = new List<float> {0};
            for (int i = 0; i < xPath.Length - 1; i++)
            {
                distance += Mathf.Abs(xPath[i + 1] - xPath[i]);
                progressPath.Add(distance);
            }

            for (int i = 0; i < progressPath.Count; i++)
            {
                progressPath[i] /= distance;
            }

            float time = 0;
            while (time < duration)
            {
                await UniTask.DelayFrame(1);
                time = Mathf.Min(time + Time.deltaTime, duration);
                float progress = time / duration;

                float curPosX = xPath[xPath.Length - 1];

                float y = posCurve.Evaluate(progress);
                for (int i = 0; i < progressPath.Count; i++)
                {
                    if (y <= progressPath[i])
                    {
                        if (i == 0)
                        {
                            curPosX = xPath[0];
                        }
                        else
                        {
                            progress = (y - progressPath[i - 1]) / (progressPath[i] - progressPath[i - 1]);
                            curPosX = Mathf.Lerp(xPath[i - 1], xPath[i], progress);
                        }

                        break;
                    }
                }

                SetTransPosX(trans, curPosX);
            }

            onMoveEnd?.Invoke();
        }

        public static async UniTask DoScaleAlongCurve(
            Transform trans,
            string curvesPath,
            float duration,
            string scaleCurveName,
            Vector3 startScale,
            Vector3 endScale,
            Action onScaleEnd)
        {
            TweenCurves curves = Resources.Load(curvesPath) as TweenCurves;
            if (curves == null)
            {
                return;
            }
            
            AnimationCurve scaleCurve = scaleCurveName != null ? curves.GetCurve(scaleCurveName) : null;

            if (scaleCurve != null)
            {
                trans.localScale = startScale;
            }

            float time = 0;
            while (time < duration)
            {
                await UniTask.DelayFrame(1);
                time = Mathf.Min(time + Time.deltaTime, duration);
                float progress = time / duration;

                if (scaleCurve != null)
                {
                    float scaleX = startScale.x + (endScale.x - startScale.x) * scaleCurve.Evaluate(progress);
                    float scaleY = startScale.y + (endScale.y - startScale.y) * scaleCurve.Evaluate(progress);
                    trans.localScale = new Vector3(scaleX, scaleY, 1);
                }
                else
                {
                    float scaleX = startScale.x + (endScale.x - startScale.x) * progress;
                    float scaleY = startScale.y + (endScale.y - startScale.y) * progress;
                    trans.localScale = new Vector3(scaleX, scaleY, 1);
                }
            }

            onScaleEnd?.Invoke();
        }

        public static async UniTask DoRotateAlongCurve(
            Transform trans,
            string curvesPath,
            float duration,
            string rotationCurveName,
            float startRot,
            float endRot,
            Action onRotateEnd)
        {
            TweenCurves curves = Resources.Load(curvesPath) as TweenCurves;
            if (curves == null)
            {
                return;
            }

            AnimationCurve rotationCurve = rotationCurveName != null ? curves.GetCurve(rotationCurveName) : null;

            if (rotationCurve != null)
            {
                trans.localEulerAngles = new Vector3(0, 0, startRot);
            }

            float time = 0;
            while (time < duration)
            {
                await UniTask.DelayFrame(1);
                time = Mathf.Min(time + Time.deltaTime, duration);
                float progress = time / duration;

                if (rotationCurve != null)
                {
                    trans.localEulerAngles = new Vector3(0, 0, startRot + (endRot - startRot) * rotationCurve.Evaluate(progress));
                }
            }

            onRotateEnd?.Invoke();
        }

        public static Vector2 WorldToLocalPoint(this RectTransform rt, Vector3 worldPosition)
        {
            Camera rtCanvasCamera = rt.GetComponentInParent<Canvas>().worldCamera;
            Vector2 screenPoint = rtCanvasCamera.WorldToScreenPoint(worldPosition);
            bool success = RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, screenPoint, rtCanvasCamera, out Vector2 localPoint);
            return success ? localPoint : Vector2.negativeInfinity;
        }

        #endregion

        #region Private Methods

        private static void SetTransPos(Transform transform, Vector3 pos)
        {
            if (transform is RectTransform rectTransform)
            {
                rectTransform.anchoredPosition = pos;
            }
            else
            {
                transform.position = pos;
            }
        }

        private static void SetTransPosX(Transform transform, float x)
        {
            if (transform is RectTransform rectTransform)
            {
                rectTransform.anchoredPosition = new Vector2(x, rectTransform.anchoredPosition.y);
            }
            else
            {
                var position = transform.position;
                position.x = x;
                transform.position = position;
            }
        }

        private static void SetTransPosY(Transform transform, float y)
        {
            if (transform is RectTransform rectTransform)
            {
                rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, y);
            }
            else
            {
                var position = transform.position;
                position.y = y;
                transform.position = position;
            }
        }

        private static async UniTask DoFlyAlongCurveToRectTransform
        (
            RectTransform rt,
            Vector2 startPos,
            RectTransform targetRectTransform,
            float duration,
            bool flip,
            string posCurveName,
            string rotCurveName,
            float startRot,
            float endRot,
            string scaleCurveName,
            Vector3 startScale,
            Vector3 endScale,
            string speedCurveName,
            Action onFlyEnd)
        {
            TweenCurves curves = Resources.Load(COMMON_CURVE_PATH) as TweenCurves;
            if (curves == null)
            {
                return;
            }

            var posCurve = curves.GetCurve(posCurveName);
            var rotCurve = curves.GetCurve(rotCurveName);
            var scaleCurve = curves.GetCurve(scaleCurveName);
            var speedCurve = curves.GetCurve(speedCurveName);

            rt.anchoredPosition = startPos;

            if (rotCurve != null)
            {
                rt.localEulerAngles = new Vector3(0, 0, startRot);
            }

            if (scaleCurve != null)
            {
                rt.localScale = startScale;
            }

            Vector2 endPos = (rt.parent as RectTransform).WorldToLocalPoint(targetRectTransform.position);

            Vector2 distance = endPos - startPos;
            float distanceAngle = Mathf.Atan2(distance.y, distance.x) - Mathf.PI * 0.25f;
            float cos = Mathf.Cos(distanceAngle);
            float sin = Mathf.Sin(distanceAngle);
            float len = Mathf.Sqrt(distance.x * distance.x + distance.y * distance.y) / Mathf.Sqrt(2);
            Vector2 curPos = startPos;

            float time = 0;
            while (time < duration)
            {
                await UniTask.DelayFrame(1);
                time = Mathf.Min(time + Time.deltaTime, duration);
                var progress = time / duration;

                var x = progress;
                if (speedCurve != null)
                {
                    x = speedCurve.Evaluate(x);
                }

                var y = posCurve.Evaluate(x);

                if (targetRectTransform != null)
                {
                    endPos = (rt.parent as RectTransform).WorldToLocalPoint(targetRectTransform.position);
                }

                distance = endPos - startPos;
                distanceAngle = Mathf.Atan2(distance.y, distance.x) - Mathf.PI * 0.25f;
                cos = Mathf.Cos(distanceAngle);
                sin = Mathf.Sin(distanceAngle);
                len = Mathf.Sqrt(distance.x * distance.x + distance.y * distance.y) / Mathf.Sqrt(2);

                if (flip)
                {
                    curPos.x = startPos.x + len * (y * cos - x * sin);
                    curPos.y = startPos.y + len * (y * sin + x * cos);
                }
                else
                {
                    curPos.x = startPos.x + len * (x * cos - y * sin);
                    curPos.y = startPos.y + len * (x * sin + y * cos);
                }

                rt.anchoredPosition = curPos;

                if (rotCurve != null)
                {
                    rt.localEulerAngles = new Vector3(0, 0, startRot + (endRot - startRot) * rotCurve.Evaluate(progress));
                }

                if (scaleCurve != null)
                {
                    float scaleX = startScale.x + (endScale.x - startScale.x) * scaleCurve.Evaluate(progress);
                    float scaleY = startScale.y + (endScale.y - startScale.y) * scaleCurve.Evaluate(progress);
                    rt.localScale = new Vector3(scaleX, scaleY, 1);
                }
                else
                {
                    float scaleX = startScale.x + (endScale.x - startScale.x) * progress;
                    float scaleY = startScale.y + (endScale.y - startScale.y) * progress;
                    rt.localScale = new Vector3(scaleX, scaleY, 1);
                }

            }

            onFlyEnd?.Invoke();
        }

        #endregion
    }
}