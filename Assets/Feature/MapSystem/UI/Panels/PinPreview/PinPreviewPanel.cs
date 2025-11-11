using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
public sealed class PinPreviewPanel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Refs")]
    [SerializeField] private CanvasGroup _cg;
    [SerializeField] private RectTransform _rt;
    [SerializeField] private TMP_Text _title;
    [SerializeField] private TMP_Text _snippet;
    [SerializeField] private Image _thumbnail;
    [SerializeField] private Button _openButton;

    [Header("UI")]
    [SerializeField] private Vector2 _offset = new Vector2(16f, -16f);

    private PinPreviewService _svc;
    private PinModel _model;

    public void BindService(PinPreviewService svc) => _svc = svc;

    private void Awake()
    {
        if (_rt == null) _rt = GetComponent<RectTransform>();
        if (_cg == null) _cg = GetComponent<CanvasGroup>() ?? gameObject.AddComponent<CanvasGroup>();

        // скрыто по умолчанию
        _cg.alpha = 0f;
        _cg.interactable = false;
        _cg.blocksRaycasts = false;

        // кнопка "Детали"
        if (_openButton != null)
        {
            _openButton.onClick.RemoveAllListeners();
            _openButton.onClick.AddListener(() =>
            {
                if (_model != null)
                    PinDetailsService.Instance?.Open(_model);

                _svc?.HideImmediate();
            });
        }
    }

    public void SetData(PinModel model, string title, string snippet, Sprite thumb)
    {
        _model = model;

        if (_title != null)
            _title.text = string.IsNullOrEmpty(title) ? "Pin" : title;

        if (_snippet != null)
            _snippet.text = snippet ?? string.Empty;

        if (_thumbnail != null)
        {
            _thumbnail.sprite = thumb;
            _thumbnail.enabled = true;
        }
    }

    public void ShowImmediateAtScreen(Vector2 screenPos, Canvas rootCanvas)
    {
        // родитель — root canvas
        if (_rt.parent != rootCanvas.transform)
            _rt.SetParent(rootCanvas.transform, worldPositionStays: false);

        // центр, чтобы позиция была стабильной
        _rt.anchorMin = new Vector2(0.5f, 0.5f);
        _rt.anchorMax = new Vector2(0.5f, 0.5f);
        _rt.pivot = new Vector2(0.5f, 0.5f);
        _rt.localScale = Vector3.one;
        _rt.localRotation = Quaternion.identity;
        _rt.SetAsLastSibling();
        var canvasRt = (RectTransform)rootCanvas.transform;
        // Overlay → camera = null
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRt, screenPos, null, out var uiPos);
        _rt.anchoredPosition = ClampToCanvas(uiPos + _offset, canvasRt);
        // показываем сразу, без твина
        _cg.alpha = 1f;
        _cg.interactable = true;
        _cg.blocksRaycasts = true;
    }

    public void HideImmediate()
    {
        _cg.alpha = 0f;
        _cg.interactable = false;
        _cg.blocksRaycasts = false;
    }

    // удерживаем ховер, пока курсор над панелью
    public void OnPointerEnter(PointerEventData _) => _svc?.SetOverPanel(true);

    public void OnPointerExit(PointerEventData _) => _svc?.SetOverPanel(false);

    private static Vector2 ClampToCanvas(Vector2 pos, RectTransform canvasRt)
    {
        var half = canvasRt.rect.size * 0.5f;
        pos.x = Mathf.Clamp(pos.x, -half.x, half.x);
        pos.y = Mathf.Clamp(pos.y, -half.y, half.y);
        return pos;
    }
}
