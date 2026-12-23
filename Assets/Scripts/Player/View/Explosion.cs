using System.Collections;
using UnityEngine;

namespace Player.View
{
    public class Explosion : MonoBehaviour
    {
        [SerializeField] private float suicideDelay = 0.2f;
        private void Start()
        {
            StartCoroutine(SuicideCoroutine());
        }

        private IEnumerator SuicideCoroutine()
        {
            yield return new WaitForSeconds(suicideDelay);
            Destroy(gameObject);
        }
    }
}