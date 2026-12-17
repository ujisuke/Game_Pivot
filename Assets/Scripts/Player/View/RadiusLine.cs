using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player.View
{
    public class RadiusLine : MonoBehaviour
    {
        [SerializeField] private GameObject lineFactorPrefab;
        [SerializeField] private GameObject lineBasePrefab;
        [SerializeField] private float factorDistance = 0.3f;
        [SerializeField] private GameObject pivotPrefab;

        private GameObject currentLineBase;
        private GameObject currentPivot;

        public void Make(Vector2 pivotPosition)
        {
            float length = Vector2.Distance(pivotPosition, transform.position);
            currentLineBase = Instantiate(lineBasePrefab);
            currentLineBase.transform.position = 0.5f * (pivotPosition + (Vector2)transform.position);
            currentLineBase.transform.localScale = new Vector2(1f, length);

            int i = 0;
            int c = (int)(length / factorDistance);
            if(c != 0)
                for(float x = 0; x < length; x += factorDistance)
                {
                    GameObject factorInstance = Instantiate(lineFactorPrefab);
                    factorInstance.transform.position = (Vector2)currentLineBase.transform.position + new Vector2(-0.5f * length + x, 0f);
                    factorInstance.transform.parent = currentLineBase.transform;
                    factorInstance.GetComponent<LineFactor>().Initialize(i, c);
                    i++;
                }

            currentPivot = Instantiate(pivotPrefab);
            currentPivot.transform.position = pivotPosition;

            float angle = Vector2.SignedAngle(Vector2.right, (Vector2)transform.position - pivotPosition);
            currentLineBase.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        public void Rotate(Vector2 pivotPosition)
        {
            currentLineBase.transform.position = 0.5f * (pivotPosition + (Vector2)transform.position);
            float angle = Vector2.SignedAngle(Vector2.right, (Vector2)transform.position - pivotPosition);
            currentLineBase.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        public void DestroyLine()
        {
            Destroy(currentLineBase);
            Destroy(currentPivot);
        }

        public void ReMake()
        {
            if(currentPivot == null)
                return;
            Vector2 pivotPosition = currentPivot.transform.position;
            DestroyLine();
            Make(pivotPosition);
        }
    }
}