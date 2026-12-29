using Common.View;
using Player.Controller;
using Player.View;
using UnityEngine;

namespace Common.Controller
{
    public abstract class HittableObjectController : MyObjectController
    {
        public void OnTriggerEnter2D(Collider2D collision)
        {
            if(collision.name == "RB")
                OnPlayer();
        }

        public abstract void OnPlayer();
    }
}
