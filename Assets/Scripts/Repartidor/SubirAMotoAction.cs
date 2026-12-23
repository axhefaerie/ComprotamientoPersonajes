using BehaviourAPI.Core;
using BehaviourAPI.UnityToolkit;
using BehaviourAPI.UnityToolkit.Demos;
using UnityEngine;

[System.Serializable]
public class SubirAMotoAction : UnityAction
{
    private RepartidorRunner repartidor;
    private bool subido;

    protected override void OnSetContext()
    {
        repartidor = context.GameObject.GetComponent<RepartidorRunner>();
        subido = false;
    }

    public override void Start()
    {
        subido = false;
    }

    public override Status Update()
    {
        if (repartidor == null)
            return Status.Failure;

        if (!subido)
        {
            repartidor.SubirseAMoto();
            subido = true;
        }

        return Status.Success;
    }
}