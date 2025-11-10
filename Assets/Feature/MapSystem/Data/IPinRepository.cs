using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public interface IPinRepository
{
    IReadOnlyList<PinModel> Models { get; }
    void LoadAll();
    Task SaveAllAsync();
    void SaveAllSync();
    PinModel Add(Vector2 normalized);
    bool Remove(string id);
}
