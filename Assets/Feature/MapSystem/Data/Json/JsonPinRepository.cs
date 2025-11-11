using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class JsonPinRepository : IPinRepository
{
    private readonly List<PinModel> _models = new List<PinModel>();
    private readonly string _directory;
    private readonly string _jsonPath;
    private readonly string _fileName = "pin";

    public IReadOnlyList<PinModel> Models => _models;

    public JsonPinRepository(string folderName = "pins")
    {
        _directory = Path.Combine(Application.persistentDataPath, folderName);
        _jsonPath = Path.Combine(_directory, $"{_fileName}.json");
    }

    public void LoadAll()
    {
        EnsureDirectory();
        try
        {
            if (!File.Exists(_jsonPath))
            {
                _models.Clear(); 
                EditorDebug.Log($"[Pins] LoadAll: file not found → empty. Path: {_jsonPath}");
                return;
            }

            string json = File.ReadAllText(_jsonPath);
            if (string.IsNullOrEmpty(json))
            {
                _models.Clear();
                return;
            }
            PinDtoList list = JsonUtility.FromJson<PinDtoList>(json);
            _models.Clear();
            if (list?.Items != null)
                foreach (PinDto dto in list.Items)
                    _models.Add(PinMapping.ToModel(dto));

            EditorDebug.Log($"[Pins] LoadAll: {_models.Count} loaded. Path: {_jsonPath}");
        }
        catch (Exception ex)
        {
            EditorDebug.LogError($"[JsonPinRepository] LoadAll failed: {ex.Message}"); _models.Clear();
        }
    }

    public async Task SaveAllAsync()
    {
        EnsureDirectory();
        try
        {
            PinDto[] dtos = _models.Select(PinMapping.ToDto).ToArray();
            PinDtoList wrapper = new PinDtoList { Items = dtos };
            string json = JsonUtility.ToJson(wrapper, true);
            using (StreamWriter writer = new StreamWriter(_jsonPath, false))
                await writer.WriteAsync(json);
            EditorDebug.Log($"[Pins] SaveAll: {_models.Count} saved. Path: {_jsonPath}");
        }
        catch (Exception ex)
        {
            EditorDebug.LogError($"[JsonPinRepository] SaveAllAsync failed: {ex.Message}");
        }
    }

    public Task SaveOneAsync(PinModel model)
    {
        _models.Add(model);
        return SaveAllAsync();  //TODO:
    }

    public Task SaveDeleteAsync(string id)
    {
        if (Remove(id))
            return SaveAllAsync();  //TODO:

        return Task.CompletedTask;
    }

    public PinModel Add(Vector2 normalized)
    {
        PinModel model = new PinModel(null, normalized);
        _models.Add(model);
        return model;
    }

    public bool Remove(string id)
    {
        int i = _models.FindIndex(x => x.Id == id);
        if (i < 0)
            return false;

        _models.RemoveAt(i);
        return true;
    }

    private void EnsureDirectory()
    {
        if (!Directory.Exists(_directory))
            Directory.CreateDirectory(_directory);
    }
}
