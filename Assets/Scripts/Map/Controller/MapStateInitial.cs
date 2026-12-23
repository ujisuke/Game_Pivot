using Common.Controller;
using Setting.Controller;
using Stage.Controller;
using Transition.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Map.Controller
{
    public class MapStateInitial : IState
    {
        private readonly MapController mC;
        public MapStateInitial(MapController mC) => this.mC = mC;

        public void OnEnter()
        {
            StageController.Instance?.ResetModel();
            mC.MV.Initialize();
            if(TransitionController.Instance == null)
                SceneManager.LoadSceneAsync("Transition", LoadSceneMode.Additive);
            if(SettingController.Instance == null)
                SceneManager.LoadSceneAsync("Setting", LoadSceneMode.Additive);
            mC.SM.ChangeState(new MapStateIdle(mC));      
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            
        }
    }
}