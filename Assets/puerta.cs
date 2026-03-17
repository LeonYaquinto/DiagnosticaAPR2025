using UnityEngine;
using UnityEngine.XR;
using System.Collections;

public class PuertaCorredizaController : MonoBehaviour
{
    [Header("Configuración de la Puerta")]
    public float distanciaMovimiento = 2.0f; // Distancia que se desplaza la puerta
    public float velocidadAnimacion = 2.0f; // Velocidad de la animación
    public AnimationCurve curvaAnimacion = AnimationCurve.EaseInOut(0, 0, 1, 1); // Curva suave

    [Header("Configuración del Control")]
    public XRNode controllerNode = XRNode.RightHand; // Controlador a usar

    [Header("Configuración de Audio (Opcional)")]
    public AudioSource audioSource;
    public AudioClip sonidoAbrir;
    public AudioClip sonidoCerrar;

    private InputDevice controller;
    private bool botonBPresionadoAnterior = false;
    private bool puertaAbierta = false;
    private bool animandose = false;

    private Vector3 posicionCerrada;
    private Vector3 posicionAbierta;

    void Start()
    {
        // Guardar la posición inicial como posición cerrada
        posicionCerrada = transform.position;

        // Calcular la posición abierta (hacia la izquierda en Z local)
        posicionAbierta = posicionCerrada - (transform.right * distanciaMovimiento);

        // Obtener el dispositivo del controlador
        controller = InputDevices.GetDeviceAtXRNode(controllerNode);
    }

    void Update()
    {
        // Verificar si el controlador está conectado
        if (!controller.isValid)
        {
            controller = InputDevices.GetDeviceAtXRNode(controllerNode);
            return;
        }

        // No procesar input si está animándose
        if (animandose) return;

        // Detectar el botón B
        bool botonBPresionado = false;
        controller.TryGetFeatureValue(CommonUsages.secondaryButton, out botonBPresionado);

        // Detectar pulsación (solo cuando se presiona, no mientras se mantiene)
        if (botonBPresionado && !botonBPresionadoAnterior)
        {
            TogglePuerta();
        }

        botonBPresionadoAnterior = botonBPresionado;
    }

    void TogglePuerta()
    {
        if (puertaAbierta)
        {
            // Cerrar puerta
            StartCoroutine(AnimarPuerta(posicionAbierta, posicionCerrada, false));
        }
        else
        {
            // Abrir puerta
            StartCoroutine(AnimarPuerta(posicionCerrada, posicionAbierta, true));
        }

        puertaAbierta = !puertaAbierta;
    }

    IEnumerator AnimarPuerta(Vector3 posicionInicial, Vector3 posicionFinal, bool abriendo)
    {
        animandose = true;

        // Reproducir sonido si está configurado
        if (audioSource != null)
        {
            AudioClip sonido = abriendo ? sonidoAbrir : sonidoCerrar;
            if (sonido != null)
            {
                audioSource.PlayOneShot(sonido);
            }
        }

        float tiempoTranscurrido = 0f;
        float duracionAnimacion = distanciaMovimiento / velocidadAnimacion;

        while (tiempoTranscurrido < duracionAnimacion)
        {
            tiempoTranscurrido += Time.deltaTime;
            float progreso = tiempoTranscurrido / duracionAnimacion;

            // Aplicar la curva de animación para movimiento suave
            float progresoSuave = curvaAnimacion.Evaluate(progreso);

            // Interpolar la posición
            transform.position = Vector3.Lerp(posicionInicial, posicionFinal, progresoSuave);

            yield return null;
        }

        // Asegurar que termine exactamente en la posición final
        transform.position = posicionFinal;
        animandose = false;
    }

    // Método público para abrir/cerrar desde código si es necesario
    public void AbrirPuerta()
    {
        if (!puertaAbierta && !animandose)
        {
            TogglePuerta();
        }
    }

    public void CerrarPuerta()
    {
        if (puertaAbierta && !animandose)
        {
            TogglePuerta();
        }
    }

    // Método para resetear la puerta a su posición inicial
    public void ResetearPuerta()
    {
        StopAllCoroutines();
        transform.position = posicionCerrada;
        puertaAbierta = false;
        animandose = false;
    }

    // Visualización en el editor para ver las posiciones
    void OnDrawGizmosSelected()
    {
        if (Application.isPlaying)
        {
            // Mostrar posición cerrada en verde
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(posicionCerrada, Vector3.one * 0.1f);

            // Mostrar posición abierta en rojo
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(posicionAbierta, Vector3.one * 0.1f);

            // Línea entre las dos posiciones
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(posicionCerrada, posicionAbierta);
        }
        else
        {
            // En modo editor, mostrar preview de la posición abierta
            Vector3 posPreview = transform.position - (transform.right * distanciaMovimiento);
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(posPreview, Vector3.one * 0.1f);
            Gizmos.DrawLine(transform.position, posPreview);
        }
    }
}