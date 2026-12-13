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
            pC.PV.PlayAnimation("Idle");
            StageController.Instance.PlayFaceAnimation("Idle");
        }

        public void OnUpdate()
        {
            pC.PM.Move();
            pC.PV.Move(pC.PM.Velocity);
            if(pC.IsDead)
                pC.SM.ChangeState(new PlayerStateDead(pC));
        }

        public void OnExit()
        {
            controls.UI.Click.performed -= OnClick;
            controls.UI.RightClick.performed -= OnRightClick;            
            controls.Disable();
        }

        private void OnClick(InputAction.CallbackContext callbackContext)
        {
            pC.SM.ChangeState(new PlayerStateRotate(pC, true));
        }

        private void OnRightClick(InputAction.CallbackContext callbackContext)
        {
            pC.SM.ChangeState(new PlayerStateRotate(pC, false));
        }
    }
}