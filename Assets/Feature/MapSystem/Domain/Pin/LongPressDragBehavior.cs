using UnityEngine;
using UnityEngine.EventSystems;

public class LongPressDragBehavior : IMoveBehavior
{
    private readonly RectTransform _map;
    private readonly PinMovementSettings _settings;
    private readonly Camera _canvasCam;
    private bool _pointerDown;
    private bool _dragEnabled;
    private float _downTime;

    public LongPressDragBehavior(RectTransform mapContent, PinMovementSettings settings)
    {
        _map = mapContent;
        _settings = settings;
        _canvasCam = RectCoordConverter.ResolveCanvasCamera(_map);
    }

    public void OnPointerDown(PointerEventData e)
    {
        _pointerDown = true;
        _dragEnabled = false;
        _downTime = Time.unscaledTime;
    }

    public void OnPointerUp(PointerEventData e)
    {
        _pointerDown = false;
        _dragEnabled = false;
    }

    public bool TryGetLocalPosition(PointerEventData e, out Vector2 localOnMap)
    {
        localOnMap = default;
        if (!_pointerDown)
            return false;

        if (!_dragEnabled)
        {
            if ((Time.unscaledTime - _downTime) < _settings.LongPressSeconds)
                return false;

            _dragEnabled = true;
        }

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_map, e.position, _canvasCam, out Vector2 local))
            return false;

        localOnMap = local;
        return true;
    }
}
