using Common.Controller;
using UnityEngine;

namespace Common.View
{
    public class HittableObjectView : MonoBehaviour
    {
        private HittableObjectController hC;

        public void Initialize(HittableObjectController hC)
        {
            this.hC = hC;
        }

        public void DestroyObject()
        {
            Destroy(gameObject);
        }
    }
}