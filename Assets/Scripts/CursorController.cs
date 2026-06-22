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

        // Loop through all interactables and find the one closest to the cursor within the distance threshold
        // Assuming the cursor's position is represented by the transform of this GameObject
        // You can also use the screen position of the cursor if needed, but here we are using world position for simplicity

        foreach (Transform interactable in interactableManager.Interactables)
        {
            float distance = Vector3.Distance(transform.position, interactable.position);
            if (distance <= DistanceThreshold)
            {
                newSelectionTransform = interactable;
                if (isCursorInteractive == false)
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
        Vector2 hotspot = new Vector2(interactiveCursorTexture.width / 2, 0);
        Cursor.SetCursor(interactiveCursorTexture, hotspot, CursorMode.Auto);
    }

    private void DefaultCursorTexture()
    {
        isCursorInteractive = false;
        Cursor.SetCursor(null, default, default);
    }
}
