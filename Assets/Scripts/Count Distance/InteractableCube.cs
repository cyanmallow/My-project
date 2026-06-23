using System;
using UnityEngine;

public class InteractableCube : MonoBehaviour, IInteractable
{
    public static Action OnClickCubeFloat;
    public void OnClickAction()
    {
        Debug.Log("Cube clicked!");
        // Invoke the OnClickCubeFloat event
        // to notify subscribers that the cube has been clicked
        OnClickCubeFloat?.Invoke();
    }

    private void Start()
    {
        InteractableManager.AddToInteractablesEvent.Invoke(transform);
    }
    //void OnEnable()
    //{
    //    InteractableManager.AddToInteractablesEvent.Invoke(transform);
    //}

    private void OnDisable()
    {
        InteractableManager.RemoveFromInteractablesEvent.Invoke(transform);
    }
}
