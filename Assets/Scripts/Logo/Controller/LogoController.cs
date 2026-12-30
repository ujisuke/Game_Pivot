using Achievements;
using Logo.View;
using Setting.Controller;
using Transition.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Logo.Controller
{
    public class LogoController : MonoBehaviour
    {
        [SerializeField] private LogoView lV;
        public static LogoController Instance { get; private set; }

        private void Start()
        {
            Instance = this;
            if(TransitionController.Instance == null)
                SceneManager.LoadSceneAsync("Transition", LoadSceneMode.Additive);
            if(SettingController.Instance == null)
                SceneManager.LoadSceneAsync("Setting", LoadSceneMode.Additive); 
            lV.Initialize();
            SteamAchievement.UnlockAchievement("Launch");
        }
    }
}