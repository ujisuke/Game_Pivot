using Common.Controller;
using Player.Model;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Controller
{
    public class PlayerStateRotate : IState
    {
        private PlayerController pC;
        public PlayerStateRotate(PlayerController pC, bool isLeftClick)
        {
            this.pC = pC;
            pC.PM.SetPivot(Mouse.current.position.value, isLeftClick);
        }

        private Controls controls;
        
        public void OnEnter()
        {
            controls = new Controls();
            controls.Enable();
            controls.UI.Click.performed += OnClick;
            controls.UI.RightClick.performed += OnRightClick;
        }

        public void OnUpdate()
        {
            pC.PM.Rotate();
        }

        public void OnExit()
        {
            controls.UI.Click.performed -= OnClick;
            controls.UI.RightClick.performed -= OnRightClick;   
            controls.Disable();
        }

        private void OnClick(InputAction.CallbackContext callbackContext)
        {
            if(pC.PM.CanBeNewPivot(Mouse.current.position.value, true))
                pC.SM.ChangeState(new PlayerStateRotate(pC, true));
            else
                pC.SM.ChangeState(new PlayerStateIdle(pC));
        }

        private void OnRightClick(InputAction.CallbackContext callbackContext)
        {
            if(pC.PM.CanBeNewPivot(Mouse.current.position.value, false))
                pC.SM.ChangeState(new PlayerStateRotate(pC, false));
            else
                pC.SM.ChangeState(new PlayerStateIdle(pC));
        }
    }
}