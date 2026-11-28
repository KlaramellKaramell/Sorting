using UnityEngine;
using System.Collections.Generic;
using System.IO;


public class CircleManager : MonoBehaviour
{
    [SerializeField] CircleMovement circlePrefab;
    [SerializeField] private Transform patientZero;
    private const int SpawnAmount = 100;
    private int spawnTimer;
    private int activeAlgorithms;
    private int switchTimer;
    private List<double> milliseconds;
    private List<double> timeKeeper;
    private List<string> stoppedWorking;
    private CircleMovement[] circlesArray;
    private List<SortingMethod> sortingMethods;
    private int sortingMethodIndex;
    [SerializeField] private int circleCounter;
    
    
    void Start()
    {
        activeAlgorithms = 3;
        spawnTimer = activeAlgorithms;
        circlesArray = new CircleMovement[10000];
        sortingMethods = new List<SortingMethod>{ SortingMethod.InsertSort,  SortingMethod.MergeSort, SortingMethod.QuickSort };
        milliseconds = new List<double>();
        timeKeeper = new List<double>();
        stoppedWorking =  new List<string>();
    }
    
    void FixedUpdate()
    {
        if (sortingMethods.Count <= 0 || circleCounter > 10000)
        {
            PrintResults();
            Debug.Log("Results printed. Sorting methods: " + sortingMethods.Count);
            Application.Quit();
            return;
        }
        
        if (spawnTimer >= activeAlgorithms)
        {
            spawnTimer = 0;
            Spawn();
        }
        SwitchAlgorithm();
        for (int i = 0; i < circleCounter; i++)
        {
            circlesArray[i].UpdateDistance(patientZero);
        }
        RunAlgorithm();
        ChangeColor(circlesArray, circleCounter);
    }

    private void RunAlgorithm()
    {
        double start = Time.realtimeSinceStartupAsDouble;
        Algorithm.StartAlgorithm(circlesArray, circleCounter);
        double end = Time.realtimeSinceStartupAsDouble;
        double duration = (end - start) * 1000;
        milliseconds.Add(duration);
        if (duration >= 100)
        {
            milliseconds.Clear();
            stoppedWorking.Add(sortingMethods[sortingMethodIndex] + " stopped working at " + circleCounter + " entities. ");
            sortingMethods.Remove(sortingMethods[sortingMethodIndex]);
            activeAlgorithms--;
            if (sortingMethods.Count == 0) return;
            if (sortingMethodIndex >= sortingMethods.Count)
            {
                sortingMethodIndex = 0;
                spawnTimer = activeAlgorithms;
                switchTimer = 0;
                Algorithm.sortingMethod = sortingMethods[sortingMethodIndex];
            }
        }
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
        string path = Application.persistentDataPath + "/test.txt";
        
        using StreamWriter sw = new StreamWriter(path);
        for (int i = 0; i < stoppedWorking.Count; i++)
        {
            sw.WriteLine(stoppedWorking[i]);
        }
        sw.Write("EntityCount InsertSort MergeSort QuickSort");
        sw.WriteLine();
        for (int i = 0; i < timeKeeper.Count; i++)
        {
            sw.Write(timeKeeper[i]);
            if (i > 0 && (i + 1) % 4 == 0) 
            {
                sw.WriteLine();
            }
            else sw.Write(" ");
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
        timeKeeper.Add(circleCounter);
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


