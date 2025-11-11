using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public sealed class PinService : MonoBehaviour
{
    [SerializeField] private MapPins _mapPins;

    // Автоинициализация для статичной сцены (можно отключить в инспекторе)
    [SerializeField] private bool _autoInit = true;
    [SerializeField] private string _storageFolder = "pins";

    public IPinRepository Repository { get; private set; }

    [SerializeField] private float _saveDebounceSeconds = 0.25f;
    private bool _saveQueued;
    private Coroutine _saveCo;

    private readonly Dictionary<string, GameObject> _instances = new Dictionary<string, GameObject>();

    private void Awake()
    {
        if (_autoInit && Repository == null)
        {
            if (_mapPins == null)
                _mapPins = FindObjectOfType<MapPins>();

            Initialize(new JsonPinRepository(_storageFolder));
        }
    }

    private void OnDestroy()
    {
        PinController.AnyDragEnded -= RequestSave;
        if (Repository != null)
        {
            foreach (PinModel m in Repository.Models)
                m.OnChanged -= OnModelChanged;
        }
    }

    public void Initialize(IPinRepository repo)
    {
        Repository = repo;
        Repository.LoadAll();

        foreach (PinModel m in Repository.Models)
            RegisterInstance(m, _mapPins.SpawnPin(m));

        PinController.AnyDragEnded += RequestSave;
        foreach (PinModel m in Repository.Models)
            m.OnChanged += OnModelChanged;
    }

    public PinModel CreateAt(Vector2 normalized)
    {
        PinModel m = Repository.Add(normalized);
        m.OnChanged += OnModelChanged;

        RegisterInstance(m, _mapPins.SpawnPin(m));
        RequestSave();
        return m;
    }

    public void NotifyEdited(PinModel model)
    {
        RequestSave();
    }

    public bool RemoveAndDestroy(string id)
    {
        bool removed = Repository.Remove(id);
        if (!removed) 
            return false;

        if (_instances.TryGetValue(id, out GameObject go) && go != null)
        {
            _instances.Remove(id);
            Destroy(go);
        }
        else
        {
            _instances.Remove(id);
        }

        RequestSave();
        return true;
    }

    public void OnInstanceDestroyed(string id)
    {
        if (string.IsNullOrEmpty(id)) 
            return;

        _instances.Remove(id);
    }

    public void SaveAllNowSync()
    {
        if (Repository == null) 
            return;

        if (_saveCo != null) 
        {
            StopCoroutine(_saveCo);
            _saveCo = null;
        }

        _saveQueued = false;
        Repository.SaveAllSync();
    }

    public void SaveAllNowAsync()
    {
        if (Repository == null)
            return;

        if (_saveCo != null) 
        { 
            StopCoroutine(_saveCo);
            _saveCo = null; 
        }

        _saveQueued = false;
        StartCoroutine(SaveNowAsyncCo());
    }

    /// <summary>
    /// Полная очистка: удаляет все инстансы пинов, стирает файлы сохранений и перезагружает пустой репозиторий.
    /// </summary>
    public void ClearAllAndDeleteFiles()
    {
        foreach (KeyValuePair<string, GameObject> kv in _instances)
            if (kv.Value != null)
                Destroy(kv.Value);

        _instances.Clear();

        if (Repository != null)
        {
            foreach (PinModel m in Repository.Models)
                m.OnChanged -= OnModelChanged;
        }

        string root = Path.Combine(Application.persistentDataPath, _storageFolder);
        try
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[Pins] Delete saves failed: {ex.Message}");
        }

        Repository = new JsonPinRepository(_storageFolder);
        Repository.LoadAll(); // пусто
        Debug.Log("[Pins] All saves cleared.");
    }

    private void RegisterInstance(PinModel model, GameObject go)
    {
        _instances[model.Id] = go;
        PinLifetime life = go.AddComponent<PinLifetime>();
        life.Init(this, model.Id);
    }

    private void OnModelChanged(PinModel _)
    {
        // во время перетаскивания не сохраняем каждое смещение
        if (PinController.IsAnyDragging)
            return;

        RequestSave(); // сохранение при изменениях вне драга (редактирование деталей и т.п.)
    }

    private void RequestSave()
    {
        if (_saveQueued)
            return;

        _saveQueued = true;
        if (_saveCo != null) StopCoroutine(_saveCo);
        _saveCo = StartCoroutine(SaveAfterDelay());
    }

    private IEnumerator SaveAfterDelay()
    {
        yield return new WaitForSecondsRealtime(_saveDebounceSeconds);
        _saveQueued = false;
        _saveCo = null;

        System.Threading.Tasks.Task t = Repository.SaveAllAsync();
        while (!t.IsCompleted)
            yield return null;
    }

    private IEnumerator SaveNowAsyncCo()
    {
        System.Threading.Tasks.Task t = Repository.SaveAllAsync();
        while (!t.IsCompleted) 
            yield return null;
    }
}

public sealed class PinLifetime : MonoBehaviour
{
    private PinService _svc;
    private string _id;

    public void Init(PinService svc, string id)
    {
        _svc = svc;
        _id = id;
    }

    private void OnDestroy()
    {
        if (_svc != null && gameObject.scene.IsValid())
            _svc.OnInstanceDestroyed(_id);
    }
}
