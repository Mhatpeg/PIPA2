using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PisoMove : MonoBehaviour
{
    public float speed = 2f;

    private float width;         
    private Vector3 startPos;    

    void Awake()
    {
        var sr = GetComponent<SpriteRenderer>();
        width = sr.bounds.size.x;
    }

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x <= startPos.x - width)
        {
            transform.position += Vector3.right * 1f * width;
        }
    }
}

