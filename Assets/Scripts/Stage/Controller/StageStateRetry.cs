using Common.Controller;
using Common.View;
using Stage.Model;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Stage.Controller
{
    public class StageStateRetry : IState
    {
        private readonly StageController sC;
        public StageStateRetry(StageController sC) => this.sC = sC;
        private Controls controls;

        public void OnEnter()
        {
            sC.SetRetry();
            controls = new Controls();
            controls.Enable();
            controls.UI.Click.performed += OnClick;
            controls.UI.RightClick.performed += OnRightClick;
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            controls.Disable();
            controls.UI.Click.performed -= OnClick;
            controls.UI.RightClick.performed -= OnRightClick;            
        }

        private void OnClick(InputAction.CallbackContext callbackContext)
        {
            sC.SM.ChangeState(new StageStateTransition(sC, false));
        }

        private void OnRightClick(InputAction.CallbackContext callbackContext)
        {
            sC.SM.ChangeState(new StageStateTransition(sC, false));
        }
    }
}