using Common.Controller;
using Stage.Model;
using Transition.Controller;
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
            StageModel.Initialize();
            controls = new Controls();
            controls.Enable();
            controls.UI.Click.performed += OnClick;
            controls.UI.RightClick.performed += OnRightClick;
            sC.SV.Initialize();
            if(TransitionController.Instance == null)
                SceneManager.LoadSceneAsync("TransitionTest", LoadSceneMode.Additive);
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            controls.Disable();
            controls.UI.Click.performed -= OnClick;
            controls.UI.RightClick.performed -= OnRightClick;   
            sC.UnsetTry();         
        }

        private void OnClick(InputAction.CallbackContext callbackContext)
        {
            sC.SM.ChangeState(new StageStateIdle(sC));
        }

        private void OnRightClick(InputAction.CallbackContext callbackContext)
        {
            sC.SM.ChangeState(new StageStateIdle(sC));
        }
    }
}