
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
        Debug.Log(">>> UPDATE DE TERMINARATENCION");

        if (!finalizado)
        {
            if (repartidor == null)
                return Status.Failure;

            Debug.Log(">>> LLAMANDO A FINALIZAR ATENCION");
            repartidor.FinalizarAtencion();
            finalizado = true;
        }

        return Status.Success;
    }
}
