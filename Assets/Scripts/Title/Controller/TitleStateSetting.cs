using System;
using Common.Controller;
using Setting.Controller;
using Transition.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Title.Controller
{
    public class TitleStateSetting : IState
    {
        private readonly TitleController tC;
        public TitleStateSetting(TitleController tC) => this.tC = tC;

        public void OnEnter()
        {
            SettingController.Instance.InvokeOpen("Title");
            tC.CloseAction += OnClose;
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            tC.CloseAction -= OnClose;
        }

        private void OnClose()
        {
            tC.SM.ChangeState(new TitleStateIdle(tC));
        }
    }
}