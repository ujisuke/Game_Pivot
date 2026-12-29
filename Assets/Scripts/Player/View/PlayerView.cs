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
        [SerializeField] private List<SpriteRenderer> afterImageList;
        private int afterImageCount = 0;
        private float time = 0f;
        [SerializeField] private Rigidbody2D rb;

        public void Initialize(PlayerController pC)
        {
            this.pC = pC;
            for(int i = 0; i < afterImageList.Count; i++)
                afterImageList[i].transform.parent = null;
            rb.transform.parent = null;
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
            afterImageCount = 0;
            time = 0f;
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
            if(!pC.PM.IsBoosting)
            {
                for(int i = 0; i < afterImageList.Count; i++)
                    afterImageList[i].color = new Color(1f, 1f, 1f, 0f);
                time = 0f;
                afterImageCount = 0;
                return;
            }
            time += Time.deltaTime;
            if(time < 0.02f)
                return;
            time = 0f;
            SetAfterImage();
        }

        public void StopRotate()
        {
            radiusLine.DestroyLine();
            energy.SetActive(false);
            for(int i = 0; i < afterImageList.Count; i++)
                afterImageList[i].color = new Color(1f, 1f, 1f, 0f);
            time = 0f;
            afterImageCount = 0;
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

        public void SetAfterImage()
        {
            afterImageList[afterImageCount % afterImageList.Count].transform.position = transform.position;
            afterImageList[afterImageCount % afterImageList.Count].transform.rotation = transform.rotation;
            afterImageList[afterImageCount % afterImageList.Count].transform.localScale = transform.localScale;

            for(int i = 0; i < math.min(afterImageCount, afterImageList.Count); i++)
                afterImageList[(afterImageCount + i) % afterImageList.Count].color = new Color(1f, 1f, 1f, 1f / afterImageList.Count * ((i - 1) % afterImageList.Count));

            afterImageCount++;
            if(afterImageCount >= 2 * afterImageList.Count)
                afterImageCount = afterImageList.Count;
        }

        public void UpdateRigidBody()
        {
            rb.MovePosition(transform.position);
        }
    }
}