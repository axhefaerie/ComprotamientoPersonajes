
using BehaviourAPI.Core;
using BehaviourAPI.UnityToolkit;
using BehaviourAPI.UnityToolkit.Demos;
using UnityEngine;

[System.Serializable]
public class FinalizarTurnoAction : UnityAction
{
    private RepartidorRunner repartidor;
    private bool finalizado;

    protected override void OnSetContext()
    {
        repartidor = context.GameObject.GetComponent<RepartidorRunner>();

        finalizado = false;
    }
    public override void Start()
    {
        finalizado = false;
    }

    public override Status Update()
    {
        if (!finalizado)
        {
            if (repartidor == null)
                return Status.Failure;

            repartidor.FinalizarAtencion();
            finalizado = true;
        }

        return Status.Success;
    }
}
