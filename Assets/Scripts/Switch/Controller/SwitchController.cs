using Common.Controller;
using UnityEngine;

namespace Switch.Controller
{
    public class SwitchController : HittableObjectController
    {
        [SerializeField] private GameObject activatedObject;
        
        public override void OnPlayer()
        {
            activatedObject.SetActive(true);
            DestroyedAction.Invoke();
        }
    }
}
