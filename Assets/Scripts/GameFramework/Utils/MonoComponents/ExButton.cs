using GameFramework.GameCore;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ExButton : Selectable, IPointerClickHandler, ISubmitHandler
{
    [SerializeField] AudioClip _clickAudio;
    [SerializeField] float _clickInterval = 0.5f;

    public Button.ButtonClickedEvent onClick { get; } = new Button.ButtonClickedEvent();

    protected ExButton() { }

    private float _lastClickTime;

    private void OnClick()
    {
        if (Time.time - _lastClickTime < _clickInterval)
        {
            return;
        }
        _lastClickTime = Time.time;
        if (_clickAudio != null)
        {
            Game.Audio.PlaySound(_clickAudio);
        }
        onClick.Invoke();
    }

    private void Press()
    {
        if (!IsActive() || !IsInteractable())
            return;

        UISystemProfilerApi.AddMarker("Button.onClick", this);
        OnClick();
    }

    public virtual void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        Press();
    }

    public virtual void OnSubmit(BaseEventData eventData)
    {
        Press();

        // if we get set disabled during the press
        // don't run the coroutine.
        if (!IsActive() || !IsInteractable())
            return;

        DoStateTransition(SelectionState.Pressed, false);
        StartCoroutine(OnFinishSubmit());
    }

    private IEnumerator OnFinishSubmit()
    {
        var fadeTime = colors.fadeDuration;
        var elapsedTime = 0f;

        while (elapsedTime < fadeTime)
        {
            elapsedTime += Time.unscaledDeltaTime;
            yield return null;
        }

        DoStateTransition(currentSelectionState, false);
    }
}
