using BehaviourAPI.Core;
using BehaviourAPI.UnityToolkit.GUIDesigner.Runtime;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourAPI.UnityToolkit.Demos
{
    public class RepartidorRunner : EditorBehaviourRunner
    {

        [SerializeField] private SistemaMotos sistemaMotos;
        [SerializeField] private SistemaColaRepartidores sistemaCola;
        [SerializeField] private SistemaPreparacion sistemaPreparacion;
        private PushPerception _comidaLista;

        [SerializeField] private Transform puntoRecogida;

        private PushPerception _motoDisponible;

        public Transform MotoAsignada { get; private set; }

        private PushPerception _turno;




        protected override void ModifyGraphs(
            Dictionary<string, BehaviourGraph> graphMap,
            Dictionary<string, PushPerception> pushPerceptionMap)
        {
            if (pushPerceptionMap.TryGetValue("turno", out var turno))
            {
                _turno = turno;
            }

            if (pushPerceptionMap.TryGetValue("motoDisponible", out var moto))
            {
                _motoDisponible = moto;
            }

            if (pushPerceptionMap.TryGetValue("comidaLista", out var comida))
                _comidaLista = comida;
        }



        public void ActivarTurno()
        {
            _turno?.Fire();
        }

        public void SolicitarMoto()
        {
            sistemaMotos?.SolicitarMoto(this);
        }

        public void RecibirMoto(Transform moto)
        {
            MotoAsignada = moto;
            _motoDisponible?.Fire();
        }

        public void MotoLiberada()
        {
            MotoAsignada = null;
        }

        public void LiberarMoto()
        {
            sistemaMotos?.LiberarMoto(this);
        }

        public void RegistrarEnCola()
        {
            sistemaCola?.Registrar(this);
        }

        public void FinalizarAtencion()
        {
            sistemaCola?.TerminarAtencion(this);
        }

        public void IniciarPreparacion()
        {
            sistemaPreparacion?.PrepararPedido(this);
        }

        public void ComidaPreparada()
        {
            Debug.Log("RepartidorRunner: enviando percepción comidaLista");

            if (_comidaLista == null)
            {
                Debug.LogError("ERROR: La percepción comidaLista no está asignada.");
                return;
            }

            _comidaLista.Fire();
        }

        public Transform ObtenerPuntoRecogida()
        {
            return puntoRecogida;
        }
    }
}
