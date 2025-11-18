using System;
using UnityEngine;

public class OutlineObject : MonoBehaviour
{
    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.enabled = false;
    }
    
    private void OnMouseOver()
    {
        lineRenderer.enabled = true;
    }
    
    private void OnMouseExit()
    {   
        lineRenderer.enabled = false;
    }
}
