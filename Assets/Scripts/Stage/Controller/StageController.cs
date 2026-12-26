using Common.Controller;
using UnityEngine;
using Stage.View;
using Stage.Model;
using System;

namespace Stage.Controller
{
    public class StageController : MonoBehaviour
    {
        [SerializeField] private StateMachine sM;
        public StateMachine SM => sM;
        [SerializeField] private StageView sV;
        public StageView SV => sV;
        public static StageController Instance { get; private set;}
        public Action PlayerDestroyedAction;
        public Action SettingAction;
        public Action CloseAction;
        public Action MapAction;
        public Action RetryAction;
        public Action NextAction;
        [HideInInspector] public bool IsOnUI = false;
        [HideInInspector] public bool IsSetting = false;
        [HideInInspector] public bool IsOnProhibit = false;
        [HideInInspector] public bool IsOnInvincible = false;
        [SerializeField] private int targetShot = 0;
        public int TargetShot => targetShot;
        [SerializeField] private float targetTime = 0;
        public float TargetTime => targetTime;


        private void Awake()
        {
            Instance = this;
            sM.Initialize(new StageStateInitial(this));
        }

        public void PlayFaceAnimation(string playerState)
        {
            sV.PlayFaceAnimation(playerState);
        }

        public void UnsetTry()
        {
            sV.UnsetTry();
        }

        public void SetRetry()
        {
            sV.SetRetry();
        }

        public void InvokePlayerDestroyed()
        {
            PlayerDestroyedAction.Invoke();
        }

        public void InvokeSetting()
        {
            SettingAction.Invoke();
        }

        public void InvokeClose()
        {
            CloseAction.Invoke();
        }

        public void InvokeMap()
        {
            MapAction.Invoke();
        }

        public void InvokeRetry()
        {
            RetryAction.Invoke();
        }

        public void InvokeNext()
        {
            NextAction.Invoke();
        }

        public void OneShot()
        {
            StageModel.Instance.UpdateShot();
        }

        public void ResetModel()
        {
            StageModel.Instance.Reset();
        }
    }
}