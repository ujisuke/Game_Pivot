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
        public Action CloseAction;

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

        public void InvokeClose()
        {
            CloseAction.Invoke();
        }
    }
}