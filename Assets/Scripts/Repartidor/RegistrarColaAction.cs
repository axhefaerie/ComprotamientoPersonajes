
using BehaviourAPI.Core;
using BehaviourAPI.UnityToolkit;
using BehaviourAPI.UnityToolkit.Demos;

[System.Serializable]
public class RegistrarColaAction : UnityAction
{
    private RepartidorRunner repartidor;
    private bool registrado;

    protected override void OnSetContext()
    {
        repartidor =
            context.GameObject.GetComponent<RepartidorRunner>();

        registrado = false;
    }

    public override Status Update()
    {
        if (!registrado)
        {
            if (repartidor == null)
                return Status.Failure;

            repartidor.RegistrarEnCola();
            registrado = true;
        }

        return Status.Running;
    }
}

