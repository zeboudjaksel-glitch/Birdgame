using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipemovement : MonoBehaviour
{
    private float baseSpeed = 6f; // Vitesse de base des tuyaux
    private float movespeed;
    private float deadzone = -46;
    private float spawnrate1 = 3.2f;
    private score0script score;
    private pipeswanning spawnrate;
    void Start()
    {

        score = GameObject.FindGameObjectWithTag("Logic").GetComponent<score0script>();
        spawnrate = GameObject.FindGameObjectWithTag("spawn").GetComponent<pipeswanning>();
        movespeed = baseSpeed;
        spawnrate.spawnrate = spawnrate1;
    }

    void Update()
    {
        movespeed = baseSpeed + score.score / 10f;


        if (spawnrate.spawnrate >= 1.5)
        {
            spawnrate.spawnrate = spawnrate1 - score.score / 50f;
            print(spawnrate.spawnrate);

            transform.position += Vector3.left * (movespeed * Time.deltaTime);
            if (transform.position.x < deadzone)
            {
                Destroy(gameObject);
            }
        }
    }
}
