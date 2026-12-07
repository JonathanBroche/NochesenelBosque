using UnityEngine;
using TMPro;

// Recursos del jugador (por ahora solo madera).
// Va en el objeto "Jugador".
public class PlayerInventory : MonoBehaviour
{
    // "Instance" permite que otros scripts encuentren al inventario fácilmente
    public static PlayerInventory Instance;

    public TMP_Text woodText;    // arrastra aquí el texto "Madera" del Canvas
    public int wood = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddWood(int amount)
    {
        wood += amount;
        UpdateUI();
    }

    // Devuelve true si había suficiente madera (para fabricar el arco, semana 5)
    public bool SpendWood(int amount)
    {
        if (wood < amount)
        {
            return false;
        }

        wood -= amount;
        UpdateUI();
        return true;
    }

    void UpdateUI()
    {
        if (woodText != null)
        {
            woodText.text = "Madera: " + wood;
        }
    }
}
