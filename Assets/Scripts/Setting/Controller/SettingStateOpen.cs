using Common.Controller;
using UnityEngine;

namespace Setting.Controller
{
    public class SettingStateOpen : IState
    {
        private readonly SettingController sC;
        private readonly string sceneName;
        public SettingStateOpen(SettingController sC, string sceneName)
        {
            this.sC = sC;
            this.sceneName = sceneName;
        }

        public void OnEnter()
        {
            sC.CloseAction += OnClose;
            sC.BackAction += OnBack;
            sC.SV.Open(sceneName);
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            sC.CloseAction -= OnClose;
            sC.BackAction -= OnBack;
        }

        private void OnClose()
        {
            sC.SM.ChangeState(new SettingStateClose(sC, sceneName));
        }

        private void OnBack()
        {
            sC.SM.ChangeState(new SettingStateBack(sC, sceneName));
        }
    }
}