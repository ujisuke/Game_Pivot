using Common.Controller;
using Player.Model;
using Stage.Controller;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Controller
{
    public class PlayerStateIdle : IState
    {
        private readonly PlayerController pC;
        public PlayerStateIdle(PlayerController pC) => this.pC = pC;
        private Controls controls;
        
        public void OnEnter()
        {
            controls = new Controls();
            controls.Enable();
            controls.UI.Click.performed += OnClick;
            controls.UI.RightClick.performed += OnRightClick;
            pC.StopAction += OnStop;
            pC.PV.PlayAnimation("Idle");
            StageController.Instance.PlayFaceAnimation("Idle");
        }

        public void OnUpdate()
        {
            if(StageController.Instance.IsSetting)
                return;

            pC.PM.Move();
            pC.PV.Move(pC.PM.Velocity);
            if(pC.IsDead)
                pC.SM.ChangeState(new PlayerStateDead(pC));
        }

        public void OnExit()
        {
            controls.UI.Click.performed -= OnClick;
            controls.UI.RightClick.performed -= OnRightClick;    
            pC.StopAction -= OnStop;
            controls.Disable();
        }

        private void OnClick(InputAction.CallbackContext callbackContext)
        {
            if(StageController.Instance.IsSetting)
                return;
            if(StageController.Instance.IsOnUI)
                return;
            pC.SM.ChangeState(new PlayerStateRotate(pC, true));
        }

        private void OnRightClick(InputAction.CallbackContext callbackContext)
        {
            if(StageController.Instance.IsSetting)
                return;
            if(StageController.Instance.IsOnUI)
                return;
            pC.SM.ChangeState(new PlayerStateRotate(pC, false));
        }

        private void OnStop()
        {
            if(StageController.Instance.IsSetting)
                return;
            pC.SM.ChangeState(new PlayerStateStop(pC));
        }
    }
}