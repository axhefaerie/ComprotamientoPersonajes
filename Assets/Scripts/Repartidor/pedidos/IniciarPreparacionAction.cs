using BehaviourAPI.Core;
using BehaviourAPI.UnityToolkit;
using BehaviourAPI.UnityToolkit.Demos;
using UnityEngine;

[System.Serializable]
public class IniciarPreparacionAction : UnityAction
{
    private RepartidorRunner repartidor;
    private bool iniciada;

    protected override void OnSetContext()
    {
        repartidor = context.GameObject.GetComponent<RepartidorRunner>();
        iniciada = false;
    }

    public override Status Update()
    {
        if (!iniciada)
        {
            if (repartidor == null)
                return Status.Failure;

            Debug.Log("========== INICIANDO PREPARACION DEL PEDIDO ==========");

          

            repartidor.IniciarPreparacion();
            iniciada = true;
        }

        return Status.Running;
    }
}