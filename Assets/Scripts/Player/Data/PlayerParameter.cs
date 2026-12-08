using UnityEngine;

namespace Player.Data
{
    [CreateAssetMenu(fileName = "Data", menuName = "ScriptableObject/PlayerParameter")]
    public class PlayerParameter : ScriptableObject
    {
        [SerializeField] private float rotateSpeed = 3f;
        public float RotateSpeed => rotateSpeed;
        [SerializeField] private float acceleration = 0.9f;
        public float Acceleration => acceleration;
        [SerializeField] private float minVelocity = 3f;
        public float MinVelocity => minVelocity;
        [SerializeField] private float pivotRadius = 1f;
        public float PivotRadius => pivotRadius;
        [SerializeField] private float boostAngle;
        public float BoostAngle => boostAngle;
    }
}