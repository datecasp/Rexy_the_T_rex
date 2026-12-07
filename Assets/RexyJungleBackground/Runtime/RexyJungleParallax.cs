using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public class RexyJungleParallax : MonoBehaviour
{
    [Range(0f, 1f)] public float parallaxX = 0.18f;
    [Range(0f, 1f)] public float parallaxY = 0.03f;
    [Min(1f)] public float distanceFromCamera = 50f;

    private Camera targetCamera;
    private Vector3 cameraStart;
    private Vector3 objectStart;

    public void Initialize(Camera cam)
    {
        targetCamera = cam;
        if (targetCamera == null) return;
        cameraStart = targetCamera.transform.position;
        objectStart = transform.position;
        FitToCamera();
    }

    private void OnEnable()
    {
        if (targetCamera == null) targetCamera = Camera.main;
        if (targetCamera != null)
        {
            cameraStart = targetCamera.transform.position;
            objectStart = transform.position;
            FitToCamera();
        }
    }

    private void LateUpdate()
    {
        if (targetCamera == null) targetCamera = Camera.main;
        if (targetCamera == null || !targetCamera.orthographic) return;
        Vector3 delta = targetCamera.transform.position - cameraStart;
        Vector3 p = objectStart;
        p.x += delta.x * parallaxX;
        p.y += delta.y * parallaxY;
        p.z = targetCamera.transform.position.z + distanceFromCamera;
        transform.position = p;
    }

    public void FitToCamera()
    {
        if (targetCamera == null || !targetCamera.orthographic) return;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null) return;
        float viewHeight = targetCamera.orthographicSize * 2f;
        float viewWidth = viewHeight * targetCamera.aspect;
        Vector2 spriteSize = sr.sprite.bounds.size;
        // Fill the camera view in both dimensions; the wide original panorama
        // naturally extends beyond the sides to allow horizontal camera travel.
        float scale = Mathf.Max(viewHeight / spriteSize.y, viewWidth / spriteSize.x);
        transform.localScale = new Vector3(scale, scale, 1f);
    }
}
