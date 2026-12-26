using Common.View;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Common.Cursor
{
    public class CursorAnimation : MonoBehaviour
    {
        [SerializeField] UIAnimation cursorAnimation;
        [SerializeField] Image cursorImage;
        [SerializeField] Vector2 offset = Vector2.zero;

        public static CursorAnimation Instance { get; private set; }

        private void Awake()
        {
            UnityEngine.Cursor.visible = false;
            Instance = this;
        }

        private void Update()
        {
            cursorImage.rectTransform.position = Mouse.current.position.ReadValue() + offset;
        }

        public void PlayAnimation(string name)
        {
            cursorAnimation.PlayAnimation(name);
        }
    }
}