using Common.Controller;
using Common.View;
using Stage.Model;
using Transition.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Stage.Controller
{
    public class StageStateIdle : IState
    {
        private readonly StageController sC;
        public StageStateIdle(StageController sC) => this.sC = sC;

        public void OnEnter()
        {
            sC.MapAction += OnMap;
            sC.PlayerDestroyedAction += OnPlayerDestroyed;
            sC.SettingAction += OnSetting;
            sC.RetryAction += OnRetry;
        }

        public void OnUpdate()
        {
            StageModel.Instance.UpdateTime();
            sC.SV.UpdateSide();
            sC.SV.SetData();
            if(StageModel.Instance.IsClear)
                sC.SM.ChangeState(new StageStateClear(sC));
        }

        public void OnExit()
        {
            sC.MapAction -= OnMap;
            sC.PlayerDestroyedAction -= OnPlayerDestroyed;
            sC.SettingAction -= OnSetting;
            sC.RetryAction -= OnRetry;
        }

        public void OnPlayerDestroyed()
        {
            sC.SM.ChangeState(new StageStateRetry(sC));
        }

        private void OnMap()
        {
            sC.SM.ChangeState(new StageStateMap(sC));
        }

        private void OnSetting()
        {
            sC.SM.ChangeState(new StageStateSetting(sC, false));
        }

        private void OnRetry()
        {
            SingletonAudio.Instance.PlaySE("Button");
            sC.SM.ChangeState(new StageStateTransition(sC, true));
        }
    }
}