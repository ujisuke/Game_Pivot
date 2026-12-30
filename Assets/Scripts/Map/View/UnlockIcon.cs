using System.Collections;
using Common.View;
using Save.Controller;
using UnityEngine;
using UnityEngine.UI;

namespace Map.View
{
    public class UnlockIcon : MonoBehaviour
    {
        [SerializeField] private UIAnimation player;
        [SerializeField] private UIAnimation icon;
        [SerializeField] private Image iconImage;
        [SerializeField] private UIAnimation explosion;
        [SerializeField] private Image overMask;
        [SerializeField] private Image underMask;
        [SerializeField] private GameObject bubble;

        public void Initialize(bool isActive)
        {
            player.gameObject.SetActive(false);
            explosion.gameObject.SetActive(false);
            underMask.gameObject.SetActive(isActive || underMask.gameObject.activeSelf);
            overMask.gameObject.SetActive(false);
            bubble.SetActive(isActive);
            icon.PlayAnimation("Hide");
            gameObject.SetActive(isActive);
        }

        public void OnClick()
        {
            StartCoroutine(UnlockCoroutine());
        }

        private IEnumerator UnlockCoroutine()
        {
            overMask.gameObject.SetActive(true);
            bubble.SetActive(false);
            player.gameObject.SetActive(true);
            player.PlayAnimation("Idle");
            Vector2 originalPlayerPosition = player.transform.position;
            for(int i = 0; i < 100; i++)
            {
                player.transform.position = Vector2.Lerp(originalPlayerPosition, transform.position, i * 0.01f);
                yield return new WaitForSeconds(0.01f);
            }
            player.gameObject.SetActive(false);
            explosion.gameObject.SetActive(true);
            explosion.PlayAnimation("Idle");
            SingletonAudio.Instance.PlaySE("Destroyed");
            yield return new WaitForSeconds(0.3f);
            iconImage.color = new Color(0f, 0f, 0f, 0f);
            yield return new WaitForSeconds(0.7f);
            explosion.gameObject.SetActive(false);
            underMask.gameObject.SetActive(false);
            overMask.gameObject.SetActive(false);
            gameObject.SetActive(false);
            SaveSystem.Instance.SetString("IsUnlocking", "False");
        }
    }
}