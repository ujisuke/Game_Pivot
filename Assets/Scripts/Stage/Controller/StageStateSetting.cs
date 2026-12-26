using Common.Controller;
using Common.View;
using Setting.Controller;
using Stage.Model;
using Transition.Controller;
using UnityEngine;

namespace Stage.Controller
{
    public class StageStateSetting : IState
    {
        private readonly StageController sC;
        private readonly bool isInitial;

        public StageStateSetting(StageController sC, bool isInitial) 
        {
            this.sC = sC;
            this.isInitial = isInitial;
        }

        public void OnEnter()
        {
            SingletonAudio.Instance.PlaySE("Button");
            sC.CloseAction += OnClose;
            sC.IsSetting = true;
            SettingController.Instance.InvokeOpen("Stage");
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            sC.CloseAction -= OnClose;
            sC.IsSetting = false;
        }

        private void OnClose()
        {
            if(isInitial)
                sC.SM.ChangeState(new StageStateInitial(sC));
            else
                sC.SM.ChangeState(new StageStateIdle(sC));
        }
    }
}