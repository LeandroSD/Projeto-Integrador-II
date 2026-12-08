using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Callbacks;
using System;

[RequireComponent(typeof(Rigidbody))]
public class EnemyIA1 : MonoBehaviour
{
    public float speed = 2f;
    public float patrolDistance = 4f;
    public float waitTime = 0.5f;

    Rigidbody rb;
    Vector3 startPos, axis;
    float startX, waitTimer;
    int dir = 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }
    void Start() => startX = transform.position.z;

    void FixedUpdate()
    {
        if (waitTimer > 0f)
        {
            waitTimer -= Time.fixedDeltaTime;
            return;
        }
    Vector3 pos = rb.position;
    pos.z += dir * speed * Time.fixedDeltaTime;

    if (Math.Abs(pos.z - startX) >= patrolDistance)
    {
        pos.z = startX + dir * patrolDistance;
        dir *= -1;
        waitTimer = waitTime;
    }
    rb.MovePosition(pos);
    }
}


