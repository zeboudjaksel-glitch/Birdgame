using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BombHit : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Only react to arrows
        if (collision.gameObject.CompareTag("Arrow"))
        {
            gameObject.SetActive(false); 
        }
    }
}

