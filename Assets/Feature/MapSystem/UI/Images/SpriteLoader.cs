using System.IO;
using UnityEngine;

public static class SpriteLoader
{
    public static Sprite LoadFromRelative(string rel)
    {
        string abs = PinImageStorage.ToAbsolute(rel);
        if (string.IsNullOrEmpty(abs) || !File.Exists(abs)) 
            return null;

        byte[] bytes = File.ReadAllBytes(abs);
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!tex.LoadImage(bytes, false))
            return null;

        return Sprite.Create(tex, new Rect(0,0,tex.width,tex.height), new Vector2(0.5f,0.5f), 100f);
    }
}
