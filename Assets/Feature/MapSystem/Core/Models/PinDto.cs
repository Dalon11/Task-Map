using System;
using UnityEngine;

[Serializable]
public struct PinDto
{
    public string id;
    public string title;
    public string description;
    public float normalizedX;
    public float normalizedY;
    public string imagePath; // relative path
    public string audioPath;
}

[Serializable] public sealed class PinDtoList { public int version = 1; public PinDto[] items; }

public static class PinMapping
{
    public static PinDto ToDto(PinModel m)
    {
        return new PinDto
        {
            id = m.Id,
            title = m.Title,
            description = m.Description,
            normalizedX = m.NormalizedOnMap.x,
            normalizedY = m.NormalizedOnMap.y,
            imagePath   = m.ImageRelativePath,
            audioPath   = null
        };
    }

    public static PinModel ToModel(PinDto d)
    {
        return new PinModel(d.id, new Vector2(d.normalizedX, d.normalizedY), d.title, d.description, d.imagePath);
    }
}
