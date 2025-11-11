using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MapPins : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private RectTransform _mapContent;
    [SerializeField] private GameObject _pinPrefab;
    [SerializeField] private PinMovementSettings _settings;
    [SerializeField] private PinService _pinService;

    private readonly float _check = 0.05f;
    private Camera _camera;

    private void Awake()
    {
        _camera = RectCoordConverter.ResolveCanvasCamera(_mapContent);
        if (_pinService == null)
            _pinService = FindObjectOfType<PinService>();
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (Time.unscaledTime - PinController.LastDragEndedUnscaled < _check)
            return;

        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
            return;

        List<RaycastResult> results = new List<RaycastResult>(8);
        eventSystem.RaycastAll(new PointerEventData(eventSystem) { position = e.position }, results);
        if (results.Count == 0 || results[0].gameObject != gameObject)
            return;

        if (!RectCoordConverter.ScreenToLocal(_mapContent, e.position, _camera, out Vector2 local))
            return;

        Image image = _mapContent.GetComponent<Image>();
        Rect visible = RectCoordConverter.GetVisibleContentRect(_mapContent, image);
        Vector2 uv = RectCoordConverter.LocalToUV(local, visible);

        if (_pinService != null)
            _pinService.CreateAt(uv);
        else
            SpawnPin(new PinModel(null, uv));
    }

    public GameObject SpawnPin(PinModel model)
    {
        GameObject go = Instantiate(_pinPrefab, _mapContent);
        RectTransform transform = (RectTransform)go.transform;
        PinView view = go.GetComponent<PinView>() ?? go.AddComponent<PinView>();
        PinController controller = go.GetComponent<PinController>() ?? go.AddComponent<PinController>();
        controller.Initialize(_mapContent, view, model, _settings);
        Image image = _mapContent.GetComponent<Image>();
        Rect visible = RectCoordConverter.GetVisibleContentRect(_mapContent, image);
        transform.anchoredPosition = RectCoordConverter.UVToLocal(model.NormalizedOnMap, visible);
        return go;
    }
}
