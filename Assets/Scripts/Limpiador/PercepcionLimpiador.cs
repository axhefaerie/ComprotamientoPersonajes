using UnityEngine;

public class PercepcionLimpiador : MonoBehaviour
{
    [SerializeField] private float radio = 4f;
    [SerializeField] private float angulo = 120f;

    public Mesa BuscarMesaSucia(Vector2 direccion)
    {
        foreach (Mesa mesa in Mesa.Todas)
        {
            if (!mesa.Sucia) continue;

            Vector2 haciaMesa = mesa.transform.position - transform.position;
            if (haciaMesa.magnitude <= radio && Vector2.Angle(direccion, haciaMesa) <= angulo / 2f)
                return mesa;
        }
        return null;
    }

}
