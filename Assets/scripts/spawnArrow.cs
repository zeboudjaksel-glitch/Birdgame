using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class spawnArrow : MonoBehaviour

{
    private float lastClickTime = 0f;
    public float clickDelay = 0.1f;
    public GameObject arrow;
    public birdscript bird;
    public AudioSource scoreaudio;
    // Start is called before the first frame update
    void Start()
    {
     
    }

    // Update is called once per frame
    void Update()
    {
        if (UnityEngine.Input.GetKeyDown(KeyCode.Mouse0) && bird.isbirdalive)
        {
            if (lastClickTime == 0f)
            {
                SpawnArrow();
                lastClickTime=Time.time;
                scoreaudio.Play();
            } else
            if (Time.time >= lastClickTime + clickDelay)
            {
                SpawnArrow();
                lastClickTime = Time.time;
                scoreaudio.Play();
            }

        } }
        void SpawnArrow()
        {

            Instantiate(arrow, new Vector3(transform.position.x, transform.position.y, 0), transform.rotation);
        }
    }

