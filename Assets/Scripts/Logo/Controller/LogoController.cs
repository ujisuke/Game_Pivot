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

        private void Start()
        {
            if(TransitionController.Instance == null)
                SceneManager.LoadSceneAsync("Transition", LoadSceneMode.Additive);
            if(SettingController.Instance == null)
                SceneManager.LoadSceneAsync("Setting", LoadSceneMode.Additive); 
            lV.Initialize();
        }
    }
}