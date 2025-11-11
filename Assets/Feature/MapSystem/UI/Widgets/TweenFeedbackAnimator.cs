using DG.Tweening;
using UnityEngine;

public sealed class TweenFeedbackAnimator : IFeedbackAnimator
{
    private readonly RectTransform _pin;
    private readonly PinMovementSettings _cfg;
    private float _initialScale;
    private bool _dragStarted;
    private Tween _t;

    public TweenFeedbackAnimator(RectTransform pinRect, PinMovementSettings settings)
    {
        _pin = pinRect;
        _cfg = settings; 
        _initialScale = _pin.localScale.x;
    }

    public void OnPress()
    {
        _dragStarted = false; 
        Kill();
        _t = _pin.DOScale(_initialScale * _cfg.pressScale, _cfg.pressDuration).SetEase(_cfg.pressEase).SetUpdate(true);
    }

    public void OnDragStarted()
    {
        if (_dragStarted) 
            return; 

        _dragStarted = true;
        Kill();
        var s = DOTween.Sequence().SetUpdate(true);
        s.Append(_pin.DOScale(_initialScale * (_cfg.pressScale + _cfg.dragStartPunch), _cfg.dragStartDuration * 0.5f));
        s.Append(_pin.DOScale(_initialScale * _cfg.pressScale, _cfg.dragStartDuration * 0.5f));
        _t = s;
    }

    public void OnRelease()
    { 
        Kill();
        _t = _pin.DOScale(_initialScale, 0.12f).SetEase(Ease.OutQuad).SetUpdate(true); 
    }

    private void Kill(){
        if (_t!=null)
        { 
            _t.Kill(); 
            _t=null;
        }
    }
}
