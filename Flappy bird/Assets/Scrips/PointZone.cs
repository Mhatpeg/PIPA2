using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // asegúrate de que el pájaro tenga el tag "Player"
        {
            Manager.instance.AddScore(1);
        }
    }
}