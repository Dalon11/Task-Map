using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

[RequireComponent(typeof(PinView))]
public sealed class PinHoverPreview : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler,
    IBeginDragHandler, IEndDragHandler
{
    [SerializeField] private float _delay = 0.6f;

    private PinView _view;
    private Coroutine _co;
    private Vector2 _enterPos;
    private bool _blocked;     // блок до следующего выхода
    private bool _over;        // курсор над пином

    private void Awake() => _view = GetComponent<PinView>();

    public void OnPointerEnter(PointerEventData e)
    {
        _over = true;
        if (_blocked) return;
        if (Input.GetMouseButton(0)) return;          // нажата Ћ ћ
        if (PinController.IsAnyDragging) return;      // кто-то уже тащит

        _enterPos = e.position;
        if (_co != null) StopCoroutine(_co);
        _co = StartCoroutine(ShowAfterDelay());
    }

    public void OnPointerExit(PointerEventData e)
    {
        _over = false;
        if (_co != null) 
        { 
            StopCoroutine(_co); 
            _co = null; 
        }

        PinPreviewService.Instance?.SetOverPin(false); // скроетс€, если не над панелью
        _blocked = false; // разрешим следующую попытку после полного ухода
    }

    public void OnPointerDown(PointerEventData e)
    {
        // Ћюбой клик по пину Ч блок ховера
        _blocked = true;
        if (_co != null) 
        { 
            StopCoroutine(_co);
            _co = null; 
        }

        PinPreviewService.Instance?.HideImmediate();
    }

    public void OnBeginDrag(PointerEventData e)
    {
        _blocked = true;
        if (_co != null) 
        { 
            StopCoroutine(_co); 
            _co = null; 
        }

        PinPreviewService.Instance?.HideImmediate();
    }

    public void OnEndDrag(PointerEventData e)
    {
        // –азблокируем только после выхода курсора с пина.
        // ≈сли нужно разрешать сразу Ч снимите _blocked = false здесь.
    }

    private IEnumerator ShowAfterDelay()
    {
        float t0 = Time.unscaledTime;
        while (Time.unscaledTime - t0 < _delay)
        {
            // если услови€ сорвались Ч отмен€ем
            if (!_over || _blocked || Input.GetMouseButton(0) || PinController.IsAnyDragging)
                yield break;

            yield return null;
        }

        // финальна€ проверка перед показом
        if (!_over || _blocked || Input.GetMouseButton(0) || PinController.IsAnyDragging)
            yield break;

        PinPreviewService.Instance?.SetOverPin(true);
        PinPreviewService.Instance?.Show(_view?.Model, _enterPos);
        _co = null;
    }
}
