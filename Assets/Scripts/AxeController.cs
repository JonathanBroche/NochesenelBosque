using System.Collections;
using UnityEngine;

// El hacha: clic izquierdo para golpear lo que hay frente al jugador.
// Va en el Jugador (en la mano derecha).
public class AxeController : MonoBehaviour
{
    public Transform axeModel;      // el objeto "Hacha" (hijo del Jugador)
    public float reach = 3f;        // alcance del golpe en metros
    public float damage = 10f;      // daño por golpe
    public float swingTime = 0.4f;  // duración del golpe en segundos

    private bool isSwinging = false;

    void Update()
    {
        // No golpear si el ratón está suelto (menú, game over...)
        if (Cursor.lockState != CursorLockMode.Locked) return;

        if (Input.GetMouseButtonDown(0) && !isSwinging)
        {
            StartCoroutine(Swing());
        }
    }

    IEnumerator Swing()
    {
        isSwinging = true;

        Quaternion start = Quaternion.identity;
        Quaternion end = Quaternion.identity;
        if (axeModel != null)
        {
            start = axeModel.localRotation;
            end = start * Quaternion.Euler(60f, 0f, 0f);   // se inclina hacia delante
        }

        // Bajar el hacha
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / (swingTime * 0.4f);
            if (axeModel != null) axeModel.localRotation = Quaternion.Slerp(start, end, t);
            yield return null;
        }

        // El golpe ocurre cuando el hacha llega abajo
        DoHit();

        // Subir el hacha
        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / (swingTime * 0.6f);
            if (axeModel != null) axeModel.localRotation = Quaternion.Slerp(end, start, t);
            yield return null;
        }

        if (axeModel != null) axeModel.localRotation = start;
        isSwinging = false;
    }

    void DoHit()
    {
        // Rayo invisible desde el centro de la cámara hacia delante
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, reach))
        {
            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }
        }
    }
}
