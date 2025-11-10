// Assets/Feature/MapSystem/View/QuitAppButton.cs
using UnityEngine;
using UnityEngine.UI;

public sealed class QuitAppButton : MonoBehaviour
{
    [SerializeField] private Button _button;

    private void Awake()
    {
        if (_button == null) _button = GetComponent<Button>();
        if (_button != null) _button.onClick.AddListener(Quit);
    }

    private void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
