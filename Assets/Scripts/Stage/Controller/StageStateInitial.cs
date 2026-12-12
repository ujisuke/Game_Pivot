using Common.Controller;
using Stage.Model;
using UnityEngine;

namespace Stage.Controller
{
    public class StageStateInitial : IState
    {
        private readonly StageController sC;
        public StageStateInitial(StageController sC) => this.sC = sC;

        public void OnEnter()
        {
            StageModel.Initialize();
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            
        }
    }
}