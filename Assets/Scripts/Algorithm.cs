using UnityEngine;

public enum SortingMethod
{
    InsertSort,
    QuickSort
}

public class Algorithm : MonoBehaviour
{
    public static SortingMethod sortingMethod;

    public static void StartAlgorithm(CircleMovement[] circles, int counter)
    {
        switch (sortingMethod)
        {
            case SortingMethod.InsertSort: InsertSort(circles, counter); break;
            case SortingMethod.QuickSort: QuickSort(circles, 0, counter - 1); break;
        }
        ChangeColor(circles, counter);
    }
    private static void InsertSort(CircleMovement[] circles, int counter)
    {
        for (int i = 1; i < counter; i++)
        {
            for (int j = i; 0 < j && circles[j].distance < circles[j - 1].distance; j--)
            {
                (circles[j - 1], circles[j]) = (circles[j], circles[j - 1]);
            }
        }
    }

    private static void QuickSort(CircleMovement[] circles, int low, int high)
    {
        while (low < high)
        {
            int pivotIndex = Partition(circles, low, high);
            QuickSort(circles, low, pivotIndex-1);
            low = pivotIndex + 1;
        }
    }

    private static void RandomPivot(CircleMovement[] circles, int counter)
    {
        
    }
    private static int Partition(CircleMovement[] circles, int currentIndex, int pivotIndex)
    {
        int switchIndex = currentIndex - 1;
        
        while (currentIndex < pivotIndex)
        {
            if (circles[currentIndex].distance < circles[pivotIndex].distance)
            {
                switchIndex++;
                (circles[switchIndex], circles[currentIndex]) = (circles[currentIndex], circles[switchIndex]);
            }
            currentIndex++;
        }
        switchIndex++;
        (circles[switchIndex], circles[pivotIndex]) = (circles[pivotIndex], circles[switchIndex]);
        return switchIndex;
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
