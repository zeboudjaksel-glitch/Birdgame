using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class arrowmovement : MonoBehaviour
{
    public float movespeed = 5;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.right * (movespeed * Time.deltaTime);
     
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {if (collision.gameObject.CompareTag("pipe")||collision.gameObject.CompareTag("bomb"))
        Destroy(gameObject);
    }
}
