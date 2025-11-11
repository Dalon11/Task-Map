using System.Threading.Tasks;

public interface IImagePicker
{
    public Task<string> PickImagePathAsync();
}
