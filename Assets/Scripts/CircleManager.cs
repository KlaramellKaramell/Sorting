using UnityEngine;
using System.Collections.Generic;
using System.IO;


public class CircleManager : MonoBehaviour
{
    [SerializeField] CircleMovement circlePrefab;
    [SerializeField] private Transform patientZero;
    private const int SpawnAmount = 100;
    private float spawnTimer;
    private int switchTimer;
    private List<double> milliseconds;
    private List<double> timeKeeper;
    private CircleMovement[] circlesArray;
    private List<SortingMethod> sortingMethods;
    private int sortingMethodIndex;
    [SerializeField] private int circleCounter;
    private string fileName = "C:\\Users\\floer\\OneDrive\\Dokument\\GitHub\\Sorting\\Assets\\ExperimentResultat.txt";
    
    
    void Start()
    {
        spawnTimer = 3;
        circlesArray = new CircleMovement[10000];
        sortingMethods = new List<SortingMethod>{ SortingMethod.InsertSort,  SortingMethod.MergeSort, SortingMethod.QuickSort };
        milliseconds = new List<double>();
        timeKeeper = new List<double>();
    }
    
    void Update()
    {
        SwitchAlgorithm();
        for (int i = 0; i < circleCounter; i++)
        {
            circlesArray[i].UpdateDistance(patientZero);
        }
        double start = Time.realtimeSinceStartupAsDouble;
        Algorithm.StartAlgorithm(circlesArray, circleCounter);
        double end = Time.realtimeSinceStartupAsDouble;
        double duration = (end - start) * 1000;
        if (duration >= 100)
        {
            sortingMethods.Remove(sortingMethods[sortingMethodIndex]);
        }
        milliseconds.Add(duration);
        ChangeColor(circlesArray, circleCounter);
        
        if (spawnTimer < 3) return;
        spawnTimer = 0;
        timeKeeper.Add(circleCounter);
        
        //PrintResults();
        Spawn();
    }

    private void SwitchAlgorithm()
    { 
        switchTimer++;
        if (switchTimer < 150) return;
        AverageTime();
        sortingMethodIndex = (sortingMethodIndex + 1) % sortingMethods.Count;
        Algorithm.sortingMethod = sortingMethods[sortingMethodIndex];
        switchTimer = 0;
        spawnTimer++;
    }

    void AverageTime()
    {
        double sum = 0;
        int amount = milliseconds.Count;
        for (int i = 0; i < amount; i++)
        {
            sum += milliseconds[i];
        }
        milliseconds.Clear();
        double averageTime = sum / amount;
        timeKeeper.Add(averageTime);
    }
    
    private void PrintResults()
    {
        using StreamWriter streamWriter = new StreamWriter(fileName);
        streamWriter.WriteLine(Algorithm.sortingMethod + ": ");
        for(int i = 0; i < timeKeeper.Count; i++)
        {
            if (i > 201)
            {
                break;
            }
            streamWriter.Write(timeKeeper[i]);
            streamWriter.WriteLine();
        }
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
                circles[index].spriteRenderer.color = Color.gray;
                index++;
            }
            circles[index].spriteRenderer.color = Color.white;
            index++;
        }
    }
}


