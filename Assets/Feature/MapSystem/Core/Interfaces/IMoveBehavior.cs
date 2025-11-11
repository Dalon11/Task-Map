using UnityEngine;
using UnityEngine.EventSystems;

public interface IMoveBehavior
{
    public void OnPointerDown(PointerEventData e);
    public void OnPointerUp(PointerEventData e);
    public bool TryGetLocalPosition(PointerEventData e, out Vector2 localOnMap);
}
