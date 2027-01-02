using UnityEngine;

namespace Switch.View
{
    public class SwitchView : MonoBehaviour
    {
        [SerializeField] private Animator spriteAnimator;

        public void Initialize(Animator activatedObject)
        {
            spriteAnimator.runtimeAnimatorController = activatedObject.runtimeAnimatorController;
            spriteAnimator.transform.parent = null;
            spriteAnimator.transform.position = activatedObject.transform.position;
            spriteAnimator.transform.localScale = activatedObject.transform.localScale;
            spriteAnimator.transform.eulerAngles = activatedObject.transform.eulerAngles;
            spriteAnimator.Play("Hide");
        }

        public void OnDestroyObject(Animator activatedObject)
        {
            if(activatedObject == null)
                return;
            activatedObject.gameObject.SetActive(true);
            Destroy(spriteAnimator.gameObject);
        }
    }
}