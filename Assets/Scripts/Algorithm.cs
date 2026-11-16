using UnityEngine;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;

public class Algorithm : MonoBehaviour
{
    public static SortingMethod sortingMethod;

    public static void StartAlgorithm(List<CircleMovement> circles)
    {
        switch (sortingMethod)
        {
            case SortingMethod.InsertSort: InsertSort(circles); break;
            case SortingMethod.QuickSort: QuickSort(circles, 0, circles.Count - 1); break;
        }
        ChangeColor(circles);
    }
    private static void InsertSort(List<CircleMovement> circles)
    {
        for (int i = 1; i < circles.Count; i++)
        {
            for (int j = i; 0 < j && circles[j].distance < circles[j - 1].distance; j--)
            {
                (circles[j - 1], circles[j]) = (circles[j], circles[j - 1]);
            }
        }
    }

    private static void QuickSort(List<CircleMovement> circles, int low, int high)
    {
        while (low < high)
        {
            int pivotIndex = Partition(circles, low, high);
            QuickSort(circles, low, pivotIndex-1);
            low = pivotIndex + 1;
        }
    }


    private static int Partition(List<CircleMovement> circles, int startIndex, int pivotIndex)
    {
        int switchIndex = startIndex - 1;
        
        while (startIndex < pivotIndex)
        {
            if (circles[startIndex].distance < circles[pivotIndex].distance)
            {
                switchIndex++;
                (circles[switchIndex], circles[startIndex]) = (circles[startIndex], circles[switchIndex]);
            }
            startIndex++;
        }
        
        /*
        int currentIndex = startIndex;
        while (currentIndex < pivotIndex)
        {
            if (circles[currentIndex].distance < circles[pivotIndex].distance)
            {
                switchIndex++;
                (circles[switchIndex], circles[currentIndex]) = (circles[currentIndex], circles[switchIndex]);
            }
            currentIndex++;
        }
        */
        (circles[switchIndex+1], circles[pivotIndex]) = (circles[pivotIndex], circles[switchIndex+1]);
        return switchIndex + 1;
    }

    private static void ChangeColor(List<CircleMovement> circles)
    {
        int index = 0;
        while (index < circles.Count)
        {
            while (index < circles.Count / 2)
            {
                circles[index].spriteRenderer.color = Color.gray;
                index++;
            }
            circles[index].spriteRenderer.color = Color.white;
            index++;
        }
    }
}

public enum SortingMethod
{
    InsertSort,
    QuickSort
}