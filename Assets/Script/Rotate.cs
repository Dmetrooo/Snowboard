using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
   [SerializeField] float torqueAmount =1f;
   [SerializeField] float counterTorqueAmount = -1f;
   [SerializeField] float boostSpeed = 30f;
   [SerializeField] float baseSpeed = 20f;
   [SerializeField] float slowSpeed = 10f;
    Rigidbody2D rb2d;
    SurfaceEffector2D surfaceEffector2D;
    bool canMove = true;
    
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindObjectOfType<SurfaceEffector2D>();
    }

    
    void Update()
    {
        surfaceEffector2D.speed = baseSpeed;
        if(canMove)
        {
        RotatePlayer();
        RespondToBoost();
        }
    }
    public void DisableControls()
    {
         
        {
            canMove = false;
        }
    }

    void RespondToBoost()
    {
       if(Input.GetKey(KeyCode.UpArrow))
       {
        surfaceEffector2D.speed = boostSpeed;
       }
       else if (Input.GetKey(KeyCode.DownArrow))
       {
        surfaceEffector2D.speed = slowSpeed;
       }
    }

    void RotatePlayer()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            rb2d.AddTorque(torqueAmount);
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            rb2d.AddTorque(counterTorqueAmount);
        }
    }
}
