using BehaviourAPI.Core;
using BehaviourAPI.UnityToolkit.GUIDesigner.Runtime;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourAPI.UnityToolkit.Demos
{
    public class RepartidorRunner : EditorBehaviourRunner
    {
        private PushPerception _turno;

        protected override void ModifyGraphs(
            Dictionary<string, BehaviourGraph> graphMap,
            Dictionary<string, PushPerception> pushPerceptionMap)
        {
            if (pushPerceptionMap.TryGetValue("turno", out var turno))
            {
                _turno = turno;
            }
        }

        public void ActivarTurno()
        {
            _turno?.Fire();
        }
    }
}
