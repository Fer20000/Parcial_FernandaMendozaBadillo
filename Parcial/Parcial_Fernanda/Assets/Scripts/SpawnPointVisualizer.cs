using UnityEngine;

#if UNITY_EDITOR
[ExecuteAlways] // Dibuja también en modo edición
#endif
public class SpawnAreaVisualizer : MonoBehaviour
{
    public Color gizmoColor = new Color(0, 1, 0, 0.3f); // Verde semitransparente
    public Vector2 size = new Vector2(1, 1); // Tamaño del rectángulo

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawCube(transform.position, new Vector3(size.x, size.y, 0.1f));

#if UNITY_EDITOR
        UnityEditor.Handles.color = Color.white;
        UnityEditor.Handles.Label(transform.position + Vector3.up * (size.y / 2 + 0.2f), gameObject.name);
#endif
    }
}
