using UnityEngine;
using UnityEngine.UI;

public sealed class DefaultModelBinder : IModelBinder
{
    private readonly RectTransform _mapContent;
    private readonly PinView _view;
    private readonly PinModel _model;

    public DefaultModelBinder(RectTransform mapContent, PinView view, PinModel model)
    {
        _mapContent = mapContent;
        _view = view;
        _model = model;
    }

    public void Bind()
    {
        if (_view != null)
            _view.Initialize(_mapContent, _model);
    }

    public void ApplyLocal(Vector2 localOnMap)
    {
        if (_mapContent == null || _model == null)
            return;

        Image img = _mapContent.GetComponent<Image>();
        Rect vis = RectCoordConverter.GetVisibleContentRect(_mapContent, img);
        Vector2 uv = RectCoordConverter.LocalToUV(localOnMap, vis);
        _model.NormalizedOnMap = uv;
    }
}
