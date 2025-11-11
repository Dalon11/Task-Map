using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class LongPressDragBehavior : IMoveBehavior
{
    private readonly RectTransform _map;
    private readonly PinMovementSettings _cfg;
    private readonly Vector2 _pinHalfSize;
    private bool _pointerDown;
    private bool _dragEnabled;
    private float _downTime;

    public LongPressDragBehavior(RectTransform mapContent, PinMovementSettings settings, Vector2 pinHalfSize)
    {
        _map = mapContent;
        _cfg = settings;
        _pinHalfSize = pinHalfSize;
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
            if ((Time.unscaledTime - _downTime) < _cfg.LongPressSeconds) 
                return false;

            _dragEnabled = true;
        }

        Camera cam = RectCoordConverter.ResolveCanvasCamera(_map);
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_map, e.position, cam, out Vector2 local))
            return false;

        Image img = _map.GetComponent<Image>();
        Rect vis = RectCoordConverter.GetVisibleContentRect(_map, img);

        if (_cfg.clampInsideMap)
            local = RectCoordConverter.ClampLocal(local, vis, _pinHalfSize, _cfg.clampPaddingPx); // ← 4 аргумента

        if (_cfg.snapToGrid)
        {
            float g = Mathf.Max(1f, _cfg.gridSizePx);
            local = new Vector2(Mathf.Round(local.x / g) * g, Mathf.Round(local.y / g) * g);

            if (_cfg.clampInsideMap)
                local = RectCoordConverter.ClampLocal(local, vis, _pinHalfSize, _cfg.clampPaddingPx); // ← 4 аргумента
        }

        localOnMap = local;
        return true;
    }
}
