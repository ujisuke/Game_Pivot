using Common.Controller;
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