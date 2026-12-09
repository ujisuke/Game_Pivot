using UnityEngine;

namespace Common.Controller
{
    public class MyObjectStateDestroy : IState
    {
        private MyObjectController mC;
        public MyObjectStateDestroy(MyObjectController mC) => this.mC = mC;
        
        public void OnEnter()
        {
            mC.OnDestroyObject();
        }

        public void OnUpdate()
        {

        }

        public void OnExit()
        {

        }
    }
}