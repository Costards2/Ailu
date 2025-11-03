using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Move : MonoBehaviour
{
    CharacterController controller;

    public Transform followTransform;
    public Camera camera;

    Vector3 forward, strafe, vertical;
    public Animator animator;

    [Header("INPUTS")]
    public KeyCode jumpInputKey = KeyCode.Space;
    Vector3 input;

    [Header("MOVE RELATED")]
    public float walkSpeed = 4f;
    public float acceleration = 20f;
    Vector3 currentVelocity;
    Vector3 groundVelocity = Vector3.zero;

    [Header("JUMP RELATED")]
    public float maxJumpHeight = 2f;
    public float timeToMaxHeight = 0.5f;
    float gravity;
    float jumpSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        camera = FindFirstObjectByType<Camera>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        CalculateGravity();
    }

    public void Update()
    {
        // Captura os eixos de entrada
        input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical")).normalized;

        // Calcula direção com base na câmera
        Vector3 cameraForward = camera.transform.forward;
        Vector3 cameraRight = camera.transform.right;

        cameraForward.y = 0;
        cameraRight.y = 0;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 moveDir = (cameraForward * input.z + cameraRight * input.x).normalized;

        Debug.Log(moveDir);

        // Aplica suavização na velocidade de movimentação
        groundVelocity = Vector3.SmoothDamp(groundVelocity, moveDir * walkSpeed, ref currentVelocity, 1 / acceleration);

        // Aplica gravidade
        vertical += gravity * Time.deltaTime * Vector3.up;

        // Pula se estiver no chão
        animator.SetBool("grounded", controller.isGrounded);
        if (controller.isGrounded)
        {
            vertical = Vector3.down;

            if (Input.GetKeyDown(jumpInputKey))
            {
                vertical = jumpSpeed * Vector3.up;
            }
        }

        // Rotacao
        if (moveDir.magnitude > 0.1f)
        {
            animator.SetBool("moving", true);

            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);

        }
        else if (controller.velocity == Vector3.zero)
        {
            animator.SetBool("moving", false);
        }

        //Animator Jump
        if (controller.velocity.y > 0 && !controller.isGrounded)
        {
           // animator.SetBool("grounded", controller.isGrounded);
        }
        else if (controller.velocity.y < -20 && !controller.isGrounded)
        {
            //animator.SetBool("grounded", controller.isGrounded);
        }
            controller.Move((groundVelocity + vertical) * Time.deltaTime);

        if (Input.GetButtonDown("Fire1"))
        {
            animator.SetTrigger("attack");
        }
    }

    void CalculateGravity()
    {
        //Velocity = (v) / Gravity = (g) / Time = (t) / Maximum height = (H)
        //Kinematic Oblique Equation 
        //H = H* + vt + gt^2 / 2
        //However initial velocity and height are zero because we are on the ground 
        //H = gt^2 / 2
        //But after some algebraic manipulation I got:
        //g = 2H / t^2
        //as for the velocity:
        //V = gt

        gravity = (-2 * maxJumpHeight) / (timeToMaxHeight * timeToMaxHeight);
        jumpSpeed = (2 * maxJumpHeight / timeToMaxHeight);
    }

    public void SetPosition(Vector3 position)
    {
        controller.enabled = false;
        transform.position = position;
        controller.enabled = true;
    }

    private void OnValidate()
    {
        CalculateGravity();
    }

    public void Attack()
    {
        animator.Play("Attack");
    }
}