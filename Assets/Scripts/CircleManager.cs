using UnityEngine;
using System.Collections.Generic;

public class CircleManager : MonoBehaviour
{
    [SerializeField] CircleMovement circlePrefab;
    [SerializeField] private Transform patientZero;
    private const int SpawnAmount = 100;
    private float spawnTime;
    private List<double> milliseconds;
    private CircleMovement[] circlesArray;
    private int circleCounter;
    
    
    void Start()
    {
        spawnTime = 5;
        circlesArray = new CircleMovement[10000];
        milliseconds = new List<double>();
    }
    
    void Update()
    {
        spawnTime += Time.deltaTime;
        for (int i = 0; i < circleCounter; i++)
        {
            circlesArray[i].UpdateDistance(patientZero);
        }
        double start = Time.realtimeSinceStartupAsDouble;
        Algorithm.StartAlgorithm(circlesArray, circleCounter);
        double end = Time.realtimeSinceStartupAsDouble;
        double duration = (end - start) * 1000;
        milliseconds.Add(duration);
        ChangeColor(circlesArray, circleCounter);
        
        if (spawnTime < 5) return;
        double averageTime = AverageTime();
        Debug.Log("Sort Time: " + averageTime);
        spawnTime = 0;
        Spawn();
    }
    double AverageTime()
    {
        double sum = 0;
        int amount = milliseconds.Count;
        for (int i = 0; i < amount; i++)
        {
            sum += milliseconds[i];
        }
        milliseconds.Clear();
        return sum / amount;
    }
    void Spawn()
    {
        CheckArrayCapacity();
        
        int counter = 0;
        while (counter < SpawnAmount)
        {
            circlesArray[circleCounter] = Instantiate(circlePrefab);
            circleCounter++;
            counter++;
        }
    }
    void CheckArrayCapacity()
    {
        if (circlesArray.Length > circleCounter) return;
        int newCapacity = circleCounter + 1000;
        CircleMovement[] newArray = new CircleMovement[newCapacity];
            
        int counter = 0;
        while (counter < circleCounter)
        {
            newArray[counter] = circlesArray[counter];
            counter++;
        }
        circlesArray = newArray;
    }
    private static void ChangeColor(CircleMovement[] circles, int counter)
    {
        int index = 0;
        while (index < counter)
        {
            while (index < counter / 2)
            {
                Debug.Log("grey");
                circles[index].spriteRenderer.color = Color.gray;
                index++;
            }
            Debug.Log("white");
            circles[index].spriteRenderer.color = Color.white;
            index++;
        }
    }
}
