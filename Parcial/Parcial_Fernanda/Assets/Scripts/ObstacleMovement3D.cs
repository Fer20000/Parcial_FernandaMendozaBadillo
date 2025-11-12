using UnityEngine;

public class ObstacleMovement3D : MonoBehaviour
{
    [Header("Velocidad del movimiento del obstáculo")]
    public float speed = 5f;

    void Update()
    {
        // Mover el obstáculo hacia la izquierda (eje X negativo)
        transform.Translate(Vector3.left * speed * Time.deltaTime, Space.World);

        // Si el obstáculo sale del área visible, destruirlo
        if (transform.position.x < -10f)
        {
            Destroy(gameObject);
        }
    }
}
