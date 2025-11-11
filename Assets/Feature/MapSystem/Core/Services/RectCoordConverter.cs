using UnityEngine;
using UnityEngine.UI;

public static class RectCoordConverter
{
    public static bool ScreenToLocal(RectTransform rect, Vector2 screen, Camera camera, out Vector2 local) =>
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screen, camera, out local);

    public static Camera ResolveCanvasCamera(Transform transform)
    {
        Canvas canvas = transform.GetComponentInParent<Canvas>();
        if (canvas == null)
            return null;

        if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
            return canvas.worldCamera;

        if (canvas.renderMode == RenderMode.WorldSpace)       
            return canvas.worldCamera;

        return null;
    }

    public static Rect GetVisibleContentRect(RectTransform rect, Image image = null)
    {
        Vector2 size = rect.rect.size;
        if (image == null || image.sprite == null || !image.preserveAspect)
            return new Rect(-size * 0.5f, size);

        Vector2 tex = new Vector2(image.sprite.rect.width, image.sprite.rect.height);
        float k = Mathf.Min(size.x / tex.x, size.y / tex.y);
        Vector2 fitted = tex * k;
        Vector2 pad = (size - fitted) * 0.5f;
        Vector2 min = new Vector2(-size.x * 0.5f + pad.x, -size.y * 0.5f + pad.y);
        return new Rect(min, fitted);
    }

    public static Vector2 LocalToUV(Vector2 local, Rect visibleRect)
    {
        float u = Mathf.InverseLerp(visibleRect.xMin, visibleRect.xMax, local.x);
        float v = Mathf.InverseLerp(visibleRect.yMin, visibleRect.yMax, local.y);
        return new Vector2(Mathf.Clamp01(u), Mathf.Clamp01(v));
    }

    public static Vector2 UVToLocal(Vector2 uv, Rect visibleRect)
    {
        float x = Mathf.Lerp(visibleRect.xMin, visibleRect.xMax, uv.x);
        float y = Mathf.Lerp(visibleRect.yMin, visibleRect.yMax, uv.y);
        return new Vector2(x, y);
    }

    public static Vector2 ClampLocal(Vector2 local, Rect visibleRect, Vector2 pinHalfSize, float padding)
    {
        float xmin = visibleRect.xMin + padding + pinHalfSize.x;
        float xmax = visibleRect.xMax - padding - pinHalfSize.x;
        float ymin = visibleRect.yMin + padding + pinHalfSize.y;
        float ymax = visibleRect.yMax - padding - pinHalfSize.y;
        return new Vector2(Mathf.Clamp(local.x, xmin, xmax), Mathf.Clamp(local.y, ymin, ymax));
    }
}
