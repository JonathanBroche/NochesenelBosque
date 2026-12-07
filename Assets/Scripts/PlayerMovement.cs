using UnityEngine;

// Movimiento del jugador: caminar, correr (Shift) y saltar (Espacio).
// Va en el objeto "Jugador", que debe tener un CharacterController.
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Velocidades")]
    public float walkSpeed = 4f;     // caminar
    public float runSpeed = 7f;      // correr (mantener Shift)

    [Header("Salto y gravedad")]
    public float jumpHeight = 1.2f;  // altura del salto en metros
    public float gravity = -20f;     // negativo: tira hacia abajo

    private CharacterController controller;
    private float verticalVelocity;  // velocidad hacia arriba/abajo

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // 1) Moverse en el plano (adelante/atrás y lados)
        float x = Input.GetAxis("Horizontal");   // A / D
        float z = Input.GetAxis("Vertical");     // W / S
        Vector3 move = transform.right * x + transform.forward * z;
        move = Vector3.ClampMagnitude(move, 1f); // en diagonal no va más rápido

        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        // 2) Gravedad y salto
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;  // pegado al suelo
        }

        if (controller.isGrounded && Input.GetButtonDown("Jump"))
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;

        // 3) Aplicar el movimiento
        Vector3 velocity = move * speed + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }
}
