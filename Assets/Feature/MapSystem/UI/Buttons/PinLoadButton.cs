using UnityEngine;

public class PinLoadButton : BaseButton
{
    [SerializeField] private PinService _service;

    protected override void Awake()
    {
        base.Awake();
        if (_service == null)
            _service = FindObjectOfType<PinService>();
    }

    protected override void OnClick() => _service.LoadAllAndDeleteFiles();
}
