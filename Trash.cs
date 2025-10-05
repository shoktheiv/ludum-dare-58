using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trash : MonoBehaviour
{
    public LayerMask ground;
    private bool frozen = false;

    private void FixedUpdate()
    {
        Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 0.4f, ground);
        if (hit.collider)
        {
            GetComponent<Rigidbody>().velocity = Vector3.zero;
            GetComponent<Rigidbody>().useGravity = false;
            Destroy(this);
        }
    }
}
