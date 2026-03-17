using UnityEngine;

public class ReposicionarConBotonX : MonoBehaviour
{
    public GameObject objetoAReposicionar;
    public float distanciaFrontal = 1.0f;
    public float tiempoNecesario = 2.0f;

    private float tiempoPresionado = 0f;
    private Transform camaraTransform;

    void Start()
    {
        if (Camera.main != null)
            camaraTransform = Camera.main.transform;
        else
            Debug.LogWarning("No se encontró la cámara principal.");
    }

    void Update()
    {
        // Botón X (control izquierdo)
        if (OVRInput.Get(OVRInput.Button.Three))
        {
            tiempoPresionado += Time.deltaTime;

            if (tiempoPresionado >= tiempoNecesario)
            {
                Reposicionar();
                tiempoPresionado = 0f;
            }
        }
        else
        {
            tiempoPresionado = 0f;
        }
    }

    void Reposicionar()
    {
        if (objetoAReposicionar != null && camaraTransform != null)
        {
            Vector3 direccion = camaraTransform.forward;
            direccion.y = 0; // Ignoramos inclinación vertical

            Vector3 posicionActual = objetoAReposicionar.transform.position;
            Vector3 nuevaPosicion = camaraTransform.position + direccion.normalized * distanciaFrontal;

            // Mantenemos el Y original
            nuevaPosicion.y = posicionActual.y;

            objetoAReposicionar.transform.position = nuevaPosicion;
            objetoAReposicionar.transform.rotation = Quaternion.LookRotation(direccion);

            Debug.Log("Objeto reposicionado frente a la cámara, manteniendo eje Y.");
        }
    }
}
