using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(PinView))]
public class PinHoverPreview : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IBeginDragHandler
{
    [SerializeField] private float _delay = 0.6f;

    private PinView _view;
    private Coroutine _coroutine;
    private Vector2 _enterPos;
    private bool _blocked;
    private bool _over;

    private void Awake() => _view = GetComponent<PinView>();

    public void OnPointerEnter(PointerEventData e)
    {
        _over = true;
        if (_blocked)
            return;

        if (Input.GetMouseButton(0))
            return;

        if (PinController.IsAnyDragging)
            return;

        _enterPos = e.position;
        if (_coroutine != null)
            StopCoroutine(_coroutine);

        _coroutine = StartCoroutine(ShowAfterDelay());
    }

    public void OnPointerExit(PointerEventData e)
    {
        _over = false;
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }

        PinPreviewService.Instance?.SetOverPin(false);
        _blocked = false;
    }

    public void OnPointerDown(PointerEventData e)
    {
        _blocked = true;
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }

        PinPreviewService.Instance?.HideImmediate();
    }

    public void OnBeginDrag(PointerEventData e)
    {
        _blocked = true;
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }

        PinPreviewService.Instance?.HideImmediate();
    }
    private IEnumerator ShowAfterDelay()
    {
        float t0 = Time.unscaledTime;
        while (Time.unscaledTime - t0 < _delay)
        {
            if (!_over || _blocked || Input.GetMouseButton(0) || PinController.IsAnyDragging)
                yield break;

            yield return null;
        }

        if (!_over || _blocked || Input.GetMouseButton(0) || PinController.IsAnyDragging)
            yield break;

        PinPreviewService.Instance?.SetOverPin(true);
        PinPreviewService.Instance?.Show(_view?.Model, _enterPos);
        _coroutine = null;
    }
}
