using Common.Controller;
using Common.View;
using Map.Controller;
using Stage.Controller;
using Title.Controller;
using UnityEngine;

namespace Setting.Controller
{
    public class SettingStateClose : IState
    {
        private readonly SettingController sC;
        private readonly string sceneName;

        public SettingStateClose(SettingController sC, string sceneName)
        {
            this.sC = sC;
            this.sceneName = sceneName;
        }

        public void OnEnter()
        {
            SingletonAudio.Instance.PlaySE("Button");
            sC.SV.Close();
            if(sceneName == "Title")
                TitleController.Instance.InvokeClose();
            else if(sceneName == "Map")
                MapController.Instance.InvokeClose();
            else
                StageController.Instance.InvokeClose();
            sC.SM.ChangeState(new SettingStateInitial(sC));
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {

        }
    }
}