using BehaviourAPI.Core;
using BehaviourAPI.UnityToolkit;
using BehaviourAPI.UnityToolkit.Demos;
using UnityEngine;

[System.Serializable]
public class IrMotoAction : UnityAction
{
    private RepartidorRunner repartidor;
    private RepartidorMovement movimiento;
    private bool iniciado;

    protected override void OnSetContext()
    {
        repartidor = context.GameObject.GetComponent<RepartidorRunner>();
        movimiento = context.GameObject.GetComponent<RepartidorMovement>();
        iniciado = false;
    }

    public override void Start()
    {
        iniciado = false;
    }

    public override Status Update()
    {
        if (repartidor == null || movimiento == null)
        {
            Debug.LogError("IrMoto: falta RepartidorRunner o RepartidorMovement.");
            return Status.Failure;
        }

        Transform moto = repartidor.MotoAsignada;

        if (moto == null)
        {
            Debug.LogError("IrMoto: no hay ninguna moto asignada.");
            return Status.Failure;
        }

        if (!iniciado)
        {
            Debug.Log("IrMoto: comenzando movimiento hacia " + moto.name);
            Debug.Log("Posición de la moto: " + moto.position);

            movimiento.SetTarget(moto.position);
            iniciado = true;
        }

        if (movimiento.HasArrived())
        {
            Debug.Log("IrMoto: el repartidor ha llegado a la moto.");
            movimiento.CancelMove();
            return Status.Success;
        }

        return Status.Running;
    }
}