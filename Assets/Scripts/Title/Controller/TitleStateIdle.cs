using Common.Controller;
using Transition.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Title.Controller
{
    public class TitleStateIdle : IState
    {
        private readonly TitleController tC;
        public TitleStateIdle(TitleController tC) => this.tC = tC;

        public void OnEnter()
        {
            tC.MapAction += OnMap;
            tC.SettingAction += OnSetting;
            tC.ExitAction += OnExitGame;
        }

        public void OnUpdate()
        {
            tC.TV.Rotate();
        }

        public void OnExit()
        {
            tC.MapAction -= OnMap;
            tC.SettingAction -= OnSetting;
            tC.ExitAction -= OnExitGame;
        }

        private void OnMap()
        {
            tC.SM.ChangeState(new TitleStateMap(tC));
        }

        private void OnSetting()
        {
            tC.SM.ChangeState(new TitleStateSetting(tC));
        }

        private void OnExitGame()
        {
            tC.SM.ChangeState(new TitleStateExit(tC));
        }
    }
}