using UnityEngine;

// Mirar con el ratón en primera persona.
// Va en la CÁMARA (que es hija del Jugador).
public class MouseLook : MonoBehaviour
{
    public Transform playerBody;      // arrastra aquí el objeto "Jugador"
    public float sensitivity = 2f;    // sensibilidad del ratón

    private float xRotation = 0f;     // inclinación arriba/abajo

    void Start()
    {
        LockCursor();
    }

    void Update()
    {
        // ESC suelta el ratón (útil para salir del juego en el editor)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Clic para volver a capturar el ratón
        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
        {
            LockCursor();
        }

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        // Ojo: GetAxis("Mouse X") ya no depende de los FPS, no se multiplica por Time.deltaTime
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        // Arriba/abajo: se inclina solo la cámara, con límite para no dar la vuelta
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -85f, 85f);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Izquierda/derecha: gira todo el cuerpo del jugador
        playerBody.Rotate(Vector3.up * mouseX);
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
