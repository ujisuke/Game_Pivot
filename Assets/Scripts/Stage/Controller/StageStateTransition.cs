using Common.Controller;
using Common.View;
using Player.Controller;
using Stage.Model;
using Transition.Controller;
using UnityEngine;

namespace Stage.Controller
{
    public class StageStateTransition : IState
    {
        private readonly StageController sC;
        private bool isPlayerActive;


        public StageStateTransition(StageController sC, bool isPlayerActive)
        {
            this.sC = sC;
            this.isPlayerActive = isPlayerActive;
        }

        public void OnEnter()
        {
            if(isPlayerActive)
                PlayerController.Instance.InvokeStop();
            StageModel.Instance.Reset();
            TransitionController.Instance.ReloadScene();
            SingletonAudio.Instance.PlaySE("Retry");
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            
        }
    }
}