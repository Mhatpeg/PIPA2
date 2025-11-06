using System.Collections;
using System.Collections.Generic;
using UnityEditor.Callbacks;
using UnityEngine;

public class Fly : MonoBehaviour
{
    public float velocity = 2;
    public Rigidbody2D rb;
    public float rotationSpeed = 25;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Animator animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            rb.velocity = Vector2.up * velocity;
        }
        transform.rotation = Quaternion.Euler(0, 0, rb.velocity.y * rotationSpeed * Time.deltaTime * 300);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        FindAnyObjectByType<Manager>().GameOver();
    }
}
