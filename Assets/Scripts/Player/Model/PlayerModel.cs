using Player.Controller;
using Player.Data;
using Unity.Mathematics;
using UnityEngine;

namespace Player.Model
{
    public class PlayerModel
    {
        private readonly PlayerController pC;
        private Vector2 velocity = new Vector2(5,0);
        private Vector2 pivotPosition;
        private bool isLeftRotate = true;
        private float boostCount = 0f;
        public bool IsBoosting => boostCount > 0f;
        
        public PlayerModel(PlayerController pC) => this.pC = pC;
        public void Move()
        {
            Vector3 newVelocity = velocity.normalized * math.max(velocity.magnitude - pC.PlayerParameter.Acceleration * Time.deltaTime, pC.PlayerParameter.MinVelocity);
            pC.gameObject.transform.position += newVelocity * Time.deltaTime;
            velocity = newVelocity;
        }

        public void SetPivot(Vector2 mousePosition, bool isLeftClick)
        {
            pivotPosition = pC.MainCamera.ScreenToWorldPoint(mousePosition);
            isLeftRotate = isLeftClick;
        }

        public void Rotate()
        {
            float angleValue = boostCount > 0f ? pC.PlayerParameter.BoostAngle :
                180 * pC.PlayerParameter.RotateSpeed / math.PI / Vector2.Distance((Vector2)pC.gameObject.transform.position, pivotPosition);
            float angle = isLeftRotate ? angleValue : -angleValue;
            pC.gameObject.transform.RotateAround(pivotPosition, Vector3.forward, angle * Time.deltaTime);
            Vector2 velocityValue = Vector2.Perpendicular((Vector2)pC.gameObject.transform.position - pivotPosition).normalized * pC.PlayerParameter.RotateSpeed;
            velocity = isLeftRotate ? velocityValue : -velocityValue;
        }

        public bool CanBeNewPivot(Vector2 mousePosition, bool isLeftClick)
        {
            if(isLeftClick != isLeftRotate) 
                return true;
            Vector2 newPivotPosition = pC.MainCamera.ScreenToWorldPoint(mousePosition);
            return (newPivotPosition - pivotPosition).magnitude > pC.PlayerParameter.PivotRadius;
        }

        public void SetBoost(bool isBoost)
        {
            boostCount = isBoost ? 0.1f : math.max(boostCount - Time.deltaTime, 0f);
        }
    }
}