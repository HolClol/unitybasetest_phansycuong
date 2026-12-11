using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EntityState
{
    Alive,
    Dead,
}

public class MainController : MonoBehaviour, I_Damageable
{
    [Header("Controller References")]
    [SerializeField] private MovementController movementController;  public MovementController MovementController => movementController;
    [SerializeField] private AnimationController animationController; public AnimationController AnimationController => animationController;
    [SerializeField] private InteractionController interactionController; public InteractionController InteractionController => interactionController;
    [SerializeField] private UIController uiController; public UIController UIController => uiController;

    [Header("References")] 
    [SerializeField] private GameObject owner; public GameObject Owner => owner;
    
    [Header("DEBUG ONLY")]
    [SerializeField] private EntityState _entityState; public EntityState EntityState => _entityState;

    private void Awake()
    {
        movementController.INIT(this);
        animationController.INIT(this);
        interactionController.INIT(this);
        uiController.INIT(this);
        _entityState = EntityState.Alive;
        uiController.MainPanelToggle(false);
    }

    public void TakeDamage()
    {
        
    }

    public void InstaDeath()
    {
        Death();
    }

    private void Death()
    {
        _entityState = EntityState.Dead;
        AnimationController.ChangeAnimState(AnimationState.Death);
        movementController.Death();
        uiController.MainPanelToggle(true);
    }
}
