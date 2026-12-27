using Common.Controller;
using Common.View;
using Setting.Controller;
using Transition.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Title.Controller
{
    public class TitleStateInitial : IState
    {
        private readonly TitleController tC;
        public TitleStateInitial(TitleController tC) => this.tC = tC;

        public void OnEnter()
        {
            if(TransitionController.Instance == null)
                SceneManager.LoadSceneAsync("Transition", LoadSceneMode.Additive);
            if(SettingController.Instance == null)
                SceneManager.LoadSceneAsync("Setting", LoadSceneMode.Additive);    
            SingletonAudio.Instance?.PlayBGM("Title");  
            tC.TV.Initialize();
            tC.SM.ChangeState(new TitleStateIdle(tC));      
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            
        }
    }
}