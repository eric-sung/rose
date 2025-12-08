using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class NewBehaviourScript : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

    [Header("Button Setting")]
    public float shrinkAmount = 0.9f;

    public void OnPointerDown(PointerEventData eventData)
    {
        Vector3 originalScale = transform.localScale;

        
        this.transform.localScale = new Vector3(originalScale.x * shrinkAmount, originalScale.y * shrinkAmount, originalScale.z * shrinkAmount);
        
    }
 
    public void OnPointerUp(PointerEventData eventData)
    {
        Vector3 originalScale = transform.localScale;

        
        this.transform.localScale = new Vector3(originalScale.x / shrinkAmount, originalScale.y / shrinkAmount, originalScale.z / shrinkAmount);
    }
}
