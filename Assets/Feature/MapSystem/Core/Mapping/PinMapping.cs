using UnityEngine;

public static class PinMapping
{
    public static PinDto ToDto(PinModel model)
    {
        return new PinDto
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            NormalizedX = model.NormalizedOnMap.x,
            NormalizedY = model.NormalizedOnMap.y,
            ImagePath = model.ImageRelativePath
        };
    }

    public static PinModel ToModel(PinDto dto) =>
        new PinModel(dto.Id, new Vector2(dto.NormalizedX, dto.NormalizedY), dto.Title, dto.Description, dto.ImagePath);
}
