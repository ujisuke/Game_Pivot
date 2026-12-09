using System.Collections;
using Common.Controller;
using UnityEngine;

namespace Common.View
{
    public class MyObjectView : MonoBehaviour
    {
        private MyObjectController mC;

        public void Initialize(MyObjectController mC, float delay)
        {
            this.mC = mC;
            StartCoroutine(InitializeCoroutine(delay));
        }

        private IEnumerator InitializeCoroutine(float delay)
        {
            yield return new WaitForSeconds(delay);
            mC.InitializedAction.Invoke();
        }

        public void DestroyObject(float delay)
        {
            StartCoroutine(DestroyCoroutine(delay));
        }

        private IEnumerator DestroyCoroutine(float delay)
        {
            yield return new WaitForSeconds(delay);
            Destroy(gameObject);
        }
    }
}