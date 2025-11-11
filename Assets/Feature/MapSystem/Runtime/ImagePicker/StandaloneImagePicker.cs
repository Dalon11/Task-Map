using System.Threading.Tasks;
using SFB;

public sealed class StandaloneImagePicker : IImagePicker
{
    public Task<string> PickImagePathAsync()
    {
        var filters = new[] { new ExtensionFilter("Images", "png", "jpg", "jpeg") };
        string[] paths = StandaloneFileBrowser.OpenFilePanel("Выберите изображение", "", filters, false);
        string path = (paths != null && paths.Length > 0) ? paths[0] : null;
        return Task.FromResult(path);
    }
}
