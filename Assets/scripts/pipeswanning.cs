using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipeswanning : MonoBehaviour
{
    public float heightoffset = 10;
    public float heightoffset2 = 4;
    public float spawnrate=2;
    public int bombscoreThreshold = 15;
    private float timer=0;
    public GameObject pipe;
    public GameObject bomb;
    public score0script Score;
    [Range(0f, 1f)]
    public float bombChance = 0.2f;  
    void Start()
    {
     spawnpipe();

    }

    
    void Update()
    {
   if(timer < spawnrate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            
            spawnpipe();
           
            timer = 0;
        }


    }
   void spawnpipe()
    {
        float lowestpoint1 =transform.position.y - heightoffset;
        float highestpoint1 = transform.position.y + heightoffset;
        Instantiate(pipe,new Vector3(transform.position.x, Random.Range(lowestpoint1, highestpoint1), 0), transform.rotation);
        Transform bomb = null;

        foreach (Transform child in pipe.GetComponentsInChildren<Transform>(true))
        {
            if (child.CompareTag("bomb"))
            {
                bomb = child;
                break;
            }
        }

        if (bomb == null)
        {
          
            return;
        }
        bool scoreReached = Score.score >=bombscoreThreshold;
        bool showBomb = scoreReached && Random.value < bombChance;
        bomb.gameObject.SetActive(showBomb);
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == 6)
        {
        bomb.SetActive(false);
        }
    }
}

