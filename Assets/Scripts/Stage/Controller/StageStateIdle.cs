using Common.Controller;
using Stage.Model;
using Transition.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Stage.Controller
{
    public class StageStateIdle : IState
    {
        private readonly StageController sC;
        public StageStateIdle(StageController sC) => this.sC = sC;

        public void OnEnter()
        {
            sC.PlayerDestroyedAction += OnPlayerDestroyed;
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            
        }

        public void OnPlayerDestroyed()
        {
            sC.SM.ChangeState(new StageStateRetry(sC));
        }
    }
}