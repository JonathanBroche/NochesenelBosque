using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Vida del jugador, barra de vida y pantalla de Game Over.
// Va en el objeto "Jugador".
public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public Slider healthBar;            // arrastra aquí el Slider del Canvas
    public GameObject gameOverPanel;    // arrastra aquí el Panel de Game Over

    private float currentHealth;
    private bool isDead = false;

    void Start()
    {
        Time.timeScale = 1f;            // por si venimos de un reinicio
        currentHealth = maxHealth;
        UpdateBar();

        // El panel empieza oculto (aunque lo dejes activo mientras lo diseñas)
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    // Los zombis llamarán a esta función (semana 3)
    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Max(0f, currentHealth - amount);
        UpdateBar();

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    // El curandero llamará a esta función (semana 5)
    public void Heal(float amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        UpdateBar();
    }

    void UpdateBar()
    {
        if (healthBar != null)
        {
            healthBar.value = currentHealth / maxHealth;   // el Slider va de 0 a 1
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("El jugador murió");

        // Quitar el control al jugador
        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = false;

        MouseLook look = GetComponentInChildren<MouseLook>();
        if (look != null) look.enabled = false;

        // Soltar el ratón para poder hacer clic en el botón
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Mostrar el cartel de Game Over y congelar el juego
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        Time.timeScale = 0f;
    }

    // La llama el botón "Reiniciar" (se conecta en el Inspector)
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // SOLO PARA PROBAR (borrar después): K quita vida, H cura
    void Update()
    {
        if (isDead) return;

        if (Input.GetKeyDown(KeyCode.K)) TakeDamage(10f);
        if (Input.GetKeyDown(KeyCode.H)) Heal(10f);
    }
}