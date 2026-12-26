using Common.View;
using Setting.Controller;
using Transition.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Ending.View
{
    public class MapButton : MonoBehaviour
    {
        [SerializeField] private Image mask;

        private void Start()
        {
            mask.gameObject.SetActive(false);
        }

        public void BackToMap()
        {
            SingletonAudio.Instance.PlaySE("Button");
            mask.gameObject.SetActive(true);
            TransitionController.Instance.ChangeScene("Map");
        }
    }
}