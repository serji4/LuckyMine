using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Objetivo")]
    [SerializeField] Transform player;

    [Header("Ajustes de Cámara")]
    [SerializeField] float smoothSpeed = 5f;
    [SerializeField] Renderer leftBound;
    [SerializeField] Renderer rightBound;
    [SerializeField] Vector3 offset = new Vector3(0f, 0f, -10f);

    Camera cam;
    float halfWidth;
    float minX;
    float maxX;

    void Awake()
    {
        cam = GetComponent<Camera>();

        // Mitad del ancho visible de la cámara
        halfWidth = cam.orthographicSize * cam.aspect;

        // Limites del centro de la cámara
        minX = leftBound.bounds.max.x + halfWidth;
        maxX = rightBound.bounds.min.x - halfWidth;
    }

    void LateUpdate()
    {
        if (player == null) return;

        Vector3 targetPosition = player.position + offset;

        // Si el hueco entre límites es más estrecho que la cámara, centra
        targetPosition.x = (minX > maxX) ? (minX + maxX) * 0.5f : Mathf.Clamp(targetPosition.x, minX, maxX);

        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }
}