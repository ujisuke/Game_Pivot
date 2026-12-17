using Common.Controller;
using Player.Controller;
using Stage.Model;
using Transition.Controller;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Stage.Controller
{
    public class StageStateClear : IState
    {
        private readonly StageController sC;
        public StageStateClear(StageController sC) => this.sC = sC;

        public void OnEnter()
        {
            StageModel.Instance.Reset();
            PlayerController.Instance.InvokeStop();
            TransitionController.Instance.ChangeScene(StageModel.Instance.GetNextSceneName());
            StageModel.Instance.SetStageName();
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
          
        }

    }
}