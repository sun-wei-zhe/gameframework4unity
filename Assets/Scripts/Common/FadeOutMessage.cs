using DG.Tweening;
using GameFramework.GameCore;
using GameFramework.UI;
using TMPro;
using UnityEngine;

namespace Gameplay.Common
{
    // 功能：控制信息提示的弹出、停留与淡出动画，统一 DOTween 动画效果。
    // 模块：Gameplay.Common
    // 依赖：TextMeshPro、DOTween
    public class FadeOutMessage : MonoBehaviour
    {
        [SerializeField] TMP_Text _textObject;

        const float FadeInDuration = 0.5f;
        const float StayDuration = 1f;
        const float FadeOutDuration = 0.8f;
        const float MoveDistance = 350f;
        const float StartScaleFactor = 0.8f;

        RectTransform _rectTransform;
        Sequence _animationSequence;
        Vector3 _originalScale;
        Vector3 _originalWorldPosition;
        Vector2 _originalAnchoredPosition;

        void Awake()
        {
            _rectTransform = transform as RectTransform;
            _originalScale = transform.localScale;
            _originalWorldPosition = transform.position;

            if (_rectTransform != null)
            {
                _originalAnchoredPosition = _rectTransform.anchoredPosition;
            }
        }

        void OnDestroy()
        {
            _animationSequence?.Kill();
            _animationSequence = null;
        }

        public void Init(string content, Color color)
        {
            _animationSequence?.Kill();
            _animationSequence = null;

            _textObject.text = content;

            Color startColor = color;
            startColor.a = 0f;
            _textObject.color = startColor;

            transform.localScale = _originalScale * StartScaleFactor;

            if (_rectTransform != null)
            {
                _rectTransform.anchoredPosition = _originalAnchoredPosition;
            }
            else
            {
                transform.position = _originalWorldPosition;
            }

            _animationSequence = DOTween.Sequence();

            _animationSequence.Append(transform.DOScale(_originalScale, FadeInDuration).SetEase(Ease.InOutSine));
            _animationSequence.Join(_textObject.DOFade(1f, FadeInDuration));
            _animationSequence.AppendInterval(StayDuration);

            if (_rectTransform != null)
            {
                Vector2 targetAnchoredPosition = _originalAnchoredPosition + Vector2.up * MoveDistance;
                _animationSequence.Append(_rectTransform.DOAnchorPos(targetAnchoredPosition, FadeOutDuration).SetEase(Ease.InOutSine));
            }
            else
            {
                Vector3 targetWorldPosition = _originalWorldPosition + Vector3.up * MoveDistance;
                _animationSequence.Append(transform.DOMove(targetWorldPosition, FadeOutDuration).SetEase(Ease.InOutSine));
            }

            _animationSequence.Join(_textObject.DOFade(0f, FadeOutDuration));
            _animationSequence.OnComplete(() => Destroy(gameObject));
        }
    }
}
