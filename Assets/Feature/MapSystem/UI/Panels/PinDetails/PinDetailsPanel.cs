using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class PinDetailsPanel : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private CanvasGroup _cg;
    [SerializeField] private RectTransform _rt;

    [Header("View mode")]
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _descText;
    [SerializeField] private Image _previewImage;

    [Header("Edit mode")]
    [SerializeField] private TMP_InputField _titleInput;
    [SerializeField] private TMP_InputField _descInput;

    [Header("Buttons")]
    [SerializeField] private Button _editBtn;
    [SerializeField] private Button _saveBtn;
    [SerializeField] private Button _cancelBtn;
    [SerializeField] private Button _closeBtn;   
    [SerializeField] private Button _deleteBtn;

    [Header("External")]
    [SerializeField] private PinService _pinService;
    [SerializeField] private ImagePickerProvider _imagePicker;

    [Header("Animation")]
    [SerializeField] private float _slideDuration = 0.25f;
    [SerializeField] private float _outsideMargin = 24f;
    [SerializeField] private bool _fadeAlong = true;

    private Tween _slideTw, _fadeTw;
    private Vector2 _shownPos, _hiddenPos;
    private bool _posCached;

    private PinModel _model;
    private bool _edit;

    private void Awake()
    {
        if (_rt == null)
            _rt = GetComponent<RectTransform>();
        if (_cg == null) 
            _cg = GetComponent<CanvasGroup>();
        if (_pinService == null)
            _pinService = FindObjectOfType<PinService>();

        if (_editBtn != null)
            _editBtn.onClick.AddListener(EnterEdit);
        if (_saveBtn != null)
            _saveBtn.onClick.AddListener(SaveEdit);
        if (_cancelBtn != null)
            _cancelBtn.onClick.AddListener(CancelEdit);
        if (_deleteBtn != null)
            _deleteBtn.onClick.AddListener(DeletePin);
        if (_closeBtn != null)
            _closeBtn.onClick.AddListener(SlideOutAndHide);

        if (_previewImage != null)
        {
            var btn = _previewImage.GetComponent<Button>() ?? _previewImage.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(OnPreviewImageClicked);
        }

        _cg.alpha = 0f;
        _cg.interactable = false;
        _cg.blocksRaycasts = false;
    }

    private void OnDestroy()
    {
        _slideTw?.Kill();
        _fadeTw?.Kill();
    }

    public void Show(PinModel model)
    {
        _model = model;
        _edit = false;
        RefreshView();
        CachePositionsIfNeeded();              // целевая = как в инспекторе
        _rt.anchoredPosition = _hiddenPos;     // старт справа
        _cg.alpha = _fadeAlong ? 0f : 1f;
        _cg.interactable = true;
        _cg.blocksRaycasts = true;
        _slideTw?.Kill(); _fadeTw?.Kill();
        _slideTw = _rt.DOAnchorPos(_shownPos, _slideDuration)
                      .SetEase(Ease.OutCubic)
                      .SetUpdate(true);
        if (_fadeAlong)
            _fadeTw = _cg.DOFade(1f, _slideDuration * 0.9f).SetUpdate(true);
    }

    /// Совместимость со старым кодом.
    public void Hide() => HideImmediate();

    /// Мгновенно спрятать (без анимации). Используется при удалении и т.п.
    public void HideImmediate()
    {
        _slideTw?.Kill(); _fadeTw?.Kill();
        CachePositionsIfNeeded();
        _rt.anchoredPosition = _hiddenPos;
        _cg.alpha = 0f;
        _cg.interactable = false;
        _cg.blocksRaycasts = false;
    }

    private void RefreshView()
    {
        bool edit = _edit;

        if (_titleText != null)
            _titleText.gameObject.SetActive(!edit);
        if (_descText != null) 
            _descText.gameObject.SetActive(!edit);
        if (_titleInput != null) 
            _titleInput.gameObject.SetActive(edit);
        if (_descInput != null)
            _descInput.gameObject.SetActive(edit);

        if (_editBtn != null) 
            _editBtn.gameObject.SetActive(!edit);
        if (_closeBtn != null)
            _closeBtn.gameObject.SetActive(!edit);
        if (_saveBtn != null) 
            _saveBtn.gameObject.SetActive(edit);
        if (_cancelBtn != null)
            _cancelBtn.gameObject.SetActive(edit);
        if (_deleteBtn != null)
            _deleteBtn.gameObject.SetActive(edit);

        string title = _model?.Title ?? "Pin";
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
            var sprite = SpriteLoader.LoadFromRelative(_model?.ImageRelativePath);
            _previewImage.enabled = true;
            _previewImage.sprite = sprite;
            var c = _previewImage.color; c.a = 1f; _previewImage.color = c;
            var btn = _previewImage.GetComponent<Button>();
            if (btn != null) 
                btn.interactable = edit;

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

        _pinService?.NotifyEdited(_model);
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
        _pinService?.NotifyEdited(_model);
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

        _slideTw?.Kill(); _fadeTw?.Kill();
        _slideTw = _rt.DOAnchorPos(_hiddenPos, _slideDuration)
                      .SetEase(Ease.InCubic)
                      .SetUpdate(true)
                      .OnComplete(() =>
                      {
                          _cg.alpha = 0f;
                          _cg.interactable = false;
                          _cg.blocksRaycasts = false;
                      });

        if (_fadeAlong)
            _fadeTw = _cg.DOFade(0f, _slideDuration * 0.8f).SetUpdate(true);
    }

    private void CachePositionsIfNeeded()
    {
        if (_posCached) 
            return;

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(_rt);
        _shownPos = _rt.anchoredPosition;                  // как выставил в инспекторе
        float offX = _rt.rect.width + _outsideMargin;      // ширина + отступ вправо
        _hiddenPos = _shownPos + new Vector2(offX, 0f);
        _posCached = true;
    }
}
