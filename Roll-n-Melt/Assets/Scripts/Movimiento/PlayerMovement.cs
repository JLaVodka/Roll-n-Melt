using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public int facingDirection = 1;
    public Rigidbody2D rb;
    public Animator animator;
    void FixedUpdate()
    {
        float Horizontal = Input.GetAxisRaw("Horizontal");
        float Vertical = Input.GetAxisRaw("Vertical");

        if (Horizontal > 0 && transform.localScale.x < 0 || 
        Horizontal < 0 && transform.localScale.x > 0)
        {
            Flip();
        }
        animator.SetFloat("Horizontal", Mathf.Abs(Horizontal));
        animator.SetFloat("Vertical", Mathf.Abs(Vertical));

        rb.linearVelocity = new Vector2(Horizontal, Vertical)* speed;
    }

    void Flip()
    {
        facingDirection *= -1;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }

}
