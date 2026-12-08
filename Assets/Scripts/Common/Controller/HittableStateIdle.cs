using UnityEngine;

namespace Common.Controller
{
    public class HittableStateIdle : IState
    {
        private HittableObjectController hC;
        public HittableStateIdle(HittableObjectController hC) => this.hC = hC;
        
        public void OnEnter()
        {
            
        }

        public void OnUpdate()
        {
            if(hC.IsDestroyed)
                hC.SM.ChangeState(new HittableStateDestroy(hC));
        }

        public void OnExit()
        {

        }
    }
}