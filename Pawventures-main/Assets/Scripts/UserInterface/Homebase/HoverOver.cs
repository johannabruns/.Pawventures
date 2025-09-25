using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// Shows or hides a UI panel on mouse hover.
public class HoverOver : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // The UI panel to show/hide on hover.
    public GameObject HoverPanel; 
    
    // Called by the EventSystem when the mouse pointer enters the UI element.
    public void OnPointerEnter (PointerEventData eventData)
    {
        HoverPanel.SetActive(true);
    }

    // Called by the EventSystem when the mouse pointer leaves the UI element.
    public void OnPointerExit (PointerEventData eventData)
    {
        HoverPanel.SetActive(false);
    }
}
