using UnityEngine;

public class PlayerMoveControls : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 5f;
    private int direction = 1;
    private GatherInput gatherInput;
    private Rigidbody2D rigidbody2d;
    // animation controller
    private Animator animator;
    // jump check
    public float rayLength = 0.1f;
    public LayerMask groundLayer;
    public Transform leftPoint;
    private bool grounded = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gatherInput = GetComponent<GatherInput>();
        rigidbody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    // Update is called once per frame
    void Update()
    {
        CheckStatus();
        Move();
        Jump();
        SetAnimatorValues();
    }
    private void CheckStatus()
    {
        // check if the player is grounded
        grounded = Physics2D.Raycast(leftPoint.position, 
            Vector2.down, rayLength, groundLayer);

    }
    private void SetAnimatorValues()
    {
        animator.SetFloat("Speed", Mathf.Abs(gatherInput.valueX));
        animator.SetFloat("vSpeed", rigidbody2d.velocity.y);
        animator.SetBool("Grounded", grounded);
        //show the grounded status in the console
        Debug.Log("Grounded: " + grounded);
    }
    private void Move()
    {
        Flip();
        rigidbody2d.velocity = 
            new Vector2(gatherInput.valueX * speed, 
                rigidbody2d.velocity.y);
    }
    private void Flip()
    {
        // => direction +
        // <= direction -
        if (gatherInput.valueX * direction < 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, 1, 1);
            direction *= -1;
        }
    }
    private void Jump()
    {
        if(gatherInput.jumpInput)
        {
            rigidbody2d.velocity = 
                new Vector2(rigidbody2d.velocity.x, 
                jumpForce);
        }
        gatherInput.jumpInput = false;
    }
}
