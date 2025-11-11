using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public sealed class MapView : MonoBehaviour, IScrollHandler
{
    [SerializeField] private RectTransform _mapContent;
    [SerializeField] private float _zoomSpeed = 0.5f;
    [SerializeField] private float _minZoom = 1f;
    [SerializeField] private float _maxZoom = 5f;
    [SerializeField] private float _zoomAnim = 0.25f;

    private Tween _zoomTween;
    private void OnDestroy()
    {
        if (_zoomTween!=null) _zoomTween.Kill(); 
    }

    public void OnScroll(PointerEventData e)
    {
        float dy = e.scrollDelta.y;
        if (Mathf.Abs(dy) < 0.001f) 
            return;

        float current = _mapContent.localScale.x;
        float target  = Mathf.Clamp(current + dy * _zoomSpeed, _minZoom, _maxZoom);
        if (Mathf.Approximately(current, target))
            return;

        Camera cam = RectCoordConverter.ResolveCanvasCamera(_mapContent);
        if (!RectCoordConverter.ScreenToLocal(_mapContent, e.position, cam, out Vector2 local)) 
            return;

        Vector3 worldBefore = _mapContent.TransformPoint(local);
        if (_zoomTween != null) _zoomTween.Kill();
        _zoomTween = _mapContent.DOScale(target, _zoomAnim)
            .SetEase(Ease.OutCubic)
            .OnUpdate(() =>
            {
                Vector3 worldAfter = _mapContent.TransformPoint(local);
                _mapContent.localPosition += (worldBefore - worldAfter);
            })
            .SetUpdate(true);
    }
}
