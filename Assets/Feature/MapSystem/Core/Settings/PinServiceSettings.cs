using UnityEngine;

[CreateAssetMenu(fileName = nameof(PinServiceSettings), menuName = "Settings/" + nameof(PinServiceSettings))]
public sealed class PinServiceSettings : ScriptableObject
{
    [SerializeField] private string _storageFolder = "pins";
    [SerializeField] private float _saveDebounceSeconds = 0.25f;

    public string StorageFolder => _storageFolder;
    public float SaveDebounceSeconds => _saveDebounceSeconds;
}
