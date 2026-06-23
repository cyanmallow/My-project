using DG.Tweening;
using System;
using UnityEngine;

public class InteractableOpenUI : MonoBehaviour, IInteractable
{
    [SerializeField] private UIController uIController;
    [SerializeField] private CameraZoom cameraZoom;
    public void OnClickAction()
    { 
        if (uIController != null)
        {
            Debug.Log("Interactable clicked!");
            uIController.ShowPanel();
            cameraZoom.ZoomIn(transform);
        }
    }

    private void OnDisable()
    {
        if (uIController != null)
        {
            uIController.HidePanelAndZoomOut();
        }
    }
}
