using System;
using UnityEngine;

public class CursorController : MonoBehaviour
{
    private InteractiveCursorControl controls;
    [SerializeField] private InteractableManager interactableManager;
    [SerializeField] Texture2D interactiveCursorTexture;

    private Cursor interactiveCursor;
    [SerializeField] private Transform newSelectionTransform;
    [SerializeField] private Transform currentSelectionTransform;

    public static Action MakeCursorDefault;
    public static Action MakeCursorInteractive;
    private bool isCursorInteractive = false;

    public float DistanceThreshold;

    private void Awake()
    {
        controls = new InteractiveCursorControl();
        controls.Mouse.Click.performed += ctx => StartedClick();
        controls.Mouse.Click.canceled += ctx => EndedClick();
        MakeCursorDefault += DefaultCursorTexture;
        MakeCursorInteractive += InteractiveCursorTexture;
    }

    private void EndedClick()
    {
        OnClickInteractable();
    }

    private void OnClickInteractable()
    {
        if (newSelectionTransform != null)
        {
            IInteractable interactable =
                newSelectionTransform.gameObject.GetComponent<IInteractable>();
            if (interactable != null) { interactable.OnClickAction(); }
            newSelectionTransform = null;
        }
    }

    private void StartedClick()
    {
        
    }

    private void OnEnable()
    {
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Disable();
    }
    void Start()
    {
        
    }

    void Update()
    {
        FindInteractableWithinDistanceThreshold();
    }

    private void FindInteractableWithinDistanceThreshold()
    {
        newSelectionTransform = null;

        for (int i = 0; i < interactableManager.Interactables.Count; i++)
        {
            // how to make this work with isometric camera? the mouse position is in screen space, but the interactable position is in world space
            // we can convert the interactable position to screen space using the camera,
            // but then we would have to convert it back to world space to get the distance between the mouse and the interactable
            // maybe we just take the
            Vector3 fromMouseToInteractableOffset =
                interactableManager.Interactables[i].position 
                - new Vector3(controls.Mouse.Position.ReadValue<Vector2>().x, controls.Mouse.Position.ReadValue<Vector2>().y, 0);
            float sqrMag = fromMouseToInteractableOffset.sqrMagnitude;
            if (sqrMag <= DistanceThreshold * DistanceThreshold)
            {
                newSelectionTransform = interactableManager.Interactables[i];
                
                if (!isCursorInteractive)
                {
                    InteractiveCursorTexture();
                }
                break;
            }
        }
        if (currentSelectionTransform != newSelectionTransform)
        {
            currentSelectionTransform = newSelectionTransform;
            if (currentSelectionTransform == null)
            {
                DefaultCursorTexture();
            }
        }
    }

    private void InteractiveCursorTexture()
    {
        isCursorInteractive = true;
        // z doesnt matter since the cursor is a 2D texture
        // wait no im doing isometric so z does matter
        // but the cursor is still a 2D texture so z doesnt matter
        Vector2 hotspot = new Vector2(interactiveCursorTexture.width / 2, 0);
        Cursor.SetCursor(interactiveCursorTexture, hotspot, CursorMode.Auto);
    }

    private void DefaultCursorTexture()
    {
        isCursorInteractive = false;
        Cursor.SetCursor(null, default, default);
    }
}
