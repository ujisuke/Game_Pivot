using Common.Controller;
using Stage.Model;
using Transition.Controller;
using UnityEngine;

namespace Stage.Controller
{
    public class StageStateTransition : IState
    {
        private readonly StageController sC;
        private string name;

        public StageStateTransition(StageController sC, string name)
        {
            this.sC = sC;
            this.name = name;
        }

        public void OnEnter()
        {
            TransitionController.Instance.ChangeScene(name);
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            
        }
    }
}