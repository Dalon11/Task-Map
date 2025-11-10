using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(PinView))]
public sealed class PinOpenDetails : MonoBehaviour, IPointerUpHandler, IPointerDownHandler, IBeginDragHandler
{
    private PinView _view; private bool _wasDrag;
    private void Awake() => _view = GetComponent<PinView>();
    public void OnPointerDown(PointerEventData _){ _wasDrag = false; }
    public void OnBeginDrag (PointerEventData _){ _wasDrag = true;  }
    public void OnPointerUp  (PointerEventData e)
    {
        //if (e.button != PointerEventData.InputButton.Left) return;
        //if (_wasDrag) return;
        //if (PinController.IsAnyDragging) return;
        //if (_view?.Model == null) return;
        //PinPreviewService.Instance?.Hide();
        //PinDetailsService.Instance?.Open(_view.Model);
    }
}
