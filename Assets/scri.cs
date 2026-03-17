using UnityEngine;

public class ShowInFrontOfPlayer : MonoBehaviour
{
    [Header("Configuración")]
    public float distance = 2f;
    public float height = 0.5f;

    private Transform playerCamera;

    void Start()
    {
        // Buscar la cámara
        playerCamera = Camera.main?.transform;
        if (playerCamera == null)
        {
            GameObject centerEye = GameObject.Find("CenterEyeAnchor");
            if (centerEye != null)
                playerCamera = centerEye.transform;
        }
    }

    void OnEnable()
    {
        // Posicionar delante del jugador cada vez que se activa
        PositionInFrontOfPlayer();
    }

    void PositionInFrontOfPlayer()
    {
        if (playerCamera != null)
        {
            // Posición delante del jugador
            Vector3 targetPosition = playerCamera.position +
                                   playerCamera.forward * distance +
                                   Vector3.up * height;

            transform.position = targetPosition;

            // Mirar hacia el jugador
            transform.LookAt(playerCamera.position);
            transform.Rotate(0, 180, 0); // Corregir orientación
        }
    }
}