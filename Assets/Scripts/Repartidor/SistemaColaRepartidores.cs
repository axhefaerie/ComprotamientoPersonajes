
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviourAPI.UnityToolkit.Demos;

public class SistemaColaRepartidores : MonoBehaviour
{
    [Header("Tiempo de espera entre turnos")]
    [SerializeField] private float segundosEspera = 3f;

    private Queue<RepartidorRunner> cola =
        new Queue<RepartidorRunner>();

    private HashSet<RepartidorRunner> registrados =
        new HashSet<RepartidorRunner>();

    private RepartidorRunner atendiendo;
    private Coroutine rutinaCola;

    public void Registrar(RepartidorRunner repartidor)
    {
        if (repartidor == null ||
            !registrados.Add(repartidor))
            return;

        cola.Enqueue(repartidor);

        Debug.Log("Repartidor registrado. En cola: " + cola.Count);

        if (rutinaCola == null)
        {
            rutinaCola = StartCoroutine(ProcesarCola());
        }
    }

    private IEnumerator ProcesarCola()
    {
        while (cola.Count > 0)
        {
            atendiendo = cola.Dequeue();

            if (atendiendo == null)
                continue;

            Debug.Log("Esperando turno para el repartidor.");

            yield return new WaitForSeconds(segundosEspera);

            if (atendiendo != null)
            {
                Debug.Log("¡Turno concedido!");
                atendiendo.ActivarTurno();
            }

            // No atender al siguiente hasta que termine el pedido.
            while (atendiendo != null)
            {
                yield return null;
            }
        }

        rutinaCola = null;
    }

    public void TerminarAtencion(RepartidorRunner repartidor)
    {
        if (repartidor == null || repartidor != atendiendo)
            return;

        registrados.Remove(repartidor);
        atendiendo = null;

        Debug.Log("Turno terminado. Siguiente repartidor.");
    }
}
