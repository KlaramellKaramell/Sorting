using UnityEngine;

public class CircleMovement : MonoBehaviour
{
    private Camera cam;
    public SpriteRenderer spriteRenderer;
    private float screenWidth;
    private float screenHeight;
    private Vector2 direction;
    private const float Speed = 5f;
    public float distance;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Start()
    {
        direction = Random.insideUnitCircle.normalized * Speed;
        cam = Camera.main;
        screenHeight = cam.orthographicSize - transform.lossyScale.y/2f;
        screenWidth = cam.aspect * cam.orthographicSize - transform.lossyScale.x/2f;
    }
    
    void FixedUpdate()
    {
        Movement();
    }
    
    private void Movement()
    {
        transform.Translate(direction * Time.deltaTime);
        if (transform.position.x < -screenWidth || transform.position.x > screenWidth)
        {
            direction.x *= -1;
        }
        if (transform.position.y < -screenHeight || transform.position.y > screenHeight)
        {
            direction.y *= -1;
        }
    }

    public void UpdateDistance(Transform patientZero)
    {
        distance = Vector2.Distance(transform.position, patientZero.transform.position);
    }
}
