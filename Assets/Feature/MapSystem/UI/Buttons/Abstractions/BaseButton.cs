using UnityEngine;
using UnityEngine.UI;

public abstract class BaseButton : MonoBehaviour
{
    [SerializeField] protected Button _button;

    protected virtual void Awake()
    {
        if (_button == null)
            _button = GetComponent<Button>();

        if (_button != null)
            _button.onClick.AddListener(OnClick);
    }

    protected virtual void OnDestroy() => _button.onClick.RemoveAllListeners();

    protected virtual void OnClick()
    {
    }
}
