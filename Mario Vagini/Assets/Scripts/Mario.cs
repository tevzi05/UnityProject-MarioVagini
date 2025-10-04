using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.InputSystem;
using UnityEngine;

public class Mario : MonoBehaviour
{
    private Vector2 inputvector; //с помощью этого инвалид передвигается по осям координат
    private float movespeed = 4f;
    private float jumpForce = 5f;
    private bool isGround;
    public LayerMask Ground;
    public Transform groundCheck;
    public float checkRadius = 0.01f;
    private bool faceRight = true;

    


    private Rigidbody2D rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }



    private void Update()  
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

    }
    private void Jump()
    {
        rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);

    }

    private void checkingGround()
    {
        isGround = Physics2D.OverlapCircle(groundCheck.position, checkRadius, Ground);
    }

    void ReflectPlayer() //поворот марио вагини
    {
        if(inputvector.x > 0 && faceRight == false || 
            inputvector.x < 0 && faceRight == true)
        {
            Vector3 temp = transform.localScale;
            temp.x *= -1;
            transform.localScale = temp;
            faceRight = !faceRight;
        }
    }
}

