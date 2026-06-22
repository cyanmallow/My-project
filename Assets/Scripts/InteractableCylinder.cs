using System;
using UnityEngine;

public class InteractableCylinder : MonoBehaviour, IInteractable
{
    // current script should only fire the interaction with the cylinder 
    // another script will have the interaction
    public static Action OnClickCylinderFloat;
    public void OnClickAction()
    {
        Debug.Log("Cylinder clicked!");
        // Invoke the OnClickCylinderFloat event
        // to notify subscribers that the cylinder has been clicked
        OnClickCylinderFloat?.Invoke();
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
