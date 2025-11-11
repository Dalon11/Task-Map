using UnityEngine;

[CreateAssetMenu(fileName = nameof(MapViewSettings), menuName = "Settings/" + nameof(MapViewSettings))]
public class MapViewSettings : ScriptableObject
{
    [SerializeField] private float _zoomSpeed = 0.5f;
    [SerializeField] private float _minZoom = 1f;
    [SerializeField] private float _maxZoom = 5f;
    [SerializeField] private float _zoomAnim = 0.25f;

    public float ZoomSpeed => _zoomSpeed;
    public float MinZoom => _minZoom;
    public float MaxZoom => _maxZoom;
    public float ZoomAnim => _zoomAnim;
}
