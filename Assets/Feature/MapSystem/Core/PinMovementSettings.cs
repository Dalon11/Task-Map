using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(fileName = "PinMovementSettings", menuName = "SeaSiege/Pins/Movement Settings")]
public sealed class PinMovementSettings : ScriptableObject
{
    [Min(0f)] private float longPressSeconds = 0.80f;
    public bool clampInsideMap = true;
    [Min(0f)] public float clampPaddingPx = 8f;
    public bool snapToGrid = false;
    [Min(1f)] public float gridSizePx = 16f;

    [Min(1f)] public float pressScale = 1.08f;
    [Min(0f)] public float pressDuration = 0.12f;
    public Ease pressEase = Ease.OutQuad;
    [Min(0f)] public float dragStartPunch = 0.06f;
    [Min(0f)] public float dragStartDuration = 0.10f;
    public Ease dragStartEase = Ease.OutCubic;

    public float LongPressSeconds { get => longPressSeconds; set => longPressSeconds = value; }
}
