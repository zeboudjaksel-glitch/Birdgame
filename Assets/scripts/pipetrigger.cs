using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;


public class pipetrigger : MonoBehaviour
{
    public score0script logic;
   
    

    // Start is called before the first frame update
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<score0script>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    

private  void OnTriggerEnter2D(Collider2D collision)
{
        
        if (collision.gameObject.layer == 3)
        {
            logic.addscore();
           

           
        }
    }



}
    

