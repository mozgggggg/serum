using UnityEngine;

public class camerazoom : MonoBehaviour
{
    [SerializeField] GameObject plr1;
    [SerializeField] GameObject plr2;

    [Header("Camera Settings")]
    [SerializeField] Camera cam;
    [SerializeField] float minZoom = 5f;
    [SerializeField] float maxZoom = 15f;
    [SerializeField] float zoomPadding = 3f;
    [SerializeField] float smoothSpeed = 5f;

    [Header("Camera Offset")]
    [SerializeField] Vector3 cameraOffset = new Vector3(0f, 2f, -10f);

    Vector3 prevPos;

    float shakeDuration = 0f;
    float shakeTotalDuration = 0f;
    float shakeStrength = 0f;
     void Awake()
    {
        prevPos = transform.position;
    }

    void Start()
    {
        if (cam == null)
            cam = GetComponent<Camera>();
    }

    public void Shake(float duration, float strength)
    {
        Debug.Log("Shake");
        shakeTotalDuration = shakeDuration = duration;
        shakeStrength = strength;
    }

    void LateUpdate()
    {
        if (plr1 == null || plr2 == null || cam == null)
            return;

        // Find midpoint between players
        Vector3 midpoint = (plr1.transform.position + plr2.transform.position) / 2f;

        Vector3 targetPosition = new Vector3(
            midpoint.x + cameraOffset.x,
            midpoint.y + cameraOffset.y,
            cameraOffset.z
        );

        // Smooth camera movement
        Vector3 smoothedPosition = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        // Camera shake
        if (shakeDuration > 0)
        {
            Vector2 shakeOffset = Random.insideUnitCircle * shakeStrength;

            smoothedPosition += new Vector3(
                shakeOffset.x,
                shakeOffset.y,
                0f
            );

            shakeDuration -= Time.deltaTime;
        }

        transform.position = smoothedPosition;

        // Calculate distance between players
        Vector3 difference = plr1.transform.position - plr2.transform.position;

        float distanceX = Mathf.Abs(difference.x);
        float distanceY = Mathf.Abs(difference.y);

        float requiredZoomX = distanceX / (2f * cam.aspect);
        float requiredZoomY = distanceY / 2f;

        float targetZoom = Mathf.Max(requiredZoomX, requiredZoomY) + zoomPadding;

        targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);

        cam.orthographicSize = Mathf.Lerp(
            cam.orthographicSize,
            targetZoom,
            smoothSpeed * Time.deltaTime
        );
    }
}
