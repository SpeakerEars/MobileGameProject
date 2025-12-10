using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 10f;
    Rigidbody2D rb;
    public float jumpSpeed = 5f;

    [SerializeField] private InputActionReference moveActionToUse;
    [SerializeField] private float speed;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 moveDirection = moveActionToUse.action.ReadValue<Vector2>();
        transform.Translate(moveDirection * speed * Time.deltaTime);
        //check for user input for top-down movement 
        //vertical and horizontal directional input
        //horizontal = x input = a, d
        //if the A key is pressed, give a value moving towards -1
        //if the D key is pressed, give a value moving towards +1
        float moveX = Input.GetAxis("Horizontal");
        //vertical = y input = w, s
        //if the S key is pressed, give a value moving towards -1
        //if the W key is pressed, give a value moving towards +1
        float moveY = Input.GetAxis("Vertical");
        //push the player in the direction of the user input
        //use the rigidbody to push the player around
        //create a new moveDirection variable to combine x, y input
        Vector2 moveDir = new Vector2(moveX, moveY);
        GetComponent<Rigidbody2D>().velocity = moveDir * moveSpeed;
    }
}
