using UnityEngine;
using UnityEngine.EventSystems;

public interface IMoveBehavior
{
    void OnPointerDown(PointerEventData e);
    void OnPointerUp(PointerEventData e);
    bool TryGetLocalPosition(PointerEventData e, out Vector2 localOnMap);
}

public interface IFeedbackAnimator
{
    void OnPress();
    void OnDragStarted();
    void OnRelease();
}

public interface IModelBinder
{
    void Bind();
    void ApplyLocal(Vector2 localOnMap);
}

public interface IImagePicker
{
    System.Threading.Tasks.Task<string> PickImagePathAsync();
}
