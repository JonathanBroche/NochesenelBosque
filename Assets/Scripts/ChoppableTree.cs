using System.Collections;
using UnityEngine;

// Un árbol que se puede talar con el hacha.
// Va en el objeto RAÍZ del árbol (el que tiene el pivote en la base).
public class ChoppableTree : MonoBehaviour, IDamageable
{
    public float health = 30f;      // con 10 de daño del hacha: 3 golpes
    public int woodAmount = 3;      // madera que da al caer
    public float fallTime = 1.2f;   // segundos que tarda en caer

    private bool isFalling = false;

    public void TakeDamage(float amount)
    {
        if (isFalling) return;

        health -= amount;

        if (health <= 0f)
        {
            isFalling = true;

            // El jugador recibe la madera
            if (PlayerInventory.Instance != null)
            {
                PlayerInventory.Instance.AddWood(woodAmount);
            }

            // Quitar los colliders para que no estorbe mientras cae
            foreach (Collider c in GetComponentsInChildren<Collider>())
            {
                c.enabled = false;
            }

            StartCoroutine(Fall());
        }
    }

    IEnumerator Fall()
    {
        // El árbol cae alejándose del jugador
        Vector3 away = transform.forward;
        if (PlayerInventory.Instance != null)
        {
            away = transform.position - PlayerInventory.Instance.transform.position;
        }
        away.y = 0f;
        away.Normalize();

        Vector3 axis = Vector3.Cross(Vector3.up, away);   // eje sobre el que gira
        Quaternion startRotation = transform.rotation;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / fallTime;
            float angle = Mathf.Lerp(0f, 85f, t * t);     // cae cada vez más rápido
            transform.rotation = Quaternion.AngleAxis(angle, axis) * startRotation;
            yield return null;
        }

        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
    }
}
