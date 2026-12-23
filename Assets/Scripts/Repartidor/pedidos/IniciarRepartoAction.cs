
using BehaviourAPI.Core;
using BehaviourAPI.UnityToolkit;
using BehaviourAPI.UnityToolkit.Demos;
using UnityEngine;

[System.Serializable]
public class IniciarRepartoAction : UnityAction
{
    private RepartidorRunner repartidor;
    private bool iniciado;

    protected override void OnSetContext()
    {
        repartidor = context.GameObject.GetComponent<RepartidorRunner>();
        iniciado = false;
    }

    public override void Start()
    {
        iniciado = false;
    }

    public override Status Update()
    {
        if (repartidor == null)
            return Status.Failure;

        if (!iniciado)
        {
            repartidor.IniciarReparto();
            iniciado = true;
        }

        return Status.Running;
    }
}
