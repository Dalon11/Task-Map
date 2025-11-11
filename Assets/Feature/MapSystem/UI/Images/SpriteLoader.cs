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
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!texture.LoadImage(bytes, false))
            return null;

        return Sprite.Create(texture, new Rect(0,0,texture.width,texture.height), new Vector2(0.5f,0.5f), 100f);
    }
}
