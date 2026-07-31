
using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;// this controls the speed of the player
    [SerializeField] private float jumpPower;// controls the jump power scale
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    private Rigidbody2D body; // created a reference variable for the body so it can move
    private Animator anim;
    private BoxCollider2D boxCollider;
    private float wallJumpCooldown;
    private float horizontalInput;


    private void Awake() // awake is when you start the game the script or code is loaded
    {
        //Grab references for rigidbody and animator from object 
        body = GetComponent<Rigidbody2D>(); // the get component method is basically taking the Rigid body aka. the ability to move and putting it into the body variable 
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }
    private void Update() // the update method is when you want to load every frame not when you load the game

    {
        horizontalInput = Input.GetAxis("Horizontal"); //this is the input of the player and how they move

        // this makes the player flips left and right
        if (horizontalInput > 0.01f) //this makes the character flip because the inverted player is less than 0
            transform.localScale = Vector3.one; //this keeps the player in 1 scale no matter where they face... you also use Vector when you want to scale a character
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-1, 1, 1);// flips the character



        //Sets animator parameters
        anim.SetBool("Run", horizontalInput != 0); // when the A and D keys are pressed the code checks if its greater than 0 or at 0... If greater than 0 it is true and the player runs... If its at 0 it is false and the player idles.
        anim.SetBool("Grounded", isGrounded()); // whenever the animation name Grounded is actived the variable grounded is called 

        // wall jump logic
        if (wallJumpCooldown > 0.2f)
        {
            body.velocity = new Vector2(horizontalInput * speed, body.velocity.y); // Input.GetAxis("Horizontal") makes the character move left and right

            if (onWall() && !isGrounded()) // this checks if the player is on the wall and not grounded
            {
                body.gravityScale = 0; // both of the lines of code is to make sure the player is stuck on the wall and wont fall down
                body.velocity = Vector2.zero;
            }
            else
                body.gravityScale = 3; //this gives the player gravity if it isnt on the wall

            if (Input.GetKey(KeyCode.Space)) // this means that when the space bar is pressed this code is ran.. this also makes it so the player can  only jump from the ground
                Jump(); // calls the Jump into this function
        }
        else
            wallJumpCooldown += Time.deltaTime; // this gives us a cooldown between jumps

    }

    private void Jump()
    {
        if (isGrounded())
        {
            body.velocity = new Vector2(body.velocity.x, jumpPower);// this makes the character go up and down on the x axis 
            anim.SetTrigger("Jump"); // this sets the parameter for Jump happen in the conditions  
        }
        else if (onWall() && !isGrounded())
        {
            if (horizontalInput == 0)
            {
                body.velocity = new Vector2(-Mathf.Sign(transform.localScale.x) * 10, 0); // this makes the player have opposite force when they are on the wall and the 3 is what the force is being multiplied by... the 6 is the force the player will be pushed up
                transform.localScale = new Vector3(-Mathf.Sign(transform.localScale.x), transform.localScale.y, transform.localScale.z); // this flips the player in the opposite direction when they jump off 
            }
            else
                body.velocity = new Vector2(-Mathf.Sign(transform.localScale.x) * 3, 6); // this makes the player have opposite force when they are on the wall and the 3 is what the force is being multiplied by... the 6 is the force the player will be pushed up

            wallJumpCooldown = 0;
        }
    }



    private bool isGrounded()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f, groundLayer); // this shows unity that the player is on the ground with a ray facing down that is what ray cast is... box cast is when there is an imaginary box round the character to help determain whether the character is on the ground or not
        return raycastHit.collider != null; // this means that the box cast is alwasys looking for the ground and if the player is in the air and doesnt see the ground then the statement comes back false and if it does see the ground then it returns as true
    }
    private bool onWall()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, new Vector2(transform.localScale.x, 0), 0.1f, wallLayer); // this shows unity that the player is on the ground with a ray facing down that is what ray cast is... box cast is when there is an imaginary box round the character to help determain whether the character is on the ground or not
        return raycastHit.collider != null; // this means that the box cast is alwasys looking for the ground and if the player is in the air and doesnt see the ground then the statement comes back false and if it does see the ground then it returns as true

    }
    public bool canAttack()
    {
        return horizontalInput == 0 && isGrounded() && !onWall(); 

    }
} 
