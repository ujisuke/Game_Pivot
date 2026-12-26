using Common.Controller;
using Common.Cursor;
using Player.Model;
using Stage.Controller;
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
            controls = new Controls();
            controls.Enable();
            controls.UI.Click.performed += OnClick;
            controls.UI.RightClick.performed += OnRightClick;
            pC.StopAction += OnStop;
            CursorAnimation.Instance.PlayAnimation("Idle");
        }

        public void OnUpdate()
        {

        }

        public void OnExit()
        {
            controls.Disable();
            controls.UI.Click.performed -= OnClick;
            controls.UI.RightClick.performed -= OnRightClick;       
            pC.StopAction -= OnStop;     
        }

        private void OnClick(InputAction.CallbackContext callbackContext)
        {
            if(StageController.Instance.IsSetting)
                return;
            if(StageController.Instance.IsOnUI)
                return;
            pC.SM.ChangeState(new PlayerStateIdle(pC));
        }

        private void OnRightClick(InputAction.CallbackContext callbackContext)
        {
            if(StageController.Instance.IsSetting)
                return;
            if(StageController.Instance.IsOnUI)
                return;
            pC.SM.ChangeState(new PlayerStateIdle(pC));
        }

        private void OnStop()
        {
            pC.SM.ChangeState(new PlayerStateStop(pC));
        }
    }
}