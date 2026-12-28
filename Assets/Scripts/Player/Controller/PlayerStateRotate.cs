using Common.Controller;
using Common.Cursor;
using Common.View;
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
            StageController.Instance.OneShot();
            controls = new Controls();
            controls.Enable();
            controls.UI.Click.performed += OnClick;
            controls.UI.RightClick.performed += OnRightClick;
            controls.UI.ScrollWheel.performed += OnScroll;
            pC.StopAction += OnStop;
            pC.PV.InitializeToRotate(pC.PM.PivotPosition);
            StageController.Instance.PlayFaceAnimation("Rotate");
            if(StageController.Instance.IsOnInvincible)
                pC.PV.PlayAnimation("InvincibleRotate");
            else 
                pC.PV.PlayAnimation("Rotate");
        }

        public void OnUpdate()
        {
            if(StageController.Instance.IsSetting)
                return;

            if(StageController.Instance.IsOnProhibit)
                CursorAnimation.Instance.PlayAnimation("Prohibit");
            else if(!pC.PM.CanBeNewPivot(Mouse.current.position.value, true) || !pC.PM.CanBeNewPivot(Mouse.current.position.value, false))
                if(StageController.Instance.IsOnInvincible)
                    CursorAnimation.Instance.PlayAnimation("ReleaseInvincible");
                else
                    CursorAnimation.Instance.PlayAnimation("Release");
            else if(StageController.Instance.IsOnInvincible)
                CursorAnimation.Instance.PlayAnimation("IdleInvincible");
            else
                CursorAnimation.Instance.PlayAnimation("Idle");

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
            pC.StopAction -= OnStop;
            controls.Disable();
            pC.PM.StopBoost();
            pC.PV.StopRotate();
        }

        private void OnClick(InputAction.CallbackContext callbackContext)
        {
            if(StageController.Instance.IsSetting)
                return;
            if(StageController.Instance.IsOnUI)
                return;
            if(StageController.Instance.IsOnProhibit)
            {
                SingletonAudio.Instance.PlaySE("Prohibit");
                return;
            }
            if(pC.PM.CanBeNewPivot(Mouse.current.position.value, true))
                pC.SM.ChangeState(new PlayerStateRotate(pC, true));
            else
                pC.SM.ChangeState(new PlayerStateIdle(pC));
        }

        private void OnRightClick(InputAction.CallbackContext callbackContext)
        {
            if(StageController.Instance.IsSetting)
                return;
            if(StageController.Instance.IsOnUI)
                return;
            if(StageController.Instance.IsOnProhibit)
            {
                SingletonAudio.Instance.PlaySE("Prohibit");
                return;
            }
            if(pC.PM.CanBeNewPivot(Mouse.current.position.value, false))
                pC.SM.ChangeState(new PlayerStateRotate(pC, false));
            else
                pC.SM.ChangeState(new PlayerStateIdle(pC));
        }

        private void OnScroll(InputAction.CallbackContext callbackContext)
        {
            if(StageController.Instance.IsSetting)
                return;
            pC.PM.SetBoost(true);
        }

        private void OnStop()
        {
            if(StageController.Instance.IsSetting)
                return;
            pC.SM.ChangeState(new PlayerStateStop(pC));
        }
    }
}