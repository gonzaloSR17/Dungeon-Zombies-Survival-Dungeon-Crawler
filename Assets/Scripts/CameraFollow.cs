using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private Transform player;  // Referencia al jugador
    [SerializeField] private float smoothSpeed = 0.125f;  // Velocidad de suavizado
    [SerializeField] private Vector3 offset = new Vector3(0, 2, -10);  // Ajuste de la posición

    private void Start()
    {
        // Busca automáticamente el jugador por su tag
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void LateUpdate()
    {
        if (player == null) return;  // Evita errores si el jugador no está en escena

        // Movimiento suavizado de la cámara hacia el jugador
        Vector3 desiredPosition = player.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}
