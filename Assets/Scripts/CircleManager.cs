using UnityEngine;
using System.Collections.Generic;

public class CircleManager : MonoBehaviour
{
    [SerializeField] CircleMovement circlePrefab;
    [SerializeField] private Transform patientZero;
    private List<CircleMovement> circles;
    private const int SpawnAmount = 100;
    private float spawnTime;
    
    void Start()
    {
        circles = new List<CircleMovement>();
        spawnTime = 5;
    }
    
    void Update()
    {
        spawnTime += Time.deltaTime;
        for (int i = 0; i < circles.Count; i++)
        {
            circles[i].UpdateDistance(patientZero);
        }
        double start = Time.realtimeSinceStartupAsDouble;
        Algorithm.StartAlgorithm(circles);
        double end = Time.realtimeSinceStartupAsDouble;
        double duration = (end - start) * 1000;
        if (spawnTime < 5) return;
        Debug.Log("Sort Time: " + duration);
        spawnTime = 0;
        Spawn();
    }

    void Spawn()
    {
        for (int i = 0; i < SpawnAmount; i++)
        {
            circles.Add(Instantiate(circlePrefab));
            circles[i].UpdateDistance(patientZero);
        }
    }
}
