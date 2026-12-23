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
            PlayerController.Instance.InvokeStop();
            sC.NextAction += OnNext;
            sC.RetryAction += OnRetry;
            StageModel.Instance.Save();
            sC.SV.ShowResult();
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
          
        }

        private void OnNext()
        {
            sC.NextAction -= OnNext;
            sC.RetryAction -= OnRetry;
            StageModel.Instance.Reset();
            TransitionController.Instance.ChangeScene(StageModel.Instance.GetNextSceneName());
        }

        private void OnRetry()
        {
            sC.NextAction -= OnNext;
            sC.RetryAction -= OnRetry;
            sC.SM.ChangeState(new StageStateTransition(sC, false));
        }
    }
}