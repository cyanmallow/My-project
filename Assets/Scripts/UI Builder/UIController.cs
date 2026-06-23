using System;
using UnityEngine;
using UnityEngine.UIElements;

public class UIController : MonoBehaviour
{
    private Button interactButton;
    private VisualElement panel;
    private Button closeButton;
    [SerializeField] private UIDocument document;
    [SerializeField] private CameraZoom cameraZoom;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactButton = document.rootVisualElement.Q<Button>("Button");
        interactButton.clicked += OnInteractClicked;

        closeButton = document.rootVisualElement.Q<Button>("CloseButton");
        closeButton.clicked += OnCloseClicked;

        panel = document.rootVisualElement.Q<VisualElement>("MainPanel");
        // Hide the panel initially
        HidePanelAndZoomOut();
    }

    private void OnInteractClicked()
    {
        Debug.Log("Interact button clicked!");
        ShowPanel();
    }

    private void OnCloseClicked()
    {
        HidePanelAndZoomOut();
    }

    public void ShowPanel()
    {
        panel.style.display = DisplayStyle.Flex;
        Debug.Log("Panel shown!");
    }
    public void HidePanelAndZoomOut()
    {
        panel.style.display = DisplayStyle.None;
        Debug.Log("Panel hidden!");
        cameraZoom.ZoomOut();
    }
}
