using BehaviourAPI.Core;
using BehaviourAPI.UnityToolkit;
using BehaviourAPI.UnityToolkit.Demos;
using UnityEngine;

[System.Serializable]
public class SolicitarMotoAction : UnityAction
{
    private RepartidorRunner repartidor;
    private bool solicitado;

    protected override void OnSetContext()
    {
        repartidor = context.GameObject.GetComponent<RepartidorRunner>();
        solicitado = false;
    }

    public override void Start()
    {
        solicitado = false;
    }

    public override Status Update()
    {
        if (!solicitado)
        {
            if (repartidor == null)
            {
                return Status.Failure;
            }
            repartidor.SolicitarMoto();
            solicitado = true;
        }
         return repartidor.MotoAsignada != null ? Status.Success : Status.Running;
    }
}
