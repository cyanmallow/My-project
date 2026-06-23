using UnityEngine;
using System;
using System.Collections.Generic;

public class InteractableManager : MonoBehaviour
{
    [SerializeField]
    private List<Transform> interactables;
    public List<Transform> Interactables
    {
        get  => interactables;
    }

    private Camera mainCamera;

    public static Action<Transform> AddToInteractablesEvent;
    public static Action<Transform> RemoveFromInteractablesEvent;

    private void AddToInteractables(Transform interactable)
    {
        if (!interactables.Contains(interactable))
        {
            interactables.Add(interactable);
        }
    }

    private void RemoveFromInteractables(Transform interactable)
    {
        if (interactables.Contains(interactable))
        {
            interactables.Remove(interactable);
        }
    }

    private void Awake()
    {
        AddToInteractablesEvent += AddToInteractables;
        RemoveFromInteractablesEvent += RemoveFromInteractables;
    }

    void Start()
    {
        mainCamera = Camera.main;
        AllChidrenWorldToScreenPoint();
    }

    private void AllChidrenWorldToScreenPoint()
    {
        foreach (Transform child in transform)
        {
            // Convert the world position of the child to screen coordinates
            // This will give you the screen position of the child object
            // You can use this screen position for various purposes, such as UI interactions or debugging
            // Example: Log the screen position of each child
            Vector3 screenPos = mainCamera.WorldToScreenPoint(child.position);
            child.localScale = Vector3.one * 100;
            Debug.Log($"Child: {child.name}, Screen Position: {screenPos}");
        }
    }
}
