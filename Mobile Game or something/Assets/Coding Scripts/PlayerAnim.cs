using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    public bool facingRight = true;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        {
            float moveX = GetComponent<Rigidbody2D>().velocity.x;
            float moveY = GetComponent<Rigidbody2D>().velocity.y;
            GetComponent<Animator>().SetFloat("x", moveX);
            GetComponent<Animator>().SetFloat("y", moveY);
            if (moveX < 0)
            {

            }
            else if (moveX > 0)
            {

            }
        }
    }
}
