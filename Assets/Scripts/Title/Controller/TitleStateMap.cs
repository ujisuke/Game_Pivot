using Common.Controller;
using Transition.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Title.Controller
{
    public class TitleStateMap : IState
    {
        private readonly TitleController tC;
        public TitleStateMap(TitleController tC) => this.tC = tC;

        public void OnEnter()
        {
            TransitionController.Instance.ChangeScene("Map");
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            
        }
    }
}