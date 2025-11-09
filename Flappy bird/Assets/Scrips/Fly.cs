using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fly : MonoBehaviour
{
    public float velocity = 2;
    public float rotationSpeed = 25;
    public Rigidbody2D rb;

    [Header("Sonido de Salto")]
    public AudioClip sonidoSalto; 
    private AudioSource audioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>(); 
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>(); 
            audioSource.playOnAwake = false;
        }
    }

    void Update()
    {
        // Salto mientras mantienes presionado espacio
        if (Input.GetKey(KeyCode.Space))
        {
            rb.velocity = Vector2.up * velocity;
        }

        // 🔊 Sonido solo al presionar
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (sonidoSalto != null)
            {
                audioSource.PlayOneShot(sonidoSalto);
            }
        }

        // rotación del pájaro
        transform.rotation = Quaternion.Euler(0, 0, rb.velocity.y * rotationSpeed * Time.deltaTime * 300);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        FindAnyObjectByType<Manager>().GameOver();
    }
}