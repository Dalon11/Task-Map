using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class MapPins : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private RectTransform _mapContent;
    [SerializeField] private RectTransform _pinsParent;
    [SerializeField] private GameObject _pinPrefab;
    [SerializeField] private PinMovementSettings _movementSettings;
    [SerializeField] private PinService _pinService;

    private void Awake()
    {
        if (_pinService == null)
            _pinService = FindObjectOfType<PinService>();
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (Time.unscaledTime - PinController.LastDragEndedUnscaled < 0.05f) 
            return;

        EventSystem es = EventSystem.current;
        if (es == null)
            return;

        List<RaycastResult> results = new List<RaycastResult>(8);
        es.RaycastAll(new PointerEventData(es){ position = e.position }, results);
        if (results.Count == 0 || results[0].gameObject != gameObject)
            return;

        Camera cam = RectCoordConverter.ResolveCanvasCamera(_mapContent);
        if (!RectCoordConverter.ScreenToLocal(_mapContent, e.position, cam, out Vector2 local)) 
            return;

        Image img = _mapContent.GetComponent<Image>();
        Rect vis = RectCoordConverter.GetVisibleContentRect(_mapContent, img);
        Vector2 uv = RectCoordConverter.LocalToUV(local, vis);

        if (_pinService != null)
            _pinService.CreateAt(uv);

        else
            SpawnPin(new PinModel(null, uv));
    }

    public GameObject SpawnPin(PinModel model)
    {
        GameObject go = Instantiate(_pinPrefab, _pinsParent);
        RectTransform rt = go.GetComponent<RectTransform>();
        PinView view = go.GetComponent<PinView>() ?? go.AddComponent<PinView>();
        PinController ctrl = go.GetComponent<PinController>() ?? go.AddComponent<PinController>();
        ctrl.Initialize(_mapContent, view, model, _movementSettings);
        Image img = _mapContent.GetComponent<Image>();
        Rect vis = RectCoordConverter.GetVisibleContentRect(_mapContent, img);
        rt.anchoredPosition = RectCoordConverter.UVToLocal(model.NormalizedOnMap, vis);
        return go;
    }
}
