using UnityEngine;
using UnityEngine.XR;

public class SimpleCanvasLightCycler : MonoBehaviour
{
    [Header("Canvas Configuration")]
    [SerializeField] private Canvas[] canvasArray = new Canvas[8];

    [Header("Light Configuration")]
    [SerializeField] private Light[] lightArray = new Light[8];

    [Header("Controller Settings")]
    public XRNode controllerNode = XRNode.RightHand;

    [Header("Settings")]
    [SerializeField] private bool startWithFirstCanvas = true;
    [SerializeField] private bool allowLoop = true;
    [SerializeField] private bool turnOffOtherLights = true;

    [Header("Rotation Settings")]
    [SerializeField] private bool enableCanvasRotation = true;
    [SerializeField] private float rotationSpeed = 2f;

    private InputDevice controller;
    private bool wasPressed = false;
    private int currentCanvasIndex = -1;
    private Camera playerCamera;

    private void Start()
    {
        // Validar arrays
        if (canvasArray.Length != lightArray.Length)
        {
            Debug.LogWarning("El número de Canvas y Luces debe ser igual!");
        }

        // Buscar la cámara principal (puede ser la cámara XR o la cámara principal)
        playerCamera = Camera.main;
        if (playerCamera == null)
        {
            // En XR, buscar la cámara del centro de los ojos
            playerCamera = FindObjectOfType<Camera>();
        }

        // Desactivar todo al inicio
        DeactivateAllCanvasAndLights();

        // Activar el primero si está configurado
        if (startWithFirstCanvas && canvasArray.Length > 0)
        {
            ShowCanvasWithLight(0);
        }
    }

    private void Update()
    {
        // Obtener el controlador
        if (!controller.isValid)
        {
            controller = InputDevices.GetDeviceAtXRNode(controllerNode);
        }

        if (controller.isValid)
        {
            // Verificar si se presionó el botón A
            bool isPressed;
            if (controller.TryGetFeatureValue(CommonUsages.primaryButton, out isPressed))
            {
                // Detectar cuando se presiona (flanco ascendente)
                if (isPressed && !wasPressed)
                {
                    CycleToNextCanvas();
                }
                wasPressed = isPressed;
            }
        }

        // Rotar canvas activo hacia la cámara (ahora incluye el primero)
        if (enableCanvasRotation && currentCanvasIndex >= 0 && currentCanvasIndex < canvasArray.Length)
        {
            RotateCanvasTowardsCamera(currentCanvasIndex);
        }
    }

    private void RotateCanvasTowardsCamera(int canvasIndex)
    {
        if (playerCamera == null || canvasArray[canvasIndex] == null) return;

        Canvas canvas = canvasArray[canvasIndex];

        // Guardar la posición original para evitar que se mueva
        Vector3 originalPosition = canvas.transform.position;

        Vector3 directionToCamera = playerCamera.transform.position - canvas.transform.position;

        if (directionToCamera != Vector3.zero)
        {
            // Usar LookRotation para obtener la rotación correcta hacia la cámara
            Quaternion targetRotation = Quaternion.LookRotation(directionToCamera, Vector3.up);

            canvas.transform.rotation = Quaternion.Slerp(
                canvas.transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            // Asegurar que la posición no cambie
            canvas.transform.position = originalPosition;
        }
    }

    private void CycleToNextCanvas()
    {
        if (canvasArray.Length == 0) return;

        // Calcular el siguiente índice
        int nextIndex = currentCanvasIndex + 1;

        // Si llegamos al final
        if (nextIndex >= canvasArray.Length)
        {
            if (allowLoop)
            {
                nextIndex = 0; // Volver al primero
            }
            else
            {
                return; // No hacer nada si ya estamos en el último
            }
        }

        ShowCanvasWithLight(nextIndex);
    }

    private void ShowCanvasWithLight(int index)
    {
        if (index < 0 || index >= canvasArray.Length) return;

        // Desactivar todos los canvas y luces
        if (turnOffOtherLights)
        {
            DeactivateAllCanvasAndLights();
        }
        else
        {
            DeactivateAllCanvas();
        }

        // Activar el canvas seleccionado
        if (canvasArray[index] != null)
        {
            canvasArray[index].gameObject.SetActive(true);

            // Hacer rotación inicial hacia la cámara para todos los canvas
            if (enableCanvasRotation && playerCamera != null)
            {
                Vector3 directionToCamera = playerCamera.transform.position - canvasArray[index].transform.position;

                if (directionToCamera != Vector3.zero)
                {
                    // Usar LookRotation para obtener la rotación correcta hacia la cámara
                    Quaternion targetRotation = Quaternion.LookRotation(directionToCamera, Vector3.up);
                    canvasArray[index].transform.rotation = targetRotation;
                }
            }
        }

        // Activar la luz asociada
        if (lightArray[index] != null)
        {
            lightArray[index].enabled = true;
        }

        currentCanvasIndex = index;

        // Debug info
        string canvasName = canvasArray[index] != null ? canvasArray[index].name : "NULL";
        string lightName = lightArray[index] != null ? lightArray[index].name : "NULL";
        Debug.Log($"Canvas {index + 1}/{canvasArray.Length}: {canvasName} | Luz: {lightName}");
    }

    private void DeactivateAllCanvas()
    {
        for (int i = 0; i < canvasArray.Length; i++)
        {
            if (canvasArray[i] != null)
            {
                canvasArray[i].gameObject.SetActive(false);
            }
        }
    }

    private void DeactivateAllLights()
    {
        for (int i = 0; i < lightArray.Length; i++)
        {
            if (lightArray[i] != null)
            {
                lightArray[i].enabled = false;
            }
        }
    }

    private void DeactivateAllCanvasAndLights()
    {
        DeactivateAllCanvas();
        DeactivateAllLights();
        currentCanvasIndex = -1;
    }
}