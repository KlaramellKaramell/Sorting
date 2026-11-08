using UnityEngine;
using System.Collections.Generic;

public class Algorithm : MonoBehaviour
{
    public static void InsertSort(List<CircleMovement> circles)
    {
        for (int i = 1; i < circles.Count; i++)
        {
            for (int j = i; 0 < j && circles[j].distance < circles[j - 1].distance; j--)
            {
                CircleMovement tempCircle = circles[j - 1];
                circles[j - 1] = circles[j];
                circles[j] = tempCircle;
            }
        }

        for (int i = 0; i < circles.Count / 2; i++)
        {
            SpriteRenderer spriteRenderer = circles[i].GetComponent<SpriteRenderer>();
            spriteRenderer.color = Color.gray;
        }

        for (int i = circles.Count / 2; i < circles.Count; i++)
        {
            SpriteRenderer spriteRenderer = circles[i].GetComponent<SpriteRenderer>();
            spriteRenderer.color = Color.white;
        }
    }
}
