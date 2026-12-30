using Achievements;
using Common.View;
using Setting.Controller;
using Transition.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ending.Controller
{
    public class EndingController : MonoBehaviour
    {
        public static EndingController Instance { get; private set; }

        private void Start()
        {
            Instance = this;
            if(TransitionController.Instance == null)
                SceneManager.LoadSceneAsync("Transition", LoadSceneMode.Additive);
            if(SettingController.Instance == null)
                SceneManager.LoadSceneAsync("Setting", LoadSceneMode.Additive);  
            SingletonAudio.Instance?.PlayBGM("Ending");
            SteamAchievement.UnlockAchievement("Clear");
        }
    }
}