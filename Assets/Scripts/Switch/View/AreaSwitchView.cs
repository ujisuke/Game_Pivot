using System.Collections.Generic;
using UnityEngine;

namespace Switch.View
{
    public class AreaSwitchView : MonoBehaviour
    {
        [SerializeField] private Animator spriteAnimator;
        private List<Animator> spriteAnimatorList = new();

        public void Initialize(List<Animator> animatorList)
        {
            foreach(Animator item in animatorList)
            {
                Animator animator = Instantiate(spriteAnimator);
                animator.runtimeAnimatorController = item.runtimeAnimatorController;
                animator.transform.parent = null;
                animator.transform.position = item.transform.position;
                animator.transform.localScale = item.transform.localScale;
                animator.transform.eulerAngles = item.transform.eulerAngles;
                animator.Play("Hide");
                spriteAnimatorList.Add(animator);
            }
        }

        public void OnDestroyObject(List<Animator> animatorList)
        {
            foreach(Animator item in animatorList)
                item.gameObject.SetActive(true);
            foreach(Animator item in spriteAnimatorList)
                Destroy(item.gameObject);
        }


    }
}