using UnityEngine;

namespace Common.Controller
{
    public class MyObjectStateIdle : IState
    {
        private readonly MyObjectController mC;
        public MyObjectStateIdle(MyObjectController mC) => this.mC = mC;
        
        public void OnEnter()
        {
            mC.DestroyedAction += OnDestroyed;
            mC.MV.PlayAnimation("Idle");
        }

        public void OnUpdate()
        {

        }

        public void OnExit()
        {
            mC.DestroyedAction -= OnDestroyed;
        }

        private void OnDestroyed()
        {
            mC.SM.ChangeState(new MyObjectStateDestroy(mC));
        }
    }
}