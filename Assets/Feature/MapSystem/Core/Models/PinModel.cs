using System;
using UnityEngine;

[Serializable]
public class PinModel
{
    private Vector2 _normalizedOnMap;

    public string Id { get; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string ImageRelativePath { get; set; }
    public Vector2 NormalizedOnMap
    {
        get => _normalizedOnMap;
        set
        {
            Vector2 clamped = new Vector2(Mathf.Clamp01(value.x), Mathf.Clamp01(value.y));
            if (_normalizedOnMap == clamped) 
                return;

            _normalizedOnMap = clamped;
            onChangedPosition?.Invoke(this);
        }
    }

    public event Action<PinModel> onChangedPosition;

    public PinModel(string id, Vector2 normalizedOnMap, string title = "Pin", string description = "Description", string imageRelativePath = null)
    {
        Id = string.IsNullOrEmpty(id) ? Guid.NewGuid().ToString() : id;
        _normalizedOnMap = new Vector2(Mathf.Clamp01(normalizedOnMap.x), Mathf.Clamp01(normalizedOnMap.y));
        Title = title;
        Description = description;
        ImageRelativePath = imageRelativePath;
    }
}
