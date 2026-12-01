using UnityEngine;
using UnityEngine.Events;

public class Inetractable : MonoBehaviour
{
    public MissionBoard missionBoard;

    public UnityEvent onInteract;

    public void Interact()
    {
        onInteract.Invoke();
    }
}
