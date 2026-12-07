// Todo lo que pueda recibir golpes del hacha (árboles, y más adelante zombis)
// implementa esta interfaz. Así el hacha no necesita saber qué está golpeando.
public interface IDamageable
{
    void TakeDamage(float amount);
}
