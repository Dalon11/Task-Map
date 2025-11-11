using UnityEngine;
using UnityEngine.UI;

public sealed class PinView : MonoBehaviour
{
    [SerializeField] private RectTransform _mapContent;
    private RectTransform _rt;
    private PinModel _model;
    public PinModel Model => _model;

    public void Initialize(RectTransform mapContent, PinModel model)
    {
        _mapContent = mapContent;
        _rt = GetComponent<RectTransform>();
        Bind(model);
    }

    public void Bind(PinModel model)
    {
        if (_model != null) 
            _model.OnChanged -= OnModelChanged;

        _model = model;
        if (_model != null) 
            _model.OnChanged += OnModelChanged;

        ApplyPosition();
    }

    private void OnDestroy()
    { 
        if (_model != null) _model.OnChanged -= OnModelChanged;
    }

    private void OnModelChanged(PinModel _)
    {
        ApplyPosition();
    }

    private void ApplyPosition()
    {
        if (_mapContent == null || _rt == null || _model == null) 
            return;

        Image img = _mapContent.GetComponent<Image>();
        Rect vis = RectCoordConverter.GetVisibleContentRect(_mapContent, img);
        _rt.anchoredPosition = RectCoordConverter.UVToLocal(_model.NormalizedOnMap, vis);
    }
}
