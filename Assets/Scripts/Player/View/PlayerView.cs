using System.Collections;
using System.Collections.Generic;
using Player.Controller;
using Unity.Mathematics;
using UnityEngine;

namespace Player.View
{
    public class PlayerView : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private RadiusLine radiusLine;
        [SerializeField] private GameObject rail;
        [SerializeField] private GameObject explosion;
        [SerializeField] private GameObject energy;
        private PlayerController pC;
        private Vector2 oldPivotPosition = new(-100f, -100f);
        private bool oldIsLeftRotate = false;

        public void Initialize(PlayerController pC)
        {
            this.pC = pC;
        }

        public void Move(Vector2 velocity)
        {
            if(rail.activeSelf)
                rail.SetActive(false);
            transform.position += (Vector3)velocity * Time.deltaTime;
        }

        public void InitializeToRotate(Vector2 newPivotPosition)
        {
            SetAngle(newPivotPosition);
            oldPivotPosition = newPivotPosition;
            oldIsLeftRotate = pC.PM.IsLeftRotate;
            radiusLine.Make(newPivotPosition);
            energy.SetActive(true);
        }

        private void SetAngle(Vector2 newPivotPosition)
        {
            float theta = Vector2.SignedAngle(Vector2.right, (Vector2)transform.position - pC.PM.PivotPosition);
            float phi = 270 + theta;
            transform.localScale = new Vector2(math.abs(transform.localScale.x) * (pC.PM.IsLeftRotate ? -1f : 1f), transform.localScale.y);
            transform.rotation = Quaternion.Euler(0f, 0f, phi);
            if(oldPivotPosition.x > -99f)
            {
                Vector2 oldToP = (Vector2)transform.position - oldPivotPosition;
                Vector2 oldToNew = newPivotPosition - oldPivotPosition;
                if(Vector2.Angle(oldToP, oldToNew) < 90f && pC.PM.IsLeftRotate != oldIsLeftRotate)
                    transform.localScale = new Vector2(transform.localScale.x, -transform.localScale.y);
            }
        }

        public void Rotate(Vector2 pivotPosition, float angle)
        {
            gameObject.transform.RotateAround(pivotPosition, Vector3.forward, angle * Time.deltaTime);
            radiusLine.Rotate(pivotPosition);
        }

        public void StopRotate()
        {
            radiusLine.DestroyLine();
            energy.SetActive(false);
        }

        public void DestroyObject(float delay)
        {
            StartCoroutine(DestroyCoroutine(delay));
        }

        private IEnumerator DestroyCoroutine(float delay)
        {
            PlayAnimation("Destroyed", delay);
            GameObject newExplosion = Instantiate(explosion);
            newExplosion.transform.position = transform.position;
            newExplosion.SetActive(true);
            yield return new WaitForSeconds(delay);
            Destroy(gameObject);
        }

        public void PlayAnimation(string clipName, float playTime = -1f)
        {
            animator.speed = playTime > 0f ? 1f / playTime : 1f;
            animator.Play(clipName);
        }

        public void Teleport(Vector2 to)
        {
            transform.position = to;
            SetAngle(oldPivotPosition);
            radiusLine.ReMake();
        }
    }
}