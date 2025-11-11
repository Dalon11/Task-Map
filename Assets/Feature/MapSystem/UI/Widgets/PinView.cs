using UnityEngine;
using UnityEngine.UI;

public class PinView : MonoBehaviour
{
    [SerializeField] private RectTransform _mapContent;
    private RectTransform _transform;
    private PinModel _model;

    public PinModel Model => _model;

    public void Initialize(RectTransform mapContent, PinModel model)
    {
        _mapContent = mapContent;
        _transform = (RectTransform)transform;
        Bind(model);
    }

    public void Bind(PinModel model)
    {
        if (_model != null)
            _model.onChangedPosition -= OnModelChanged;

        _model = model;
        if (_model != null)
            _model.onChangedPosition += OnModelChanged;

        ApplyPosition();
    }

    private void OnDestroy()
    {
        if (_model != null)
            _model.onChangedPosition -= OnModelChanged;
    }

    private void OnModelChanged(PinModel _) => ApplyPosition();

    private void ApplyPosition()
    {
        if (_mapContent == null || _transform == null || _model == null)
            return;

        Image image = _mapContent.GetComponent<Image>();
        Rect visible = RectCoordConverter.GetVisibleContentRect(_mapContent, image);
        _transform.anchoredPosition = RectCoordConverter.UVToLocal(_model.NormalizedOnMap, visible);
    }
}
