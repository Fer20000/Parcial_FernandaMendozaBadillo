using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para reiniciar la escena

public class PlayerController3D : MonoBehaviour
{
    [Header("Movimiento del Jugador")]
    public float jumpForce = 7f;
    public float crouchScaleY = 0.4f; // Cuánto se encoge (0.4 = 40% de su altura original)
    public float crouchSpeed = 10f;   // Qué tan rápido se interpola al agacharse

    private Rigidbody rb;
    private bool isGrounded = true;
    private bool isCrouching = false;
    private Vector3 originalScale;
    private Vector3 crouchScale;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("El objeto no tiene Rigidbody asignado.");
            return;
        }

        rb.freezeRotation = true; // evita que el cubo se voltee al chocar
        originalScale = transform.localScale;
        crouchScale = new Vector3(originalScale.x, originalScale.y * crouchScaleY, originalScale.z);
    }

    void Update()
    {
        // --- SALTO ---
        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded && !isCrouching)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            isGrounded = false;
        }

        // --- AGACHARSE ---
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            isCrouching = true;
            transform.localScale = Vector3.Lerp(transform.localScale, crouchScale, Time.deltaTime * crouchSpeed);
        }
        else
        {
            isCrouching = false;
            transform.localScale = Vector3.Lerp(transform.localScale, originalScale, Time.deltaTime * crouchSpeed);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Detectar suelo
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        // Reiniciar si toca un obstáculo
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("💀 GAME OVER — Reiniciando escena...");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}



