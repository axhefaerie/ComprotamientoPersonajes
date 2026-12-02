using System.Collections;
using UnityEngine;
using BehaviourAPI.UnityToolkit.Demos;

public class SistemaPreparacion : MonoBehaviour
{
    [SerializeField] private float tiempoPreparacion = 8f;

    public void PrepararPedido(RepartidorRunner repartidor)
    {
        StartCoroutine(Preparar(repartidor));
    }

    private IEnumerator Preparar(RepartidorRunner repartidor)
    {
        Debug.Log("La cocina está preparando el pedido.");

        yield return new WaitForSeconds(tiempoPreparacion);

        if (repartidor != null)
        {
            Debug.Log("¡Pedido preparado!");
            repartidor.ComidaPreparada();
        }
    }
}

