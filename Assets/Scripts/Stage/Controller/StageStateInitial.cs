using Common.Controller;
using Stage.Model;
using UnityEngine;

namespace Stage.Controller
{
    public class StageStateInitial : IState
    {
        private StageController sC;
        public StageStateInitial(StageController sC) => this.sC = sC;

        public void OnEnter()
        {
            StageModel.Initialize(sC);
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            
        }
    }
}