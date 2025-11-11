using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(fileName = nameof(PinMovementSettings), menuName = "Settings/" + nameof(PinMovementSettings))]
public class PinMovementSettings : ScriptableObject
{
    [Min(0f)]
    [SerializeField] private float _longPressSeconds = 0.8f;
    [Space]
    [Min(1f)]
    [SerializeField] private float _pressScale = 1.5f;
    [Min(0f)]
    [SerializeField] private float _pressDuration = 0.12f;
    [SerializeField] private Ease _pressEase = Ease.OutQuad;

    public float LongPressSeconds { get => _longPressSeconds; set => _longPressSeconds = value; }
    public float PressScale { get => _pressScale; set => _pressScale = value; }
    public float PressDuration { get => _pressDuration; set => _pressDuration = value; }
    public Ease PressEase { get => _pressEase; set => _pressEase = value; }
}
