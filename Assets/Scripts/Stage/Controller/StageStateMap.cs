using Common.Controller;
using Player.Controller;
using Stage.Model;
using Transition.Controller;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Stage.Controller
{
    public class StageStateMap : IState
    {
        private readonly StageController sC;
        public StageStateMap(StageController sC) => this.sC = sC;

        public void OnEnter()
        {
            StageModel.Instance.Reset();
            PlayerController.Instance.InvokeStop();
            TransitionController.Instance.ChangeScene("Map");
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
          
        }

    }
}