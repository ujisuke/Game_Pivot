using UnityEngine;

namespace Player.Data
{
    [CreateAssetMenu(fileName = "Data", menuName = "ScriptableObject/PlayerParameter")]
    public class PlayerParameter : ScriptableObject
    {
        [SerializeField] private float moveSpeed = 3f;
        public float MoveSpeed => moveSpeed;
    }
}