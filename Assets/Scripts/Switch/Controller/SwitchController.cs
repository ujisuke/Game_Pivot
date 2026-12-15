using Common.Controller;
using UnityEngine;

namespace Switch.Controller
{
    public class SwitchController : HittableObjectController
    {
        [SerializeField] private MyObjectController activatedObject;
        
        public override void OnPlayer()
        {
            activatedObject.gameObject.SetActive(true);
            
            DestroyedAction.Invoke();
        }
    }
}
