using UnityEngine;

namespace Common.Controller
{
    public class HittableStateDestroy : IState
    {
        private HittableObjectController hC;
        public HittableStateDestroy(HittableObjectController hC) => this.hC = hC;
        
        public void OnEnter()
        {
            hC.OnDestroy();
        }

        public void OnUpdate()
        {

        }

        public void OnExit()
        {

        }
    }
}