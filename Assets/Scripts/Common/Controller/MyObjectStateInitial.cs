using UnityEngine;

namespace Common.Controller
{
    public class MyObjectStateInitial : IState
    {
        private MyObjectController mC;
        public MyObjectStateInitial(MyObjectController mC) => this.mC = mC;
        
        public void OnEnter()
        {
            mC.InitializedAction += OnInitialized;
        }

        public void OnUpdate()
        {

        }

        public void OnExit()
        {
            mC.InitializedAction -= OnInitialized;
        }

        private void OnInitialized()
        {
            mC.SM.ChangeState(new MyObjectStateIdle(mC));
        }
    }
}