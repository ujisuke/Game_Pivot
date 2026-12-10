using Player.Controller;
using Player.Data;
using Unity.Mathematics;
using UnityEngine;

namespace Player.Model
{
    public class PlayerModel
    {
        private readonly PlayerController pC;
        public Vector2 Velocity { get; private set;} = new Vector2(5,0);
        public Vector2 PivotPosition { get; private set;}
        public bool IsLeftRotate { get; private set;} = true;
        private float boostCount = 0f;
        public bool IsBoosting => boostCount > 0f;
        
        public PlayerModel(PlayerController pC) => this.pC = pC;
        public void Move()
        {
            Vector3 newVelocity = Velocity.normalized * math.max(Velocity.magnitude - pC.PlayerParameter.Acceleration * Time.deltaTime, pC.PlayerParameter.MinVelocity);
            pC.gameObject.transform.position += newVelocity * Time.deltaTime;
            Velocity = newVelocity;
        }

        public void SetPivot(Vector2 mousePosition, bool isLeftClick)
        {
            PivotPosition = pC.MainCamera.ScreenToWorldPoint(mousePosition);
            IsLeftRotate = isLeftClick;
        }

        public void Rotate()
        {
            float angleValue = boostCount > 0f ? pC.PlayerParameter.BoostAngle :
                180 * pC.PlayerParameter.RotateSpeed / math.PI / Vector2.Distance((Vector2)pC.gameObject.transform.position, PivotPosition);
            float angle = IsLeftRotate ? angleValue : -angleValue;
            pC.gameObject.transform.RotateAround(PivotPosition, Vector3.forward, angle * Time.deltaTime);
            Vector2 velocityValue = Vector2.Perpendicular((Vector2)pC.gameObject.transform.position - PivotPosition).normalized * pC.PlayerParameter.RotateSpeed;
            Velocity = IsLeftRotate ? velocityValue : -velocityValue;
        }

        public bool CanBeNewPivot(Vector2 mousePosition, bool isLeftClick)
        {
            if(isLeftClick != IsLeftRotate) 
                return true;
            Vector2 newPivotPosition = pC.MainCamera.ScreenToWorldPoint(mousePosition);
            return (newPivotPosition - PivotPosition).magnitude > pC.PlayerParameter.PivotRadius;
        }

        public void SetBoost(bool isBoost)
        {
            boostCount = isBoost ? 0.1f : math.max(boostCount - Time.deltaTime, 0f);
        }
    }
}