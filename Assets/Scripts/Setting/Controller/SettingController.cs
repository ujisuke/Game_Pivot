using System;
using Common.Controller;
using Setting.View;
using UnityEngine;

namespace Setting.Controller
{
    public class SettingController : MonoBehaviour
    {
        [SerializeField] private StateMachine sM;
        public StateMachine SM => sM;
        [SerializeField] private SettingView sV;
        public SettingView SV => sV;
        public static SettingController Instance { get; private set; }
        public Action<string> OpenAction;
        public Action CloseAction;
        public Action BackAction;
        public Action TransitionAction;

        private void Awake()
        {
            Instance = this;
            sM.Initialize(new SettingStateInitial(this));
        }

        public void InvokeOpen(string sceneName)
        {
            OpenAction.Invoke(sceneName);
        }

        public void InvokeClose()
        {
            CloseAction.Invoke();
        }

        public void InvokeBack()
        {
            BackAction.Invoke();
        }

        public void InvokeTransition()
        {
            TransitionAction.Invoke();
        }
    }
}