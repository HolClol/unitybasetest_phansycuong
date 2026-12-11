using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionController : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float InteractRadius = 2f;
    
    private SphereCollider _collider;
    private MainController _mainController;

    public void INIT(MainController main)
    {
        _mainController = main;
        _collider.radius = InteractRadius;
    }

    private void Awake()
    {
        _collider = GetComponent<SphereCollider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out I_Interactable interactable))
        {
            interactable.ToggleOverlay(true);
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out I_Interactable interactable))
        {
            interactable.ToggleOverlay(false);
        }
    }
}
