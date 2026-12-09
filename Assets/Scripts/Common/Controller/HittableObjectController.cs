using Common.View;
using UnityEngine;

namespace Common.Controller
{
    public abstract class HittableObjectController : MyObjectController
    {
        public void OnTriggerEnter2D(Collider2D collision)
        {
            OnPlayer();
        }

        public abstract void OnPlayer();
    }
}
