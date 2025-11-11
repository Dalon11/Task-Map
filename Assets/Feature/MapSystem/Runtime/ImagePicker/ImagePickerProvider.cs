using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using System.Threading.Tasks;
#endif

public sealed class ImagePickerProvider : MonoBehaviour
{
    private IImagePicker _picker;
    private void Awake()
    {
        #if UNITY_EDITOR
        _picker = new EditorOnlyPicker();
        #else
        _picker = new StandaloneImagePicker();
        #endif
    }
    public System.Threading.Tasks.Task<string> PickAsync() => _picker.PickImagePathAsync();

    #if UNITY_EDITOR
    private sealed class EditorOnlyPicker : IImagePicker
    {
        public Task<string> PickImagePathAsync()
        {
            string p = EditorUtility.OpenFilePanel("Выберите изображение", "", "png,jpg,jpeg");
            return Task.FromResult(string.IsNullOrEmpty(p) ? null : p);
        }
    }
    #endif
}
