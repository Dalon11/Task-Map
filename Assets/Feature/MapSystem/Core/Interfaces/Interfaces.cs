using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

public interface IMoveBehavior
{
   public void OnPointerDown(PointerEventData e);
   public void OnPointerUp(PointerEventData e);
   public bool TryGetLocalPosition(PointerEventData e, out Vector2 localOnMap);
}

public interface IFeedbackAnimator
{
  public void OnPress();
  public void OnDragStarted();
    public void OnRelease();
}

public interface IModelBinder
{
    public void Bind();
    public void ApplyLocal(Vector2 localOnMap);
}

public interface IImagePicker
{
    public Task<string> PickImagePathAsync();
}
