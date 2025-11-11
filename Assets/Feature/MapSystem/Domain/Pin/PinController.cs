using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class PinController : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    private static PinController _currentDragOwner;
    public static bool IsAnyDragging => _currentDragOwner != null;

    public static float LastDragEndedUnscaled;
    public static event Action AnyDragStarted;
    public static event Action AnyDragEnded;

    [SerializeField] private RectTransform _mapContent;
    [SerializeField] private PinView _view;
    [SerializeField] private PinMovementSettings _settings;

    private PinModel _model;
    private IMoveBehavior _move;
    private IFeedbackAnimator _animation;
    private IModelBinder _binder;
    private bool _hasCapturedDrag;
    private int _siblingBeforeDrag = -1;

    private void OnDisable()
    {
        if (_hasCapturedDrag && _currentDragOwner == this)
            _currentDragOwner = null;

        _hasCapturedDrag = false;
    }

    public void Initialize(RectTransform mapContent, PinView view, PinModel model, PinMovementSettings settings)
    {
        _mapContent = mapContent;
        if (_view == null)
            _view = GetComponent<PinView>();

        _model = model;
        _settings = settings;
        _move = new LongPressDragBehavior(_mapContent, _settings);
        _animation = new TweenFeedbackAnimator((RectTransform)transform, _settings);
        _binder = new DefaultModelBinder(_mapContent, _view, _model);
        _binder.Bind();
    }

    public void OnPointerDown(PointerEventData e)
    {
        _hasCapturedDrag = false;
        _animation.OnPress();
        _move.OnPointerDown(e);
    }

    public void OnDrag(PointerEventData e)
    {
        if (!_hasCapturedDrag && _currentDragOwner != null && _currentDragOwner != this)
            return;

        if (_move.TryGetLocalPosition(e, out Vector2 local))
        {
            if (!_hasCapturedDrag)
            {
                _currentDragOwner = this;
                _hasCapturedDrag = true;
                _siblingBeforeDrag = transform.GetSiblingIndex();
                transform.SetAsLastSibling();
                AnyDragStarted?.Invoke();
            }

            _binder.ApplyLocal(local);
        }
    }

    public void OnPointerUp(PointerEventData e)
    {
        _move.OnPointerUp(e); _animation.OnRelease();
        if (_hasCapturedDrag && _currentDragOwner == this)
        {
            if (_siblingBeforeDrag >= 0)
                transform.SetSiblingIndex(_siblingBeforeDrag);

            _currentDragOwner = null;
            LastDragEndedUnscaled = Time.unscaledTime;
            AnyDragEnded?.Invoke();
        }

        _hasCapturedDrag = false;
        _siblingBeforeDrag = -1;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        _currentDragOwner = null;
        LastDragEndedUnscaled = 0f;
    }
}
