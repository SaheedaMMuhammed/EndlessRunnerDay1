using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3;
    [SerializeField] private float moveLeftSpeed = 4;
    private float leftBoundary = -3.8f;
    private float rightBoundary = 3.8f;
    private float timePassed = 0f;

    void Start()
    {
        // initialization code here, if needed.
    }

    void Update()
    {
        timePassed += Time.deltaTime;
        if (timePassed >= 10f)
        {
            moveSpeed++;
            timePassed = 0f;
        }
        // Move the player forward
        transform.Translate(transform.forward * Time.deltaTime * moveSpeed, Space.World);


        // Handle left movement
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            if (transform.position.x > leftBoundary)
            {
                transform.Translate(Vector3.left * Time.deltaTime * moveLeftSpeed);
            }
        }

        // Handle right movement
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            if (transform.position.x < rightBoundary)
            {
                transform.Translate(Vector3.right * Time.deltaTime * moveLeftSpeed);
            }
        }
    }

}
