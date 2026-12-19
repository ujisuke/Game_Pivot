using Common.Controller;
using Player.Controller;
using Stage.Model;
using Transition.Controller;
using UnityEngine;

namespace Stage.Controller
{
    public class StageStateTransition : IState
    {
        private readonly StageController sC;


        public StageStateTransition(StageController sC)
        {
            this.sC = sC;
        }

        public void OnEnter()
        {
            PlayerController.Instance.InvokeStop();
            StageModel.Instance.Reset();
            TransitionController.Instance.ReloadScene();
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            
        }
    }
}