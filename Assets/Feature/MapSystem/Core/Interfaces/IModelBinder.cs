using UnityEngine;

public interface IModelBinder
{
    public void Bind();
    public void ApplyLocal(Vector2 localOnMap);
}
