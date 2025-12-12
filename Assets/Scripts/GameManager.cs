using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private GameObject[] obstaclePrefabs;
    private int obstaclePrefabsCount = 0;
    private List<GameObject> obstacles;
    private List<GameObject> obstaclesToDestroy;

    [SerializeField]
    private Transform deadZone;

    private float forwardInput;
    [SerializeField]
    private float speed = 50.0f;

    [SerializeField]
    private bool isTimeToSpawn = false;
    [SerializeField]
    private float spawnRate = 10.0f;
    private float distance = 0;

    private System.Random random;

    IEnumerator Start()
    {
        obstaclePrefabsCount = obstaclePrefabs.Length;
        obstacles = new List<GameObject>();
        obstaclesToDestroy = new List<GameObject>();
        random = new System.Random();

        while (true)
        {
            yield return new WaitForSeconds(1f);
            clearObstacles();
        }
    }

    void OutputTime()
    {
        Debug.Log(Time.time);
    }

    // Update is called once per frame
    void Update()
    {
        forwardInput = (Input.GetAxis("Vertical1") + Input.GetAxis("Vertical") > 0) ? 1 : 0;

        if (forwardInput != 0) {
            foreach (var obstacle in obstacles)
            {
                obstacle.transform.Translate(Vector3.forward * Time.deltaTime * speed * forwardInput);
            }

            if (isTimeToSpawn)
            {
                spawnObstacle();
                isTimeToSpawn = false;
            }

            distance += Time.deltaTime * speed * forwardInput;
            if (distance > spawnRate)
            {
                distance = 0;
                isTimeToSpawn = true;
            }
        }
    }

    private void clearObstacles()
    {
        foreach (var obstacle in obstacles)
        {
            if (obstacle.transform.position.z < deadZone.transform.position.z)
            {
                obstaclesToDestroy.Add(obstacle);
            }
        }

        foreach (var obstacle in obstaclesToDestroy) {
            obstacles.Remove(obstacle);
            Destroy(obstacle);
        }

        obstaclesToDestroy.Clear();
    }

    private void spawnObstacle()
    {
        var obstacle = Instantiate(obstaclePrefabs[random.Next(0, obstaclePrefabsCount)], transform.position, transform.rotation);
        obstacles.Add(obstacle);
    }
}
