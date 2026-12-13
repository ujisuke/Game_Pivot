using Common.Controller;
using Player.Model;
using Stage.Model;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Controller
{
    public class PlayerStateInitial : IState
    {
        private readonly PlayerController pC;
        public PlayerStateInitial(PlayerController pC) => this.pC = pC;
        private Controls controls;
        
        public void OnEnter()
        {
            StageModel.Instance.UpdatePlayer(pC);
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
            pC.SM.ChangeState(new PlayerStateIdle(pC));
        }

        private void OnRightClick(InputAction.CallbackContext callbackContext)
        {
            pC.SM.ChangeState(new PlayerStateIdle(pC));
        }
    }
}