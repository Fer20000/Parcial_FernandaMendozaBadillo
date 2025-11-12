using UnityEngine;

public class ObstacleSpawner3D : MonoBehaviour
{
    [Header("Prefabs de Obstáculos (Top, Mid, Down)")]
    public GameObject[] obstaclePrefabs; // 3 tipos de obstáculos

    [Header("Puntos de Spawneo (Top, Mid, Down)")]
    public Transform[] spawnPoints; // 3 puntos en el eje Y

    [Header("Configuración")]
    public float spawnInterval = 2f;
    public float obstacleSpeed = 5f;
    public float spawnDistance = 15f; // Qué tan lejos del jugador aparecen

    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }
    }

    private void SpawnObstacle()
    {
        if (obstaclePrefabs.Length == 0 || spawnPoints.Length == 0)
        {
            Debug.LogWarning("⚠️ Faltan prefabs o puntos de spawn asignados en el inspector.");
            return;
        }

        // Escoge aleatoriamente uno de los tres tipos (Top, Mid, Down)
        int randomIndex = Random.Range(0, obstaclePrefabs.Length);
        Transform spawnPoint = spawnPoints[randomIndex];

        // Crea el obstáculo en la posición correspondiente (más a la derecha)
        Vector3 spawnPos = new Vector3(
            spawnPoint.position.x + spawnDistance,
            spawnPoint.position.y,
            spawnPoint.position.z
        );

        GameObject obstacle = Instantiate(obstaclePrefabs[randomIndex], spawnPos, Quaternion.identity);

        // Si el obstáculo tiene Rigidbody, se mueve hacia la izquierda
        Rigidbody rb = obstacle.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.left * obstacleSpeed;
        }
        else
        {
            // Si no tiene Rigidbody, se moverá con script de movimiento
            ObstacleMovement3D mover = obstacle.GetComponent<ObstacleMovement3D>();
            if (mover == null)
            {
                mover = obstacle.AddComponent<ObstacleMovement3D>();
                mover.speed = obstacleSpeed;
            }
        }

        // Destruye el obstáculo después de unos segundos
        Destroy(obstacle, 10f);
    }
}







