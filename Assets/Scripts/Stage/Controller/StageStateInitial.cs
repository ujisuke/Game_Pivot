using Common.Controller;
using Common.View;
using Setting.Controller;
using Stage.Model;
using Transition.Controller;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Stage.Controller
{
    public class StageStateInitial : IState
    {
        private readonly StageController sC;
        public StageStateInitial(StageController sC) => this.sC = sC;
        private Controls controls;

        public void OnEnter()
        {
            SingletonAudio.Instance?.Initialze();
            StageModel.Instance.SetData(sC.TargetShot, sC.TargetTime);
            controls = new Controls();
            controls.Enable();
            controls.UI.Click.performed += OnClick;
            controls.UI.RightClick.performed += OnRightClick;
            sC.MapAction += OnMap;
            sC.SettingAction += OnSetting;
            sC.RetryAction += OnRetry;
            sC.SV.Initialize();
            if(int.Parse(sC.gameObject.scene.name) > 100)
                SingletonAudio.Instance?.PlayBGM("X");
            else if(sC.gameObject.scene.name == "0")
                SingletonAudio.Instance?.PlayBGM("0");
            else 
                SingletonAudio.Instance?.PlayBGM(((int.Parse(sC.gameObject.scene.name) - 1) / 5).ToString());
            if(TransitionController.Instance == null)
                SceneManager.LoadSceneAsync("Transition", LoadSceneMode.Additive);
            if(SettingController.Instance == null)
                SceneManager.LoadSceneAsync("Setting", LoadSceneMode.Additive);    
        }

        public void OnUpdate()
        {
            StageModel.Instance.UpdateTime();
            sC.SV.SetData();
            sC.SV.UpdateSide();
        }

        public void OnExit()
        {
            controls.Disable();
            controls.UI.Click.performed -= OnClick;
            controls.UI.RightClick.performed -= OnRightClick;   
            sC.MapAction -= OnMap;
            sC.SettingAction -= OnSetting;     
            sC.RetryAction -= OnRetry;
        }

        private void OnClick(InputAction.CallbackContext callbackContext)
        {
            if(sC.IsOnUI)
                return;
            sC.UnsetTry(); 
            sC.SM.ChangeState(new StageStateIdle(sC));
        }

        private void OnRightClick(InputAction.CallbackContext callbackContext)
        {
            if(sC.IsOnUI)
                return;
            sC.UnsetTry();    
            sC.SM.ChangeState(new StageStateIdle(sC));
        }

        private void OnMap()
        {
            sC.SM.ChangeState(new StageStateMap(sC));
        }

        private void OnSetting()
        {
            sC.SM.ChangeState(new StageStateSetting(sC, true));
        }

        private void OnRetry()
        {
            sC.SM.ChangeState(new StageStateTransition(sC, true));
        }
    }
}