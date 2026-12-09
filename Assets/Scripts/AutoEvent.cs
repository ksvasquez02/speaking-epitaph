using Epitaph.DialogueSystem;
using UnityEngine;
using UnityEngine.Events;

public class AutoEvent : MonoBehaviour
{
    public float delay = 0;
    public UnityEvent<LineEventData> autoEvent;

    private void Start()
    {
        if (autoEvent == null) return;
        if (delay > 0)
        {
            Invoke(nameof(RunEvent), delay);
            return;
        }
        RunEvent();
    }

    public void RunEvent()
    {
        LineEventData data = new();
        autoEvent.Invoke(data);
    }
}
