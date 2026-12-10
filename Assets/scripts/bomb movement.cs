using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BombBob : MonoBehaviour
{
    public float moveRange = 1.5f;  // how far up and down the bomb travels from its center
    public float speed = 2f;        // how fast it bobs

    private Vector3 startLocalPos;

    void Start()
    {
        startLocalPos = transform.localPosition;
    }

    void Update()
    {
        float offset = Mathf.Sin(Time.time * speed) * moveRange;
        transform.localPosition = startLocalPos + Vector3.up * offset;
    }
}

