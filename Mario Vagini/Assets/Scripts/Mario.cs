using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.InputSystem;
using UnityEngine;

public class Mario : MonoBehaviour
{

    public static Mario Instance {get; private set;} // создаем класс

    private Vector2 inputvector; //с помощью этого инвалид передвигается по осям координат
    private float movespeed = 4f;
    public float jumpForce = 5f;
    private bool isGround;
    public LayerMask Ground;
    public Transform groundCheck;
    public float checkRadius = 0.01f;
    private bool faceRight = true;
    private float minMovingSpeed = 0.1f;
    private bool isRunning = false;
    private bool isJumping = false;




    private Rigidbody2D rb;
    private void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
    }



    private void Update()  
    {
        HandleMovement();

    }


    private void HandleMovement()
    {
        ReflectPlayer();
        inputvector = new Vector2(0, 0); //да-да, я знаю что уже объявлял переменную и мог сразу присвоить начало координат, но кого это ебет

        if (Input.GetKey(KeyCode.S))
        {
            inputvector.y = -1f;
        }
        if (Input.GetKey(KeyCode.A))
        {
            inputvector.x = -1f;
        }
        if (Input.GetKey(KeyCode.D))
        {
            inputvector.x = 1f;
        }
        checkingGround(); //СУКА НЕ ТРОГАТЬ
        if (Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            Jump();

        }


        rb.linearVelocity = new Vector2(inputvector.x * movespeed, rb.linearVelocity.y);

        if (Mathf.Abs(inputvector.x) > minMovingSpeed || Mathf.Abs(inputvector.y) > minMovingSpeed) //проверка через координаты что персонаж вообще ходит
        {
            isRunning = true;
        }
        else
        {
            isRunning = false;
        }
    }
    

        public bool IsRunning() //необходим для возврата булева значения для анимации бега
        {
        return isRunning;
        }

    private void Jump()
    {
        rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
        isJumping = true;

    }

    public bool IsJumping() //необходим для возврата булева значения для анимации прыжка
    {
        return isJumping;
    }

    private void checkingGround()
    {
        bool wasGrounded = isGround;
        isGround = Physics2D.OverlapCircle(groundCheck.position, checkRadius, Ground);

        if (wasGrounded == false && isGround == true && isJumping)
        {
            isJumping = false;
        }
    }

    void ReflectPlayer() //поворот марио вагини
    {
        if (inputvector.x > 0 && faceRight == false ||
            inputvector.x < 0 && faceRight == true)
        {
            Vector3 temp = transform.localScale;
            temp.x *= -1;
            transform.localScale = temp;
            faceRight = !faceRight;
        }
    }

}

