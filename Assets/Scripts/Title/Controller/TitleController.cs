using System;
using Common.Controller;
using Title.View;
using UnityEngine;

namespace Title.Controller
{
    public class TitleController : MonoBehaviour
    {
        [SerializeField] private StateMachine sM;
        public StateMachine SM => sM;
        public static TitleController Instance { get; private set;}
        public Action CloseAction;
        public Action MapAction;
        public Action SettingAction;
        public Action ExitAction;
        [SerializeField] private TitleView tV;
        public TitleView TV => tV;

        private void Start()
        {
            Instance = this;
            sM.Initialize(new TitleStateInitial(this));
        }

        public void InvokeMap()
        {
            MapAction.Invoke();
        }

        public void InvokeSetting()
        {
            SettingAction.Invoke();
        }

        public void InvokeExit()
        {
            ExitAction.Invoke();
        }

        public void InvokeClose()
        {
            CloseAction.Invoke();
        }
    }
}