using Common.Controller;
using UnityEngine;

namespace Setting.Controller
{
    public class SettingStateInitial : IState
    {
        private readonly SettingController sC;
        public SettingStateInitial(SettingController sC) => this.sC = sC;

        public void OnEnter()
        {
            sC.SV.Initialize();
            sC.SV.Close();
            sC.OpenAction += OnOpen;
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            sC.OpenAction -= OnOpen;
        }

        private void OnOpen(string sceneName)
        {
            sC.SM.ChangeState(new SettingStateOpen(sC, sceneName));
        }
    }
}