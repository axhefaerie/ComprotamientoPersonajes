
using System.Collections;
using UnityEngine;
using BehaviourAPI.UnityToolkit.Demos;

public class SistemaRepartos : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private float tiempoMinimo = 20f;
    [SerializeField] private float tiempoMaximo = 45f;

    public void IniciarReparto(RepartidorRunner repartidor)
    {
        if (repartidor == null)
            return;

        StartCoroutine(Reparto(repartidor));
    }

    private IEnumerator Reparto(RepartidorRunner repartidor)
    {
        Transform moto = repartidor.MotoAsignada;

        if (moto == null)
        {
            Debug.LogError("El repartidor no tiene una moto asignada.");
            yield break;
        }

        float tiempo = Random.Range(tiempoMinimo, tiempoMaximo);

        // Guardamos los sprites y sus estados.
        SpriteRenderer[] sprites =
            moto.GetComponentsInChildren<SpriteRenderer>(true);

        bool[] spritesActivos = new bool[sprites.Length];

        for (int i = 0; i < sprites.Length; i++)
        {
            spritesActivos[i] = sprites[i].enabled;
            sprites[i].enabled = false;
        }

        // Guardamos y desactivamos los colisionadores.
        Collider2D[] colisionadores =
            moto.GetComponentsInChildren<Collider2D>(true);

        bool[] colisionadoresActivos = new bool[colisionadores.Length];

        for (int i = 0; i < colisionadores.Length; i++)
        {
            colisionadoresActivos[i] = colisionadores[i].enabled;
            colisionadores[i].enabled = false;
        }

        Debug.Log("Reparto iniciado. Duración: " + tiempo.ToString("F1") + " segundos.");

        yield return new WaitForSeconds(tiempo);

        if (repartidor == null)
            yield break;

        // Restauramos los sprites.
        for (int i = 0; i < sprites.Length; i++)
        {
            if (sprites[i] != null)
                sprites[i].enabled = spritesActivos[i];
        }

        // Restauramos los colisionadores.
        for (int i = 0; i < colisionadores.Length; i++)
        {
            if (colisionadores[i] != null)
                colisionadores[i].enabled = colisionadoresActivos[i];
        }

        // Separamos al repartidor de la moto.
        repartidor.BajarseDeMoto();

        Debug.Log("El repartidor ha regresado del reparto.");

        // Liberamos la moto.
        repartidor.LiberarMoto();

        // Avisamos a la FSM.
        repartidor.NotificarRepartoTerminado();
    }
}
