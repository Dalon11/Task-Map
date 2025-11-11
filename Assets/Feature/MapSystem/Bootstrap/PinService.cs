using System;
using System.IO;
using UnityEngine;

public class PinService : MonoBehaviour
{
    [SerializeField] private MapPins _mapPins;
    [SerializeField] private PinServiceSettings _settings;

    private Saver _saver;
    private PinRegistry _registry;

    public IPinRepository Repository { get; private set; }

    private void Awake()
    {
        if (_mapPins == null)
            _mapPins = FindObjectOfType<MapPins>();

        Initialize(new JsonPinRepository(_settings.StorageFolder));
    }

    public void Initialize(IPinRepository repository)
    {
        Repository = repository;
        Repository.LoadAll();
        _saver = new Saver(this, () => Repository.SaveAllAsync(), _settings.SaveDebounceSeconds);
        _registry = new PinRegistry();
        foreach (PinModel pin in Repository.Models)
            _registry.Add(pin.Id, _mapPins.SpawnPin(pin));
    }

    public PinModel CreateAt(Vector2 normalized)
    {
        PinModel pin = Repository.Add(normalized);
        _registry.Add(pin.Id, _mapPins.SpawnPin(pin));
        return pin;
    }

    public void SavePin(PinModel model) => Repository.SaveOneAsync(model);

    public bool RemoveAndDestroy(string id)
    {
        if (!Repository.Remove(id))
            return false;

        _registry.Remove(id);
        Repository.SaveDeleteAsync(id);
        return true;
    }

    public void SaveAllNowAsync() => _saver.SaveNowAsync();

    public void LoadAllAndDeleteFiles()
    {
        _registry.Clear();
        Repository.LoadAll();
        foreach (PinModel pin in Repository.Models)
            _registry.Add(pin.Id, _mapPins.SpawnPin(pin));
    }

    public void ClearAllAndDeleteFiles()
    {
        _registry.Clear();
        string root = Path.Combine(Application.persistentDataPath, _settings.StorageFolder);
        try
        {
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
        catch (Exception ex)
        {
            EditorDebug.LogError($"[Pins] Delete saves failed: {ex.Message}");
        }

        Initialize(new JsonPinRepository(_settings.StorageFolder));
        EditorDebug.Log("[Pins] All saves cleared.");
    }
}
