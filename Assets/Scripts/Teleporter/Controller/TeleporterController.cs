using System.Collections;
using Common.Controller;
using Common.View;
using Player.Controller;
using Stage.Model;
using UnityEngine;

namespace Teleporter.Controller
{
    public class TeleporteController : HittableObjectController
    {
        [SerializeField] private TeleporteController pair;
        [HideInInspector] public bool IsOnPlayer = false;

        public override void OnPlayer()
        {
            if(!IsOnPlayer)
            {
                pair.IsOnPlayer = true;
                PlayerController.Instance.Teleport(pair.transform.position);
                StartCoroutine(ResetCoroutine());
            }
        }

        private IEnumerator ResetCoroutine()
        {
            yield return new WaitForSeconds(0.1f);
            pair.IsOnPlayer = false;
        }
    }
}
