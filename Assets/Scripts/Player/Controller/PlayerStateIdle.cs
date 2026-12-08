using Common.Controller;
using Player.Model;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Controller
{
    public class PlayerStateIdle : IState
    {
        private PlayerController pC;
        public PlayerStateIdle(PlayerController pC) => this.pC = pC;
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
            
        }

        public void OnExit()
        {
            controls.Disable();
        }

        private void OnClick(InputAction.CallbackContext callbackContext)
        {
            //change state
        }

        private void OnRightClick(InputAction.CallbackContext callbackContext)
        {
            //change state
        }
    }
}