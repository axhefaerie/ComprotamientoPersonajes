
using System.Collections.Generic;
using UnityEngine;
using BehaviourAPI.UnityToolkit.Demos;

public class SistemaMotos : MonoBehaviour
{
    [Header("Motos disponibles")]
    [SerializeField] private Transform[] motos;

    private bool[] ocupadas;

    private readonly Queue<RepartidorRunner> cola =
        new Queue<RepartidorRunner>();

    private readonly HashSet<RepartidorRunner> esperando =
        new HashSet<RepartidorRunner>();

    private readonly Dictionary<RepartidorRunner, int> asignaciones =
        new Dictionary<RepartidorRunner, int>();

    private void Awake()
    {
        ocupadas = new bool[motos.Length];
    }

    public void SolicitarMoto(RepartidorRunner repartidor)
    {
        Debug.Log("[MOTOS] SolicitarMoto: " + repartidor.name);
        if (repartidor == null ||
            asignaciones.ContainsKey(repartidor) ||
            esperando.Contains(repartidor))
            return;

        int indice = BuscarMotoLibre();

        if (indice >= 0)
        {
            AsignarMoto(repartidor, indice);
        }
        else
        {
            cola.Enqueue(repartidor);
            esperando.Add(repartidor);
            Debug.Log("Repartidor esperando una moto.");
        }
    }

    public void LiberarMoto(RepartidorRunner repartidor)
    {
        if (repartidor == null ||
            !asignaciones.TryGetValue(repartidor, out int indice))
            return;

        ocupadas[indice] = false;
        asignaciones.Remove(repartidor);

        repartidor.MotoLiberada();

        Debug.Log("Moto liberada.");

        EntregarSiguienteMoto();
    }

    private int BuscarMotoLibre()
    {
        for (int i = 0; i < ocupadas.Length; i++)
        {
            if (motos[i] != null && !ocupadas[i])
                return i;
        }

        return -1;
    }

    private void AsignarMoto(RepartidorRunner repartidor, int indice)
    {
        Debug.Log("[MOTOS] SolicitarMoto: " + repartidor.name);
        ocupadas[indice] = true;
        asignaciones[repartidor] = indice;

        repartidor.RecibirMoto(motos[indice]);

        Debug.Log("Moto asignada: " + motos[indice].name);
    }

    private void EntregarSiguienteMoto()
    {
        while (cola.Count > 0)
        {
            RepartidorRunner siguiente = cola.Dequeue();
            esperando.Remove(siguiente);

            if (siguiente == null)
                continue;

            AsignarMoto(siguiente, BuscarMotoLibre());
            return;
        }
    }
}
