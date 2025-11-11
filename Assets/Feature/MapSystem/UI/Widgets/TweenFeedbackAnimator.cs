using DG.Tweening;
using UnityEngine;

public class TweenFeedbackAnimator : IFeedbackAnimator
{
    private readonly RectTransform _pin;
    private readonly PinMovementSettings _settings;
    private readonly float _initialScale;
    private Tween _tween;

    public TweenFeedbackAnimator(RectTransform pinRect, PinMovementSettings settings)
    {
        _pin = pinRect;
        _settings = settings;
        _initialScale = _pin.localScale.x;
    }

    public void OnPress()
    {
        Kill();
        _tween = _pin.DOScale(_initialScale * _settings.PressScale, _settings.PressDuration).SetEase(_settings.PressEase).SetUpdate(true);
    }

    public void OnRelease()
    {
        Kill();
        _tween = _pin.DOScale(_initialScale, 0.12f).SetEase(Ease.OutQuad).SetUpdate(true);
    }

    private void Kill()
    {
        if (_tween != null)
        {
            _tween.Kill();
            _tween = null;
        }
    }
}
