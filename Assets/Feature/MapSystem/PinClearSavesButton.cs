// Assets/Feature/MapSystem/View/PinClearSavesButton.cs
using UnityEngine;
using UnityEngine.UI;

public sealed class PinClearSavesButton : MonoBehaviour
{
    [SerializeField] private PinService _service;
    [SerializeField] private Button _button;

    private void Awake()
    {
        if (_button == null) _button = GetComponent<Button>();
        if (_service == null) _service = FindObjectOfType<PinService>();
        if (_button != null) _button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        if (_service == null) return;
        _service.ClearAllAndDeleteFiles();
    }
}
