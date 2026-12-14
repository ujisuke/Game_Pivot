using Common.Controller;
using Transition.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Map.Controller
{
    public class MapStateIdle : IState
    {
        private readonly MapController mC;
        public MapStateIdle(MapController mC) => this.mC = mC;

        public void OnEnter()
        {
            mC.StageAction += OnStage;
            mC.SettingAction += OnSetting;
            mC.TitleAction += OnTitle;
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            mC.StageAction -= OnStage;
            mC.SettingAction -= OnSetting;
            mC.TitleAction -= OnTitle;
        }

        private void OnStage(int id)
        {
            mC.SM.ChangeState(new MapStateStage(mC, id));
        }

        private void OnSetting()
        {
            mC.SM.ChangeState(new MapStateSetting(mC));
        }

        private void OnTitle()
        {
            mC.SM.ChangeState(new MapStateTitle(mC));
        }
    }
}