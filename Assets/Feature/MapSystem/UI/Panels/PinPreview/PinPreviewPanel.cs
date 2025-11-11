using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
public class PinPreviewPanel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Refs")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private RectTransform _transform;
    [SerializeField] private TMP_Text _title;
    [SerializeField] private Image _thumbnail;
    [SerializeField] private Button _openButton;

    [Header("UI")]
    [SerializeField] private Vector2 _offset = new Vector2(16f, -16f);

    private PinPreviewService _service;
    private PinModel _model;

    public void BindService(PinPreviewService service) => _service = service;

    private void Awake()
    {
        if (_transform == null)
            _transform = (RectTransform)transform;

        if (_canvasGroup == null)
            _canvasGroup = GetComponent<CanvasGroup>();

        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;

        if (_openButton != null)
        {
            _openButton.onClick.RemoveAllListeners();
            _openButton.onClick.AddListener(() =>
            {
                if (_model != null)
                    PinDetailsService.Instance?.Open(_model);

                _service?.HideImmediate();
            });
        }
    }

    public void SetData(PinModel model, string title, string snippet, Sprite thumb)
    {
        _model = model;
        if (_title != null)
            _title.text = string.IsNullOrEmpty(title) ? "Pin" : title;

        if (_thumbnail != null)
        {
            _thumbnail.sprite = thumb;
            _thumbnail.enabled = true;
        }
    }

    public void ShowImmediateAtScreen(Vector2 screenPos, Canvas rootCanvas)
    {
        if (_transform.parent != rootCanvas.transform)
            _transform.SetParent(rootCanvas.transform, worldPositionStays: false);

        _transform.anchorMin = new Vector2(0.5f, 0.5f);
        _transform.anchorMax = new Vector2(0.5f, 0.5f);
        _transform.pivot = new Vector2(0.5f, 0.5f);
        _transform.localScale = Vector3.one;
        _transform.localRotation = Quaternion.identity;
        _transform.SetAsLastSibling();
        RectTransform canvasRt = (RectTransform)rootCanvas.transform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRt, screenPos, null, out var uiPos);
        _transform.anchoredPosition = ClampToCanvas(uiPos + _offset, canvasRt);
        _canvasGroup.alpha = 1f;
        _canvasGroup.interactable = true;
        _canvasGroup.blocksRaycasts = true;
    }

    public void HideImmediate()
    {
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;
    }

    public void OnPointerEnter(PointerEventData e) => _service?.SetOverPanel(true);

    public void OnPointerExit(PointerEventData e) => _service?.SetOverPanel(false);

    private static Vector2 ClampToCanvas(Vector2 pos, RectTransform canvasRt)
    {
        var half = canvasRt.rect.size * 0.5f;
        pos.x = Mathf.Clamp(pos.x, -half.x, half.x);
        pos.y = Mathf.Clamp(pos.y, -half.y, half.y);
        return pos;
    }
}
