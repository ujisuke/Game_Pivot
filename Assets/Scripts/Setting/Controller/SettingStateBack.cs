using Common.Controller;
using Transition.Controller;
using UnityEngine;

namespace Setting.Controller
{
    public class SettingStateBack : IState
    {
        private readonly SettingController sC;
        private readonly string sceneName;
        public SettingStateBack(SettingController sC, string sceneName)
        {
            this.sC = sC;
            this.sceneName = sceneName;
        }

        public void OnEnter()
        {
            sC.TransitionAction += OnTransition;
            if(sceneName == "Map")
                TransitionController.Instance.ChangeScene("Title");
            else
                TransitionController.Instance.ChangeScene("Map");
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            sC.TransitionAction -= OnTransition;
        }

        public void OnTransition()
        {
            sC.SM.ChangeState(new SettingStateInitial(sC));
        }
    }
}