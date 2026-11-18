using UnityEngine;

public enum SortingMethod
{
    InsertSort,
    MergeSort,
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
            case SortingMethod.MergeSort: MergeSort(circles, counter); break;
            case SortingMethod.QuickSort: QuickSort(circles, 0, counter - 1); break;
        }
    }
    private static void InsertSort(CircleMovement[] circles, int counter)
    {
        //15-25 millisekunder
        for (int i = 1; i < counter; i++)
        {
            for (int j = i; 0 < j && circles[j].distance < circles[j - 1].distance; j--)
            {
                (circles[j - 1], circles[j]) = (circles[j], circles[j - 1]);
            }
        }
    }

    private static void MergeSort(CircleMovement[] circles, int counter)
    {
        if (counter > 1)
        {
            int leftAmount = counter / 2;
            int rightAmount = counter - leftAmount;
            CircleMovement[] leftArray = SplitLeft(circles, leftAmount);
            CircleMovement[] rightArray = SplitRight(circles, rightAmount);
            MergeSort(leftArray, leftAmount);
            MergeSort(rightArray, rightAmount);
            Merge(leftArray, rightArray, circles);
        }
    }

    private static CircleMovement[] SplitLeft(CircleMovement[] circles, int amount)
    {
        CircleMovement[] leftArray = new CircleMovement[amount];
        for (int i = 0; i < amount; i++)
        {
            leftArray[i] = circles[i];
        }
        return leftArray;
    }
    private static CircleMovement[] SplitRight(CircleMovement[] circles, int amount)
    {
        CircleMovement[] rightArray = new CircleMovement[amount];
        for (int i = 0; i < amount; i++)
        {
            rightArray[i] = circles[i];
        }
        return rightArray;
    }

    private static void Merge(CircleMovement[] leftArray, CircleMovement[] rightArray, CircleMovement[] mergeArray)
    {
        int leftCounter = 0;
        int rightCounter = 0;
        for (int i = 0; i < mergeArray.Length; i++)
        {
            if (leftCounter < leftArray.Length && rightCounter < rightArray.Length)
            {
                if (leftArray[leftCounter].distance < rightArray[rightCounter].distance)
                {
                    mergeArray[i] = leftArray[leftCounter];
                    leftCounter++;
                }
                else
                {
                    mergeArray[i] = rightArray[rightCounter];
                    rightCounter++;
                }
            }
            else if (leftCounter < leftArray.Length)
            {
                mergeArray[i] = leftArray[leftCounter];
                leftCounter++;
            }
            else if (rightCounter < rightArray.Length)
            {
                mergeArray[i] = rightArray[rightCounter];
                rightCounter++;
            }
        }
    }
    private static void QuickSort(CircleMovement[] circles, int low, int high)
    {
        //4-5 millisekunder
        while (low < high)
        {
            int partitionIndex = RandomPivot(circles, low, high);
            QuickSort(circles, low, partitionIndex-1);
            low = partitionIndex + 1;
        }
    }

    private static int RandomPivot(CircleMovement[] circles, int low, int high)
    {
        int randomIndex = Random.Range(low, high);
        (circles[randomIndex], circles[high]) = (circles[high], circles[randomIndex]);
        return Partition(circles, low, high);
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

    
}
