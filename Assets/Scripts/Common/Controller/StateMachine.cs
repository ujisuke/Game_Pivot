using UnityEngine;

namespace Common.Controller
{
    public class StateMachine : MonoBehaviour
    {
        private IState currentState = null;
        
        public void Initialize(IState initialState)
        {
            currentState = initialState;
            initialState.OnEnter();
        }

        private void Update()
        {
            if(currentState == null)
                return;
            
            currentState.OnUpdate();
        }

        public void ChangeState(IState newState)
        {
            currentState.OnExit();
            currentState = newState;
            currentState.OnEnter();
        }
    }
}