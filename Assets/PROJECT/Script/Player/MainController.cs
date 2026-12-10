using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainController : MonoBehaviour
{
    [Header("Controller References")]
    [SerializeField] private MovementController movementController;  public MovementController MovementController => movementController;
    [SerializeField] private AnimationController animationController; public AnimationController AnimationController => animationController;

    [Header("References")] 
    [SerializeField] private GameObject owner; public GameObject Owner => owner;

    private void Awake()
    {
        movementController.INIT(this);
        animationController.INIT(this);
    }
}
