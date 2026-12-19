using System;
using Common.Controller;
using Map.View;
using UnityEngine;

namespace Map.Controller
{
    public class MapController : MonoBehaviour
    {
        [SerializeField] private StateMachine sM;
        public StateMachine SM => sM;
        [SerializeField] private MapView mV;
        public MapView MV => mV;        
        public static MapController Instance { get; private set; }
        public Action<int> StageAction;
        public Action SettingAction;
        public Action TitleAction;
        public Action CloseAction;
        public Action EndingAction;


        private void Start()
        {
            Instance = this;
            sM.Initialize(new MapStateInitial(this));
        }

        public void InvokeStage(int id)
        {
            StageAction.Invoke(id);
        }

        public void InvokeSetting()
        {
            SettingAction.Invoke();
        }

        public void InvokeTitle()
        {
            TitleAction.Invoke();
        }

        public void InvokeClose()
        {
            CloseAction.Invoke();
        }

        public void InvokeEnding()
        {
            EndingAction.Invoke();
        }
    }
}