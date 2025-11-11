using UnityEngine;
using System.Collections;

public sealed class PinPreviewService : MonoBehaviour
{
    public static PinPreviewService Instance { get; private set; }

    [SerializeField] private Canvas _rootCanvas;
    [SerializeField] private PinPreviewPanel _panelPrefab;
    [SerializeField] private float _hideGraceSeconds = 0.15f; // 150 мс

    private PinPreviewPanel _panel;
    private bool _visible;
    private bool _overPin, _overPanel;
    private Coroutine _hideCo;

    private void Awake()
    {
        Instance = this;
        if (_rootCanvas == null) _rootCanvas = FindObjectOfType<Canvas>();
        _panel = _panelPrefab != null ? Instantiate(_panelPrefab, _rootCanvas.transform) : null;

        if (_panel != null)
        {
            _panel.BindService(this);
            _panel.HideImmediate();
        }

        _visible = false;
    }

    public void Show(PinModel model, Vector2 screenPos)
    {
        if (_panel == null || _rootCanvas == null || model == null) return;
        if (_visible) return;             // не перезапускать

        if (Input.GetMouseButton(0) || PinController.IsAnyDragging)
            return; // ← гейт

        CancelHide();                       // отменить отложенное скрытие
        _panel.SetData(model, model.Title, model.Description,
            SpriteLoader.LoadFromRelative(model.ImageRelativePath));
        _panel.ShowImmediateAtScreen(screenPos, _rootCanvas);
        _visible = true;
    }

    public void HideImmediate()
    {
        if (!_visible) 
            return;

        _panel?.HideImmediate();
        _visible = false;
        _overPin = _overPanel = false;
        CancelHide();
    }

    public void SetOverPin(bool v)
    {
        _overPin = v;
        ScheduleTryHide();
    }

    public void SetOverPanel(bool v)
    {
        _overPanel = v;
        ScheduleTryHide();
    }

    private void ScheduleTryHide()
    {
        if (_overPin || _overPanel)
        { 
            CancelHide();
            return;
        }

        if (_hideCo == null)
            _hideCo = StartCoroutine(HideAfterGrace());
    }

    private IEnumerator HideAfterGrace()
    {
        float t0 = Time.unscaledTime;
        while (Time.unscaledTime - t0 < _hideGraceSeconds)
        {
            // если обратно навелись — отменяем
            if (_overPin || _overPanel) 
            { 
                _hideCo = null;
                yield break;
            }

            yield return null;
        }

        HideImmediate();
        _hideCo = null;
    }

    private void CancelHide()
    {
        if (_hideCo != null)
        {
            StopCoroutine(_hideCo);
            _hideCo = null;
        }

    }
}
