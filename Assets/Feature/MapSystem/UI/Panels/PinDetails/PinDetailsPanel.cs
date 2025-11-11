using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PinDetailsPanel : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private RectTransform _transform;

    [Header("View mode")]
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _descText;
    [SerializeField] private Image _previewImage;

    [Header("Edit mode")]
    [SerializeField] private TMP_InputField _titleInput;
    [SerializeField] private TMP_InputField _descInput;

    [Header("Buttons")]
    [SerializeField] private Button _editButton;
    [SerializeField] private Button _saveButton;
    [SerializeField] private Button _cancelButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _deleteButton;

    [Header("External")]
    [SerializeField] private PinService _pinService;
    [SerializeField] private ImagePickerProvider _imagePicker;

    [Header("Animation")]
    [SerializeField] private float _slideDuration = 0.25f;
    [SerializeField] private float _outsideMargin = 24f;
    [SerializeField] private bool _fadeAlong = true;

    private Tween _slideTw;
    private Tween _fadeTw;
    private Vector2 _shownPos;
    private Vector2 _hiddenPos;
    private bool _posCached;

    private PinModel _model;
    private bool _edit;

    private void Awake()
    {
        if (_transform == null)
            _transform = (RectTransform)transform;
        if (_canvasGroup == null)
            _canvasGroup = GetComponent<CanvasGroup>();
        if (_pinService == null)
            _pinService = FindObjectOfType<PinService>();
        if (_editButton != null)
            _editButton.onClick.AddListener(EnterEdit);
        if (_saveButton != null)
            _saveButton.onClick.AddListener(SaveEdit);
        if (_cancelButton != null)
            _cancelButton.onClick.AddListener(CancelEdit);
        if (_deleteButton != null)
            _deleteButton.onClick.AddListener(DeletePin);
        if (_closeButton != null)
            _closeButton.onClick.AddListener(SlideOutAndHide);

        if (_previewImage != null)
        {
            Button button = _previewImage.GetComponent<Button>() ?? _previewImage.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(OnPreviewImageClicked);
        }

        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;
    }

    private void OnDestroy()
    {
        _slideTw?.Kill();
        _fadeTw?.Kill();
        _editButton?.onClick.RemoveAllListeners();
        _saveButton?.onClick.RemoveAllListeners();
        _cancelButton?.onClick.RemoveAllListeners();
        _deleteButton?.onClick.RemoveAllListeners();
        _closeButton?.onClick.RemoveAllListeners();
    }

    public void Show(PinModel model)
    {
        _model = model;
        _edit = false;
        RefreshView();
        CachePositionsIfNeeded();
        _canvasGroup.alpha = _fadeAlong ? 0f : 1f;
        _canvasGroup.interactable = true;
        _canvasGroup.blocksRaycasts = true;
        _slideTw?.Kill(); _fadeTw?.Kill();
        _slideTw = _transform.DOAnchorPos(_shownPos, _slideDuration)
                      .SetEase(Ease.OutCubic)
                      .SetUpdate(true);
        if (_fadeAlong)
            _fadeTw = _canvasGroup.DOFade(1f, _slideDuration * 0.9f).SetUpdate(true);
    }

    public void HideImmediate()
    {
        _slideTw?.Kill(); _fadeTw?.Kill();
        CachePositionsIfNeeded();
        _transform.anchoredPosition = _hiddenPos;
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;
    }

    private void RefreshView()
    {
        bool edit = _edit;
        _titleText?.gameObject.SetActive(!edit);
        _descText?.gameObject.SetActive(!edit);
        _titleInput?.gameObject.SetActive(edit);
        _descInput?.gameObject.SetActive(edit);
        _editButton?.gameObject.SetActive(!edit);
        _closeButton?.gameObject.SetActive(!edit);
        _saveButton?.gameObject.SetActive(edit);
        _cancelButton?.gameObject.SetActive(edit);
        _deleteButton?.gameObject.SetActive(edit);
        string title = _model?.Title ?? "";
        string desc = _model?.Description ?? "";
        if (_titleText != null)
            _titleText.text = title;
        if (_descText != null)
            _descText.text = desc;
        if (_titleInput != null)
            _titleInput.text = title;
        if (_descInput != null)
            _descInput.text = desc;

        if (_previewImage != null)
        {
            Sprite sprite = SpriteLoader.LoadFromRelative(_model?.ImageRelativePath);
            _previewImage.enabled = true;
            _previewImage.sprite = sprite;
            Color color = _previewImage.color; color.a = 1f; _previewImage.color = color;
            Button button = _previewImage.GetComponent<Button>();
            if (button != null)
                button.interactable = edit;

            _previewImage.raycastTarget = edit;
        }
    }

    private void EnterEdit()
    {
        _edit = true;
        RefreshView();
    }

    private void SaveEdit()
    {
        if (_model == null)
            return;

        if (_titleInput != null)
            _model.Title = _titleInput.text;
        if (_descInput != null)
            _model.Description = _descInput.text;

        _pinService?.SavePin(_model);
        _edit = false;
        RefreshView();
    }

    private void CancelEdit()
    {
        _edit = false;
        RefreshView();
    }

    private async void OnPreviewImageClicked()
    {
        if (!_edit || _imagePicker == null || _model == null)
            return;

        string abs = await _imagePicker.PickAsync();
        if (string.IsNullOrEmpty(abs))
            return;

        string rel = PinImageStorage.ImportToLocal(abs);
        if (string.IsNullOrEmpty(rel))
            return;

        _model.ImageRelativePath = rel;
        RefreshView();
    }

    private void DeletePin()
    {
        if (_model == null || _pinService == null)
            return;

        _pinService.RemoveAndDestroy(_model.Id);
        HideImmediate();
    }

    private void SlideOutAndHide()
    {
        CachePositionsIfNeeded();
        _slideTw?.Kill();
        _fadeTw?.Kill();
        _slideTw = _transform.DOAnchorPos(_hiddenPos, _slideDuration)
                      .SetEase(Ease.InCubic)
                      .SetUpdate(true)
                      .OnComplete(() =>
                      {
                          _canvasGroup.alpha = 0f;
                          _canvasGroup.interactable = false;
                          _canvasGroup.blocksRaycasts = false;
                      });

        if (_fadeAlong)
            _fadeTw = _canvasGroup.DOFade(0f, _slideDuration * 0.8f).SetUpdate(true);
    }

    private void CachePositionsIfNeeded()
    {
        if (_posCached)
            return;

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(_transform);
        _shownPos = _transform.anchoredPosition;
        float offX = _transform.rect.width + _outsideMargin;
        _hiddenPos = _shownPos + new Vector2(offX, 0f);
        _posCached = true;
    }
}
