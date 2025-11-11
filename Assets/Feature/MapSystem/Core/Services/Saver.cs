using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class Saver
{
    private readonly MonoBehaviour _host;
    private bool _queued;
    private Coroutine _saveCoroutine;
    private readonly WaitForSecondsRealtime _delay;

    private event Func<Task> onSaveAsync;

    public Saver(MonoBehaviour host, Func<Task> saveAsync, float seconds)
    {
        _host = host;
        onSaveAsync = saveAsync;
        _delay = new WaitForSecondsRealtime(Mathf.Max(0.01f, seconds));
    }

    public void Request()
    {
        if (_queued)
            return;

        _queued = true;
        if (_saveCoroutine != null)
            _host.StopCoroutine(_saveCoroutine);

        _saveCoroutine = _host.StartCoroutine(SaveAfterDelay());
    }

    public void SaveNowAsync()
    {
        if (_saveCoroutine != null)
        {
            _host.StopCoroutine(_saveCoroutine);
            _saveCoroutine = null;
        }

        _queued = false;
        _host.StartCoroutine(SaveNowAsyncCoroutine());
    }

    private IEnumerator SaveAfterDelay()
    {
        yield return _delay;
        _queued = false;
        _saveCoroutine = null;
        Task task = onSaveAsync?.Invoke();
        while (!task.IsCompleted)
            yield return null;
    }

    private IEnumerator SaveNowAsyncCoroutine()
    {
        Task task = onSaveAsync?.Invoke();
        while (!task.IsCompleted)
            yield return null;
    }
}
