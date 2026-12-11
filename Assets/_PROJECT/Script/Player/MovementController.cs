using UnityEngine;
using UnityEngine.InputSystem;

public class MovementController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintSpeedMultiplier = 1.5f;
    [SerializeField] private float accelerationSpeed = 50f; 
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = 2f;
    [SerializeField] private float groundedThreshold = 0.1f;
    
    [Header("References")] 
    [SerializeField] private CameraController cameraController;

    [Header("Input")] 
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference sprintAction;
    
    #region garbage optimizations
    private CharacterController _characterController;
    private Rigidbody _rb;
    private MainController _mainController;

    private Transform _ownerTransform;
    private Transform _cameraTransform;
    
    private Vector3 _xVelocity;
    private float _yVelocity;
    private Vector3 _velocity;
    private Vector2 _input;

    private float _targetSpeed;
    private Vector3 _camForward;
    private Vector3 _camRight;
    private Vector3 _moveDir;
    
    private bool _sprinting;
    #endregion

    #region Set up inputs
    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
        sprintAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        jumpAction.action.Disable();
        sprintAction.action.Disable();
    }
    #endregion

    public void INIT(MainController main)
    {
        _mainController = main;
        _characterController = main.Owner.GetComponent<CharacterController>();
        _rb = main.Owner.GetComponent<Rigidbody>();
        _ownerTransform = main.Owner.transform;
        cameraController.SetPlayer(main.Owner);
    }
    
    private void Awake() 
    {
        _cameraTransform = cameraController.transform;
    }

    private void Update()
    {
        if (_mainController == null || _mainController.EntityState == EntityState.Dead) return;
        UpdateHorizontalMovement();
        UpdateVerticalMovement();
        UpdateRotation();
        AnimationCheck();
        
        _velocity = _xVelocity + Vector3.up * _yVelocity;
        _characterController.Move(_velocity * Time.deltaTime);
    }

    private void AnimationCheck()
    {
        if (_xVelocity.magnitude> 0.01f)
        {
            _mainController.AnimationController.ChangeAnimState(AnimationState.Run);
        }
        else
        {
            _mainController.AnimationController.ChangeAnimState(AnimationState.Idle);
        }

        if (!_characterController.isGrounded)
        {
            _mainController.AnimationController.ChangeAnimState(AnimationState.Jump);
        }
    }

    private void UpdateHorizontalMovement()
    {
        _input = moveAction.action.ReadValue<Vector2>();
        _targetSpeed = moveSpeed;
        
        _camForward = _cameraTransform.forward;
        _camRight = _cameraTransform.right;
        _camForward.y = 0f;
        _camRight.y = 0f;
        _camForward.Normalize();
        _camRight.Normalize();
        
        _moveDir = _camForward * _input.y + _camRight * _input.x;
        _moveDir = Vector3.ClampMagnitude(_moveDir, 1f);
        
        _xVelocity = Vector3.MoveTowards(_xVelocity, _moveDir * _targetSpeed, accelerationSpeed * Time.deltaTime);
    }

    private void UpdateVerticalMovement()
    {
        if (_characterController.isGrounded && _yVelocity < 0f)
        {
            _yVelocity = groundedThreshold;
        }

        if (_characterController.isGrounded && jumpAction.action.triggered)
        {
            _yVelocity = Mathf.Sqrt(jumpHeight * -2f * -gravity);
        }
        
        _yVelocity += -gravity * Time.deltaTime;
    }
    

    private void UpdateRotation()
    {
        if (_moveDir.sqrMagnitude > 0.01f)
        {
            _ownerTransform.rotation = Quaternion.Slerp(_ownerTransform.rotation, Quaternion.LookRotation(_moveDir), Time.deltaTime * rotationSpeed);
        }
    }

    public void Death()
    {
        _rb.isKinematic = true;
    }
}
