using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hole : MonoBehaviour
{
    public string targetTag;
    bool isHolding;

    // getter
    public bool IsHolding()
    {
        return isHolding;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == targetTag)
        {
            isHolding = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == targetTag)
        {
            isHolding = false;
        }
    }

    void OnTriggerStay(Collider other)
    {
        Rigidbody r = other.gameObject.GetComponent<Rigidbody>();

        // ボールがどの方向にあるか計算
        Vector3 direction = other.gameObject.transform.position - transform.position;
        direction.Normalize();

        if (other.gameObject.tag == targetTag)
        {
            r.velocity *= 0.9f;
            // ForceMode.Acceleration:軽い物体も重い物体も同じ加速をする
            r.AddForce(direction * -20.0f, ForceMode.Acceleration);
        }
        else
        {

            r.AddForce(direction * 80.0f, ForceMode.Acceleration);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
