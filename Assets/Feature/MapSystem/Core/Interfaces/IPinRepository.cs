using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public interface IPinRepository
{
    public IReadOnlyList<PinModel> Models { get; }
    public void LoadAll();
    public Task SaveAllAsync();
    public Task SaveOneAsync(PinModel model);
    public Task SaveDeleteAsync(string id);
    public PinModel Add(Vector2 normalized);
    public bool Remove(string id);
}
