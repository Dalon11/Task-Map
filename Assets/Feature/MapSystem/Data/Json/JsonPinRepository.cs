using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class JsonPinRepository : IPinRepository
{
    private readonly List<PinModel> _models = new List<PinModel>();
    private readonly string _dir;
    private readonly string _jsonPath;

    public IReadOnlyList<PinModel> Models => _models;

    public JsonPinRepository(string folderName = "pins")
    {
        _dir = Path.Combine(Application.persistentDataPath, folderName);
        _jsonPath = Path.Combine(_dir, "pins.json");
    }

    public void LoadAll()
    {
        EnsureDir();
        try
        {
            if (!File.Exists(_jsonPath))
            {
                _models.Clear(); Debug.Log($"[Pins] LoadAll: file not found → empty. Path: {_jsonPath}");
                return;
            }

            string json = File.ReadAllText(_jsonPath);
            if (string.IsNullOrEmpty(json)) { _models.Clear(); return; }
            PinDtoList list = JsonUtility.FromJson<PinDtoList>(json);
            _models.Clear();
            if (list?.items != null)
                foreach (PinDto dto in list.items) _models.Add(PinMapping.ToModel(dto));

            EditorDebug.Log($"[Pins] LoadAll: {_models.Count} loaded. Path: {_jsonPath}");
        }
        catch (System.Exception ex)
        {
            EditorDebug.LogError($"[JsonPinRepository] LoadAll failed: {ex.Message}"); _models.Clear();
        }
    }

    public async Task SaveAllAsync()
    {
        EnsureDir();
        try
        {
            PinDto[] dtos = _models.Select(PinMapping.ToDto).ToArray();
            PinDtoList wrapper = new PinDtoList { items = dtos };
            string json = JsonUtility.ToJson(wrapper, true);
            using (var sw = new StreamWriter(_jsonPath, false)) await sw.WriteAsync(json);
            EditorDebug.Log($"[Pins] SaveAll: {_models.Count} saved. Path: {_jsonPath}");
        }
        catch (System.Exception ex)
        {
            EditorDebug.LogError($"[JsonPinRepository] SaveAllAsync failed: {ex.Message}");
        }
    }

    public void SaveAllSync()
    {
        EnsureDir();
        try
        {
            PinDto[] dtos = _models.Select(PinMapping.ToDto).ToArray();
            PinDtoList wrapper = new PinDtoList { items = dtos };
            string json = JsonUtility.ToJson(wrapper, true);
            File.WriteAllText(_jsonPath, json);
            EditorDebug.Log($"[Pins] SaveAllSync: {_models.Count} saved. Path: {_jsonPath}");
        }
        catch (System.Exception ex)
        {
            EditorDebug.LogError($"[JsonPinRepository] SaveAllSync failed: {ex.Message}");
        }
    }

    public PinModel Add(Vector2 normalized)
    {
        var m = new PinModel(null, normalized);
        _models.Add(m);
        return m;
    }

    public bool Remove(string id)
    {
        int i = _models.FindIndex(m => m.Id == id);
        if (i < 0)
            return false;

        _models.RemoveAt(i);
        return true;
    }

    private void EnsureDir()
    {
        if (!Directory.Exists(_dir))
            Directory.CreateDirectory(_dir);
    }
}
