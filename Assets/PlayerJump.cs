using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    public float jumpHeight=15f;
    public Rigidbody2D rb;
    public Transform groundCheckPoint;
    public LayerMask targetLayer;
    public float checkRadius=.2f;
    private bool isGrounded;
    public float extraJumps = 2f;
    private float totallJumps;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        totallJumps = extraJumps;
    }

    // Update is called once per frame
    void Update()
    {
       isGrounded= Physics2D.OverlapCircle(groundCheckPoint.position, checkRadius, targetLayer);
        if(Input.GetKeyDown(KeyCode.Space)&& totallJumps > 0f)
        {
            rb.AddForce(Vector2.up * jumpHeight, ForceMode2D.Impulse);
            totallJumps--;
        }
        if (isGrounded && totallJumps<=0f)
        {
            totallJumps = extraJumps;
        }
    }
}
