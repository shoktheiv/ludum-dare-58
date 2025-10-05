using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Room : MonoBehaviour
{
    public int numberOfTrash;
    public Transform[] edges;

    private void Start()
    {
        for (int i = 0; i < numberOfTrash; i++)
        {
            GameObject trash = Instantiate(GameManager.instance.trash, GetRandomPosition(), Quaternion.identity);
        }
    }

    private Vector3 GetRandomPosition()
    {
        var x = Random.Range(edges[0].position.x, edges[1].position.x);
        var y = Random.Range(edges[0].position.y, edges[1].position.y);
        var z = Random.Range(edges[0].position.z, edges[1].position.z);
        return new Vector3(x, y, z);
    }
}
