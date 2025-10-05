using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Dichuyenphim : MonoBehaviour
{
    public GameObject gameOverUI;
    public Text coinText;
    public int currentCoin = 0;
    public int maxHealth = 3;
    public Text health;
    public Animator animator;
    public Rigidbody2D rb;
    public float jumpHeight = 5f;
    public bool isGround = true;
    private float movement;
    public float moveSpeed = 5f;
    private bool facingRight = true;

    public Transform attackPoint;
    public float attackRadius = 1f;
    public LayerMask attackLayer;

    // ---- Double Jump ----
    private int jumpCount = 0;
    public int maxJumps = 2; // cho phép 2 lần nhảy (1 lần trên đất + 1 lần trên không)
    
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (maxHealth <= 0)
        {
            Die();
        }
        coinText.text = currentCoin.ToString();
        health.text = maxHealth.ToString();

        movement = Input.GetAxis("Horizontal");
        if (movement < 0f && facingRight)
        {
            transform.eulerAngles = new Vector3(0f, -180f, 0f);
            facingRight = false;
        }
        else if (movement > 0f && !facingRight)
        {
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
            facingRight = true;
        }

        // --- Jump + Double Jump ---
        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumps)
        {
            Jump();
            animator.SetBool("Jump", true);
            jumpCount++;
        }

        if (Mathf.Abs(movement) > .1f)
        {
            animator.SetFloat("Run", 1f);
        }
        else
        {
            animator.SetFloat("Run", 0f);
        }

        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Attack");
        }
    }

    void FixedUpdate()
    {
        transform.position += new Vector3(movement, 0f, 0f) * moveSpeed * Time.fixedDeltaTime;
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f); // reset y để nhảy đều
        rb.AddForce(new Vector2(0f, jumpHeight), ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isGround = true;
            animator.SetBool("Jump", false);

            // Reset lại số lần nhảy khi chạm đất
            jumpCount = 0;
        }
    }

    public void Attack()
    {
       Collider2D collInfo= Physics2D.OverlapCircle(attackPoint.position, attackRadius, attackLayer);
        if (collInfo)
        {
            if(collInfo.gameObject.GetComponent<Quaivat>() != null)
            {
                collInfo.gameObject.GetComponent<Quaivat>().TakeDamage(1);
            }
        }
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
    public void TakeDamage(int damage)
    {
        if (maxHealth <= 0)
        {
            return;
        }
        maxHealth -= damage;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        //Debug.Log(other.transform.name);
        if (other.gameObject.tag == "Coin")
        {
            currentCoin++;
            other.gameObject.transform.GetChild(0).GetComponent<Animator>().SetTrigger("Collected");
            Destroy(other.gameObject, 1f);
        }
        if (other.gameObject.tag == "VictoryPoint")
        {
            //Debug.Log("Victory");
            FindObjectOfType<SceneManageMent>().LoadLevel();
        }
    }
    void Die()
    {
        Debug.Log("PLayer Died.");
        FindObjectOfType<GameManager>().isGameActive=false;
        Destroy(this.gameObject);
        //gameover
        gameOverUI.SetActive(true);
    }
}
