using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour, I_Interactable
{
    [SerializeField] private GameObject overlay;

    protected bool locked = false;
    private Camera mainCamera;
    
    protected virtual void Awake()
    {
        mainCamera = Camera.main;
        overlay.SetActive(false);
    }

    public void ToggleOverlay(bool state)
    {
        if (locked) return;
        overlay.SetActive(state);
    }
    public virtual void Interact()
    {
        
    }

    private void LateUpdate()
    {
        if (overlay.activeInHierarchy)
            overlay.transform.LookAt(overlay.transform.position + mainCamera.transform.forward);
    }
}
