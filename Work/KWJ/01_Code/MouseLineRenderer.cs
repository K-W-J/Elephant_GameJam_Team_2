using System;
using UnityEngine;

namespace Work.KWJ._01_Code.Script
{
    public class MouseLineRenderer : MonoBehaviour
    {
        [SerializeField] private LineRenderer lineRenderer;

        public void DrawMouseLine(Vector2 startMousePos, Vector2 currentMousePos)
        {
            lineRenderer.positionCount = 2;
            
            Vector3[] mousePositions = {startMousePos, currentMousePos};
            
            lineRenderer.SetPositions(mousePositions);
        }
        
        public void ClearMouseLine()
        {
            lineRenderer.positionCount = 0;
        }
    }
}