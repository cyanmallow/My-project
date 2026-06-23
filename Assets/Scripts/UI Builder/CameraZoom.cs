using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    [SerializeField]
    private Camera cam;

    [Header("Both Settings")]
    [SerializeField]
    private float smoothTime = 0.3f;
    [SerializeField]
    private float zoomDistance = 2f;
    private bool zooming = false;

    [Header("Zoom Settings")]
    [SerializeField]
    private float targetOrthographicSize = 30f;
    private float ogOrthographicSize;
    private float currentTargetOrthographicSize;
    private float orthographicSizeVelocity = 0f;

    [Header("Dolly Settings")]
    private Vector3 targetPosition;
    private Vector3 ogPosition;
    [SerializeField]
    private Vector3 offset;
    private Vector3 velocity = Vector3.zero;

    private void Start()
    {
        ogPosition = transform.position;
        ogOrthographicSize = cam.orthographicSize;
        currentTargetOrthographicSize = ogOrthographicSize;
        // make the target on the right side of the center of the screen
        offset = -cam.transform.forward * zoomDistance - cam.transform.right * zoomDistance;
    }

    private void LateUpdate()
    {
        if (zooming)
        {
            transform.position = Vector3.SmoothDamp(
                transform.position,
                targetPosition + offset,
                ref velocity,
                smoothTime
                );

            // adjust orthographic size
            cam.orthographicSize = Mathf.SmoothDamp(
                cam.orthographicSize, 
                currentTargetOrthographicSize, 
                ref orthographicSizeVelocity, 
                smoothTime);

            Debug.Log($"Zooming to {targetPosition}, current position: {transform.position}");

            // check if we are close enough to the target position and orthographic size to stop zooming
            if (Vector3.Distance(transform.position, targetPosition) < 0.1f && Mathf.Abs(cam.orthographicSize - currentTargetOrthographicSize) < 0.1f)
            {
                zooming = false;
            }
        }
    }
    public void ZoomIn(Transform target)
    {
        targetPosition = target.position - cam.transform.forward * zoomDistance;
        currentTargetOrthographicSize = targetOrthographicSize;
        zooming = true;
    }

    public void ZoomOut()
    {
        targetPosition = ogPosition;
        currentTargetOrthographicSize = ogOrthographicSize;
        zooming = true;
    }
}

