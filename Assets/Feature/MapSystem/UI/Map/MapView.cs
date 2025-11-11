using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class MapView : MonoBehaviour, IScrollHandler
{
    [SerializeField] private RectTransform _mapContent;
    [SerializeField] private MapViewSettings _settings;

    private Camera _camera;
    private Tween _tween;

    private void Start() => _camera = RectCoordConverter.ResolveCanvasCamera(_mapContent);

    private void OnDestroy()
    {
        if (_tween != null)
            _tween.Kill();
    }

    public void OnScroll(PointerEventData e)
    {
        float deltaY = e.scrollDelta.y;
        if (Mathf.Abs(deltaY) < 0.001f)
            return;

        float current = _mapContent.localScale.x;
        float target = Mathf.Clamp(current + deltaY * _settings.ZoomSpeed, _settings.MinZoom, _settings.MaxZoom);
        if (Mathf.Approximately(current, target))
            return;

        if (!RectCoordConverter.ScreenToLocal(_mapContent, e.position, _camera, out Vector2 local))
            return;

        Vector3 worldBefore = _mapContent.TransformPoint(local);
        if (_tween != null)
            _tween.Kill();

        _tween = _mapContent.DOScale(target, _settings.ZoomAnim)
            .SetEase(Ease.OutCubic)
            .OnUpdate(() =>
            {
                Vector3 worldAfter = _mapContent.TransformPoint(local);
                _mapContent.localPosition += (worldBefore - worldAfter);
            })
            .SetUpdate(true);
    }
}

