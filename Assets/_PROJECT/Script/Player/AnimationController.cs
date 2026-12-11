using UnityEngine;

public enum AnimationState
{
    Idle,
    Run,
    Jump,
    Death,
    Interact,
}

public class AnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;

    [Header("DEBUG ONLY")]
    [SerializeField] private AnimationState _currentState; public AnimationState CurrentState => _currentState;
    
    private MainController _mainController;

    public void INIT(MainController main)
    {
        _mainController = main;
    }
    
    public void ChangeAnimState(AnimationState newState)
    {
        if (_currentState == newState) return;

        // Play new animation
        animator.Play(newState.ToString());

        // Set the new state into current state
        _currentState = newState;
    }
}
