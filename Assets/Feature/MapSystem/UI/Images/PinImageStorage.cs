using System.IO;
using UnityEngine;

public static class PinImageStorage
{
    public static string ImportToLocal(string absPath)
    {
        if (string.IsNullOrEmpty(absPath) || !File.Exists(absPath))
            return null;

        string dir = Path.Combine(Application.persistentDataPath, "pins", "images");
        Directory.CreateDirectory(dir);
        string ext = Path.GetExtension(absPath);
        string name = System.Guid.NewGuid().ToString("N") + ext;
        string dest = Path.Combine(dir, name);
        File.Copy(absPath, dest, overwrite: false);
        return Path.Combine("pins", "images", name).Replace("\\", "/");
    }
    public static string ToAbsolute(string rel)
        => string.IsNullOrEmpty(rel) ? null : Path.Combine(Application.persistentDataPath, rel).Replace("\\", "/");
}
