using System;
using System.Collections;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;

public class AnimationsMain : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    private Vector2 _input;
    [SerializeField] private float interactRange = 0.22f;
    [SerializeField] private LayerMask pushableLayer;

    private ObstaclePullPushMain _ObstaclePullPushMain;
    private PlayerController _PlayerController;
    private CharacterController _characterController;


    // [SerializeField] private Transform playerTransform;
    private float distanciaAnterior;

    void Start()
    {
        _ObstaclePullPushMain = GetComponent<ObstaclePullPushMain>();
        _characterController = GetComponent<CharacterController>(); 

        distanciaAnterior = Vector3.Distance(transform.position, _ObstaclePullPushMain.boxTransform.position);
    }
    void Update()
    {
        //float distanciaAtual = Vector3.Distance(playerTransform.position, _ObstaclePullPushMain.boxTransform.position);

        PullPush();

        if (Input.GetKeyUp(KeyCode.E))
        {
            _animator.SetBool("isPulling", false);
            _animator.SetBool("isPushing", false);
        }
        if (_input == Vector2.zero)
        {
            _animator.SetBool("isWalking", false);
        }

        //distanciaAnterior = distanciaAtual;
    }

    void LateUpdate()
    {
        if (_characterController.isGrounded)
        {
            _animator.SetBool("isJumping", false);
        }
    }

    public void Crouch(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            _animator.SetBool("isCrouching", true);
        }
        if (context.canceled)
        {
            _animator.SetBool("isCrouching", false);
        }
    }

    public void Walk(InputAction.CallbackContext context)
    {
        if (_ObstaclePullPushMain.isGrabbing) return;

        _input = context.ReadValue<Vector2>();
        if (_input != Vector2.zero)
        {
                _animator.SetBool("isWalking", true);
        }
        else
        {
            _animator.SetBool("isWalking", false);
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if(_characterController.isGrounded)
        {
            _animator.SetBool("isJumping", true);
        }
    }

    public void PullPush()
    {
        bool _touchingObject = Physics.Raycast(transform.position, transform.forward, interactRange, pushableLayer);
        
        float distanciaAtual = Vector3.Distance(transform.position, _ObstaclePullPushMain.boxTransform.position);
        float distanciaAtualRound = Mathf.Round(distanciaAtual * 1000f);

        if(_ObstaclePullPushMain.isGrabbing)
        {
            //StartCoroutine(redefinir());
            
            if(distanciaAnterior - distanciaAtualRound <= 10) // aproximando
            {
                _animator.SetBool("isPushing", true);
                _animator.SetBool("isPulling", false);

                Debug.Log("distancia anterior" + distanciaAnterior);
                Debug.Log("distancia atual" + distanciaAtualRound);
            }
            else if(distanciaAnterior - distanciaAtualRound >= 20) // afastando
            {
                _animator.SetBool("isPulling", true);
                _animator.SetBool("isPushing", false);

                Debug.Log("distancia anterior" + distanciaAnterior);
                Debug.Log("distancia atual" + distanciaAtualRound);
            }
        }

        if (Time.frameCount % 10 == 0)
        {
            distanciaAnterior = distanciaAtualRound;
        }
    }
}