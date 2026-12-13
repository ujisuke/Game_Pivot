using Stage.Controller;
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
            if(StageController.Instance != null)
                tV.CurrentSceneName = StageController.Instance.gameObject.scene.name;
        }

        public void ChangeScene(string to, bool isInitial = false)
        {
            tV.ChangeScene(to, isInitial);
        }
    }
}