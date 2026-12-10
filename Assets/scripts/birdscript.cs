using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class birdscript : MonoBehaviour
 {
public Rigidbody2D myrigidbody;
    public float flapstrength;
    public score0script logic;
    public bool isbirdalive = true;
    public GameObject jumpButton;
    int i = 0;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<score0script>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Application.platform == RuntimePlatform.Android) {
        jumpButton.SetActive(true);


        } else { 
        if (Input.GetKeyDown(KeyCode.Space) && isbirdalive)
        {
            myrigidbody.velocity = Vector2.up * flapstrength;
        }
        if (transform.position.y > 20 || transform.position.y < -20)
        {
            logic.gameover();
            isbirdalive = false;
        }
    }
}
  public void jump()
    {
        myrigidbody.velocity = Vector2.up * flapstrength;
    
        if (transform.position.y > 20 || transform.position.y< -20)
        {
            logic.gameover();
            isbirdalive = false;
        }
    }  
    
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (i == 0)
        {
            logic.gameover();
            isbirdalive = false;
            jumpButton.SetActive(false);
            Destroy(gameObject);
        }
    }
}
