using Common.Controller;
using Common.View;
using Transition.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Title.Controller
{
    public class TitleStateExit : IState
    {
        private readonly TitleController tC;
        public TitleStateExit(TitleController tC) => this.tC = tC;

        public void OnEnter()
        {
            SingletonAudio.Instance.PlaySE("Button");
            Application.Quit();
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            
        }
    }
}