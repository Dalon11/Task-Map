using UnityEngine;
using UnityEngine.EventSystems;

public sealed class PinController : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    private static PinController _currentDragOwner;
    public static bool IsAnyDragging => _currentDragOwner != null;
    public static float LastDragEndedUnscaled;
    public static event System.Action AnyDragStarted;
    public static event System.Action AnyDragEnded;

    [SerializeField] private RectTransform _mapContent;
    [SerializeField] private PinView _view;
    [SerializeField] private PinMovementSettings _settings;

    private PinModel _model;
    private IMoveBehavior _move;
    private IFeedbackAnimator _fx;
    private IModelBinder _binder;
    private bool _hasCapturedDrag;
    private int _siblingBeforeDrag = -1;

    public void Initialize(RectTransform mapContent, PinView view, PinModel model, PinMovementSettings settings,
                           IMoveBehavior move = null, IFeedbackAnimator fx = null, IModelBinder binder = null)
    {
        _mapContent = mapContent;
        _view = view != null ? view : GetComponent<PinView>();
        _model = model;
        _settings = settings;

        RectTransform rt = GetComponent<RectTransform>();
        Vector2 pinHalf = rt.rect.size * 0.5f;
        _move = move ?? new LongPressDragBehavior(_mapContent, _settings, pinHalf);
        _fx = fx ?? new TweenFeedbackAnimator(rt, _settings);
        _binder = binder ?? new DefaultModelBinder(_mapContent, _view, _model);
        _binder.Bind();
    }

    public void OnPointerDown(PointerEventData e)
    {
        _hasCapturedDrag = false;
        _fx.OnPress();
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
                _currentDragOwner = this; _hasCapturedDrag = true;
                _siblingBeforeDrag = transform.GetSiblingIndex(); transform.SetAsLastSibling();
                _fx.OnDragStarted(); AnyDragStarted?.Invoke();
            }

            _binder.ApplyLocal(local);
        }
    }
    public void OnPointerUp(PointerEventData e)
    {
        _move.OnPointerUp(e); _fx.OnRelease();
        if (_hasCapturedDrag && _currentDragOwner == this)
        {
            if (_siblingBeforeDrag >= 0)
                transform.SetSiblingIndex(_siblingBeforeDrag);

            _currentDragOwner = null; LastDragEndedUnscaled = Time.unscaledTime; AnyDragEnded?.Invoke();
        }

        _hasCapturedDrag = false; _siblingBeforeDrag = -1;
    }

    private void OnDisable()
    {
        if (_hasCapturedDrag && _currentDragOwner == this)
            _currentDragOwner = null;

        _hasCapturedDrag = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        _currentDragOwner = null;
        LastDragEndedUnscaled = 0f;
    }
}
