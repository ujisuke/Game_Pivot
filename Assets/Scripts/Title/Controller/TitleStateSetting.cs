using System;
using Common.Controller;
using Common.View;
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
            SingletonAudio.Instance.PlaySE("Button");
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