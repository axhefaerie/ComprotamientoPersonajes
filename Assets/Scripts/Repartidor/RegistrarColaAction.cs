using BehaviourAPI.Core;
using BehaviourAPI.UnityToolkit;
using BehaviourAPI.UnityToolkit.Demos;
using UnityEngine;

[System.Serializable]
public class RegistrarColaAction : UnityAction
{
    private RepartidorRunner repartidor;

    protected override void OnSetContext()
    {
        repartidor = context.GameObject.GetComponent<RepartidorRunner>();
    }

    public override Status Update()
    {
        if (repartidor == null)
            return Status.Failure;

        Debug.Log("REGISTRAR COLA: Update ejecutado");

        repartidor.RegistrarEnCola();

        return Status.Running;
    }
}