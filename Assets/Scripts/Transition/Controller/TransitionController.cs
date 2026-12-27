using Ending.Controller;
using Logo.Controller;
using Map.Controller;
using Stage.Controller;
using Title.Controller;
using Transition.View;
using UnityEngine;

namespace Transition.Controller
{
    public class TransitionController : MonoBehaviour
    {
        [SerializeField] private TransitionView tV;
        public static TransitionController Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
            tV.Initialize();
            if(TitleController.Instance != null)
                tV.CurrentSceneName = TitleController.Instance.gameObject.scene.name;
            else if(MapController.Instance != null)
                tV.CurrentSceneName = MapController.Instance.gameObject.scene.name;
            else if(StageController.Instance != null)
                tV.CurrentSceneName = StageController.Instance.gameObject.scene.name;
            else if(EndingController.Instance != null)
                tV.CurrentSceneName = EndingController.Instance.gameObject.scene.name;
            else if(LogoController.Instance != null)
                tV.CurrentSceneName = LogoController.Instance.gameObject.scene.name;
        }

        public void ChangeScene(string to, bool isInitial = false)
        {
            tV.ChangeScene(to, isInitial);
        }

        public void ReloadScene()
        {
            tV.ChangeScene(tV.CurrentSceneName, false);
        }
    }
}