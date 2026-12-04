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

        [SerializeField] private SistemaRepartos sistemaRepartos;

        private PushPerception _motoDisponible;

        public Transform MotoAsignada { get; private set; }

        private PushPerception _turno;

        private Transform padreAntesDeSubir;
        private PushPerception _repartoTerminado;




        protected override void ModifyGraphs(
            Dictionary<string, BehaviourGraph> graphMap,
            Dictionary<string, PushPerception> pushPerceptionMap)
        {
            if (pushPerceptionMap.TryGetValue("turno", out var turno))
            {
                _turno = turno;
                Debug.Log("Push Perception turno encontrada.");
            }
            else
            {
                Debug.LogError("No se ha encontrado la Push Perception turno.");
            }

            if (pushPerceptionMap.TryGetValue("motoDisponible", out var moto))
            {
                _motoDisponible = moto;
            }

            if (pushPerceptionMap.TryGetValue("comidaLista", out var comida))
                _comidaLista = comida;

            if (pushPerceptionMap.TryGetValue("repartoTerminado", out var reparto))
                _repartoTerminado = reparto;
        }



        public void ActivarTurno()
        {
            Debug.Log("[" + name + "] RECIBIENDO TURNO");

            if (_turno == null)
            {
                Debug.LogError("La Push Perception turno no está asignada.");
                return;
            }

            Debug.Log("ANTES DE DISPARAR TURNO");

            _turno.Fire();

            Debug.Log("DESPUES DE DISPARAR TURNO");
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
            Debug.Log("[" + name + "] FINALIZANDO ATENCION");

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
            Debug.Log("========== COMIDA PREPARADA ==========");
        }

        public Transform ObtenerPuntoRecogida()
        {
            return puntoRecogida;
        }

        public void SubirseAMoto()
        {
            if (MotoAsignada == null)
            {
                Debug.LogError("No hay ninguna moto asignada.");
                return;
            }

            padreAntesDeSubir = transform.parent;

            transform.SetParent(MotoAsignada);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;

            Debug.Log("El repartidor se ha subido a " + MotoAsignada.name);
        }

        public void IniciarReparto()
        {
            sistemaRepartos?.IniciarReparto(this);
        }

        public void BajarseDeMoto()
        {
            transform.SetParent(padreAntesDeSubir, true);
            padreAntesDeSubir = null;
        }

        public void NotificarRepartoTerminado()
        {
            _repartoTerminado?.Fire();
        }
    }
}
