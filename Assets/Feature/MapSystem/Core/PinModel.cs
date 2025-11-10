using System;
using UnityEngine;

[Serializable]
public sealed class PinModel
{
    public string Id { get; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string ImageRelativePath { get; set; }

    private Vector2 _normalizedOnMap;
    public Vector2 NormalizedOnMap
    {
        get => _normalizedOnMap;
        set
        {
            Vector2 clamped = new Vector2(Mathf.Clamp01(value.x), Mathf.Clamp01(value.y));
            if (_normalizedOnMap == clamped) return;
            _normalizedOnMap = clamped;
            OnChanged?.Invoke(this);
        }
    }

    public event Action<PinModel> OnChanged;

    public PinModel(string id, Vector2 normalizedOnMap, string title = "Pin", string description = "", string imageRelativePath = null)
    {
        Id = string.IsNullOrEmpty(id) ? Guid.NewGuid().ToString() : id;
        _normalizedOnMap = new Vector2(Mathf.Clamp01(normalizedOnMap.x), Mathf.Clamp01(normalizedOnMap.y));
        Title = title;
        Description = description;
        ImageRelativePath = imageRelativePath;
    }
}
