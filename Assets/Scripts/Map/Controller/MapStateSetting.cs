using System;
using Common.Controller;
using Common.View;
using Setting.Controller;
using Transition.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Map.Controller
{
    public class MapStateSetting : IState
    {
        private readonly MapController mC;
        public MapStateSetting(MapController mC) => this.mC = mC;

        public void OnEnter()
        {
            SingletonAudio.Instance.PlaySE("Button");
            SettingController.Instance.InvokeOpen("Map");
            mC.CloseAction += OnClose;
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            mC.CloseAction -= OnClose;
        }

        private void OnClose()
        {
            mC.SM.ChangeState(new MapStateIdle(mC));
        }
    }
}