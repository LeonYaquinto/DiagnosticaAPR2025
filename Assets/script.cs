using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
public class VRRestartCombo : MonoBehaviour
{
    [Header("Configuración")]
    public float holdTime = 3f;
    [Header("UI Feedback")]
    public Canvas feedbackCanvas;
    public Slider progressBar;
    public TextMeshProUGUI messageText;
    private float currentHoldTime = 0f;
    void Start()
    {
        // Ocultar UI al inicio
        if (feedbackCanvas != null)
            feedbackCanvas.gameObject.SetActive(false);
    }
    void Update()
    {
        if (OVRInput.Get(OVRInput.Button.PrimaryHandTrigger) &&
            OVRInput.Get(OVRInput.Button.SecondaryHandTrigger))
        {
            // Mostrar UI
            if (feedbackCanvas != null && !feedbackCanvas.gameObject.activeSelf)
            {
                feedbackCanvas.gameObject.SetActive(true);
                if (messageText != null)
                    messageText.text = "Manteniendo para reiniciar...";
            }
            currentHoldTime += Time.deltaTime;
            // Actualizar barra de progreso
            if (progressBar != null)
            {
                progressBar.value = currentHoldTime / holdTime;
            }
            // Cambiar mensaje cuando esté cerca
            if (messageText != null && currentHoldTime > holdTime * 0.8f)
            {
                messageText.text = "¡Reiniciando!";
            }
            if (currentHoldTime >= holdTime)
            {
                RestartExperience();
            }
        }
        else
        {
            // Ocultar UI
            if (feedbackCanvas != null)
                feedbackCanvas.gameObject.SetActive(false);
            currentHoldTime = 0f;
        }
    }
    void RestartExperience()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}