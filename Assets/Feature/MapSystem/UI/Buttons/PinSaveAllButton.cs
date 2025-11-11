using UnityEngine;
using UnityEngine.UI;

public sealed class PinSaveAllButton : MonoBehaviour
{
    [SerializeField] private PinService _service;
    [SerializeField] private Button _button;
    [SerializeField] private bool _useAsync = true;
    private void Reset()
    {
        _button = GetComponent<Button>();
    }

    private void Awake()
    { 
        if (_button==null)
            _button = GetComponent<Button>(); 

        if (_button!=null) 
            _button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        if (_service==null)
            return;

        if (_useAsync) 
            _service.SaveAllNowAsync(); 

        else
            _service.SaveAllNowSync();
    }
}
