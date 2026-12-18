
using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpForce = 4f;
    
    
    private PlayerBaseState _currentState;
    private CharacterController _characterController;
    private Transform _cameraTransform;
    private float _verticalVelocity;
    
    public PlayerSprintState SprintState{get; private set;}
    public PlayerIdleState IdleState{get; private set;}
    public PlayerWalkState WalkState{get; private set;}
    public PlayerJumpState JumpState{get; private set;}


    public PlayerInputReader Input { get;private set; }
    public Animator Animator { get;private set; }
    
    public bool IsGrounded => _characterController.isGrounded;
    public float WalkSpeed => walkSpeed;
    public float SprintSpeed => sprintSpeed;
    public float VerticalVelocity => _verticalVelocity;


    private void Awake()
    {
        _characterController =  GetComponent<CharacterController>();
        Input = GetComponent<PlayerInputReader>();
        Animator = GetComponentInChildren<Animator>();
        _cameraTransform = Camera.main.transform;
    }

    public void Start()
    {
        SprintState = new PlayerSprintState(this);
        WalkState = new PlayerWalkState(this);
        IdleState = new PlayerIdleState(this);
        JumpState = new PlayerJumpState(this);
        
        SwitchState(IdleState);
    }

    public void SwitchState(PlayerBaseState newState)
    {
        _currentState?.Exit();
        _currentState = newState;
        _currentState?.Enter();
        
    }

    private void Update()
    {
        _currentState?.Update();
    }

    public void Move(float speed)
    {
        
     Vector3 forward = _cameraTransform.forward;
     Vector3 right = _cameraTransform.right;
     
     forward.y = 0;
     right.y = 0;
     
     forward.Normalize();
     right.Normalize();
     
     Vector3 moveDirection = forward * Input.MoveInput.y + right * Input.MoveInput.x;
     moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

     if (moveDirection.sqrMagnitude > 0.01f)
     {
         Quaternion lookRotation = Quaternion.LookRotation(moveDirection);
          transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);  
     }

     if (_characterController.isGrounded && _verticalVelocity < 0f)
     {
         _verticalVelocity = -2f;
     }
     else
     {
         _verticalVelocity += gravity * Time.deltaTime;
     }
     
     Vector3 velocity = moveDirection * speed;
     velocity.y = _verticalVelocity;
     _characterController.Move(velocity * Time.deltaTime);
    }

    public void Jump()
    {
        _verticalVelocity = jumpForce;
    }
    
}
