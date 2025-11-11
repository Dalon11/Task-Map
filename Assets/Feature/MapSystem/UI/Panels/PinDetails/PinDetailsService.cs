using UnityEngine;

public sealed class PinDetailsService : MonoBehaviour
{
    public static PinDetailsService Instance { get; private set; }
    [SerializeField] private PinDetailsPanel _panel;

    private void Awake()
    {
        Instance = this;
        if (_panel!=null) 
            _panel.HideImmediate();
    }

    public void Open(PinModel model)
    {
        if (_panel!=null) 
            _panel.Show(model);
    }

    public void Close()
    { 
        if (_panel!=null)
            _panel.HideImmediate(); 
    }
}
