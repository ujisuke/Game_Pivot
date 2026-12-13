using Common.Controller;
using Player.Model;
using Stage.Controller;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Controller
{
    public class PlayerStateRotate : IState
    {
        private readonly PlayerController pC;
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
            controls.UI.ScrollWheel.performed += OnScroll;
            pC.PV.PlayAnimation("Rotate");
            pC.PV.InitializeToRotate(pC.PM.PivotPosition);
            //pC.PV.GetInvincible(pC.InvincibleDuration);
            StageController.Instance.PlayFaceAnimation("Rotate");
        }

        public void OnUpdate()
        {
            //if(pC.IsInvincible)
            //    return;
            pC.PM.Rotate(pC.transform.position);
            pC.PV.Rotate(pC.PM.PivotPosition, pC.PM.Angle);
            pC.PM.SetBoost(false);
            if(pC.IsDead)
                pC.SM.ChangeState(new PlayerStateDead(pC));
        }

        public void OnExit()
        {
            controls.UI.Click.performed -= OnClick;
            controls.UI.RightClick.performed -= OnRightClick;   
            controls.UI.ScrollWheel.performed -= OnScroll;
            controls.Disable();
            pC.PV.StopRotate();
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

        private void OnScroll(InputAction.CallbackContext callbackContext)
        {
            pC.PM.SetBoost(true);
        }
    }
}