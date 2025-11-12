using UnityEngine;

public class ObstacleMover3D : MonoBehaviour
{
    [Header("Velocidad del obstáculo")]
    public float speed = 5f;

    [Header("Límite para destruir el obstáculo")]
    public float destroyZ = -10f; // posición Z en la que se destruye

    void Update()
    {
        // Mover el obstáculo hacia atrás (en dirección negativa de Z)
        transform.Translate(Vector3.back * speed * Time.deltaTime, Space.World);

        // Destruir si pasa el límite
        if (transform.position.z < destroyZ)
        {
            Destroy(gameObject);
        }
    }
}



