using UnityEngine;

public class FondoMovil : MonoBehaviour
{
    public float velocidad = 0.5f; // Velocidad del movimiento
    private Renderer fondoRenderer;

    void Start()
    {
        fondoRenderer = GetComponent<Renderer>();
    }

    void Update()
    {
        // Calcula el desplazamiento en el eje X
        float offset = Time.time * velocidad;
        // Aplica el desplazamiento al material del fondo
        fondoRenderer.material.mainTextureOffset = new Vector2(offset, 0);
    }
}