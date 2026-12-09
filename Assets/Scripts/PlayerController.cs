using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimentação")]
    private Vector2 _input;
    private CharacterController _characterController;
    private Vector3 _direction;
    private float _gravity = -9.81f;
    private float _velocity;
    [SerializeField] private float gravityMultiplier = 1f;
    [SerializeField] private float speed = 7f;
    [SerializeField] private float jumpPower;
    private float _currentVelocity;
    private float _externalSpeedMultiplier = 1f;

    [Header("Borda do mapa")]
    [SerializeField] private float limiteFundo;
    [SerializeField] private float limiteBorda;

    [Header("Rotação")]
    [SerializeField] private float smoothTime = 0.05f;
    [SerializeField] private LayerMask pushableLayer;
    [SerializeField] private float interactRange = 0.25f;

    [Header("Agachar")]
    [SerializeField] private float crouchHeight = 1f;
    private float _standingHeight;
    private Vector3 _standingCenter;
    public bool isCrouching;

    [Header("Morte")]
    [SerializeField] private CheckpointManager _checkpointManager;
    private bool _isHandlingDeath;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _standingHeight = _characterController.height;
        _standingCenter = _characterController.center;
    }

    private void Update()
    {
        ApplyGravity();
        Rotation();

        bool touchingObject = Physics.CheckSphere(
            transform.position, interactRange, pushableLayer);

        if (Input.GetKey(KeyCode.E) && touchingObject)
            speed = 1f;
        else if (Input.GetKey(KeyCode.LeftShift) && IsGrounded())
            speed = 1f;
        else
            speed = 7f;

        _characterController.Move(
            _direction * speed * _externalSpeedMultiplier * Time.deltaTime);

        ChecarLimites();

        _standingHeight = _characterController.height;
        _standingCenter = _characterController.center;
    }

    // Chamado pelo Input System: apenas atualiza a direção de entrada.
    public void Move(InputAction.CallbackContext context)
    {
        _input = context.ReadValue<Vector2>();
        _direction.x = _input.x;
        _direction.z = _input.y;
    }

    private void ApplyGravity()
    {
        if (IsGrounded() && _velocity < 0f)
            _velocity = -1f;
        else
            _velocity += _gravity * gravityMultiplier * Time.deltaTime;

        _direction.y = _velocity;
    }

    public void Jump(InputAction.CallbackContext context)
    {
        bool touchingObject = Physics.CheckSphere(
            transform.position, interactRange, pushableLayer);

        if (Input.GetKey(KeyCode.E) && touchingObject) return;
        if (Input.GetKey(KeyCode.LeftShift)) return;
        if (!context.started || !IsGrounded()) return;

        _velocity += jumpPower;
    }

    public void Crouch(InputAction.CallbackContext context)
    {
        if (!IsGrounded()) return;

        if (context.started)
        {
            SetCrouch(true);
            isCrouching = true;
        }
        else if (context.canceled)
        {
            SetCrouch(false);
            isCrouching = false;
        }
    }

    private void SetCrouch(bool crouching)
    {
        float newHeight = crouching ? crouchHeight : _standingHeight;
        float heightDiff = _standingHeight - newHeight;

        _characterController.height = newHeight;
        _characterController.center =
            _standingCenter - new Vector3(0f, heightDiff / 2f, 0f);
    }

    private void ChecarLimites()
    {
        if (transform.position.z > limiteFundo)
        {
            Debug.Log("Passou");
            transform.position = new Vector3(
                transform.position.x, transform.position.y, limiteFundo);
        }
        else if (transform.position.z < limiteBorda)
        {
            transform.position = new Vector3(
                transform.position.x, transform.position.y, limiteBorda);
        }
    }

    private bool IsGrounded() => _characterController.isGrounded;

    public void Rotation()
    {
        bool touchingObject = Physics.CheckSphere(
            transform.position, interactRange, pushableLayer);

        interactRange = Input.GetKey(KeyCode.E) ? 0.5f : 0.25f;

        if (_input.sqrMagnitude == 0f || touchingObject) return;

        float targetAngle =
            Mathf.Atan2(_direction.x, _direction.z) * Mathf.Rad2Deg;

        float angle = Mathf.SmoothDampAngle(
            transform.eulerAngles.y, targetAngle,
            ref _currentVelocity, smoothTime);

        transform.rotation = Quaternion.Euler(0f, angle, 0f);
    }

    //Define um multiplicador externo de velocidade, por exemplo lama/teia.
    public void SetExternalSpeedMultiplier(float multiplier)
    {
        _externalSpeedMultiplier = Mathf.Clamp(multiplier, 0.05f, 1f);
    }

    public void ResetVerticalVelocity()
    {
        _velocity = 0f;
        _direction.y = 0f;
    }

    public void Die()
    {
        if (_isHandlingDeath) return;
        _isHandlingDeath = true;

        if (_checkpointManager == null)
            _checkpointManager = FindFirstObjectByType<CheckpointManager>();

        if (_checkpointManager != null)
            _checkpointManager.OnPlayerDied(this);
        else
            Debug.LogWarning("PlayerController: CheckpointManager não encontrado.", this);

        _isHandlingDeath = false;
    }
}
