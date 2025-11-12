using UnityEngine;

#if UNITY_EDITOR
[ExecuteAlways] // También se dibuja en modo edición
#endif
public class SpawnAreaVisualizer3D : MonoBehaviour
{
    [Header("Color del área de spawn")]
    public Color gizmoColor = new Color(0, 1, 0, 0.3f); // Verde semitransparente

    [Header("Tamaño del área (ancho, alto, profundidad)")]
    public Vector3 size = new Vector3(1, 1, 1); // Volumen 3D

    private void OnDrawGizmos()
    {
        // Color y cubo del Gizmo
        Gizmos.color = gizmoColor;
        Gizmos.DrawCube(transform.position, size);

#if UNITY_EDITOR
        // Etiqueta visible en la vista de escena
        UnityEditor.Handles.color = Color.white;
        UnityEditor.Handles.Label(
            transform.position + Vector3.up * (size.y / 2 + 0.2f),
            gameObject.name
        );
#endif
    }
}
