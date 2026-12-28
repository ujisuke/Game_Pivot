using Player.Controller;
using Player.Data;
using Unity.Mathematics;
using UnityEngine;

namespace Player.Model
{
    public class PlayerModel
    {
        private readonly PlayerParameter playerParameter;
        private readonly Camera mainCamera;
        public float Angle { get; private set; } = 0f;
        public Vector2 Velocity { get; private set;} = new Vector2(5,0);
        public Vector2 PivotPosition { get; private set;}
        public bool IsLeftRotate { get; private set;} = true;
        private float boostCount = 0f;
        public bool IsBoosting => boostCount > 0f;
        
        public PlayerModel(PlayerParameter playerParameter, Camera mainCamera)
        {
            this.playerParameter = playerParameter;
            this.mainCamera = mainCamera;
        }

        public void Move()
        {
            Velocity = Velocity.normalized * math.max(Velocity.magnitude - playerParameter.Acceleration * Time.deltaTime, playerParameter.MinVelocity);
        }

        public void SetPivot(Vector2 mousePosition, bool isLeftClick)
        {
            PivotPosition = mainCamera.ScreenToWorldPoint(mousePosition);
            IsLeftRotate = isLeftClick;
        }

        public void Rotate(Vector2 playerPosition)
        {
            float angleValue = boostCount > 0f ? playerParameter.BoostAngle :
                180 * playerParameter.RotateSpeed / math.PI / Vector2.Distance(playerPosition, PivotPosition);
            Angle = IsLeftRotate ? angleValue : -angleValue;
            Vector2 velocityValue = Vector2.Perpendicular(playerPosition - PivotPosition).normalized * playerParameter.RotateSpeed;
            Velocity = IsLeftRotate ? velocityValue : -velocityValue;
        }

        public bool CanBeNewPivot(Vector2 mousePosition, bool isLeftClick)
        {
            if(isLeftClick != IsLeftRotate) 
                return true;
            Vector2 newPivotPosition = mainCamera.ScreenToWorldPoint(mousePosition);
            return (newPivotPosition - PivotPosition).magnitude > playerParameter.PivotRadius;
        }

        public void SetBoost(bool isBoost)
        {
            boostCount = isBoost ? 0.1f : math.max(boostCount - Time.deltaTime, 0f);
        }

        public void StopBoost()
        {
            boostCount = 0f;
        }
    }
}