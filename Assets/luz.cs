using UnityEngine;

public class EncenderLuzAlAgarrar_OVR : MonoBehaviour
{
    [Header("Luz a encender")]
    public Light luz;

    private OVRGrabbable grabbable;

    private bool estabaAgarrado = false;

    void Start()
    {
        grabbable = GetComponent<OVRGrabbable>();

        if (luz != null)
        {
            luz.enabled = false; // Apagada por defecto
        }
    }

    void Update()
    {
        if (grabbable == null || luz == null) return;

        if (grabbable.isGrabbed && !estabaAgarrado)
        {
            luz.enabled = true;
            estabaAgarrado = true;
        }
        else if (!grabbable.isGrabbed && estabaAgarrado)
        {
            luz.enabled = false;
            estabaAgarrado = false;
        }
    }
}
